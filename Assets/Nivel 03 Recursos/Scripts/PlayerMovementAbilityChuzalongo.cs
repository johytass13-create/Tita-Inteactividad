using UnityEngine;
using UnityEngine.InputSystem;
using Blocks.Audio;
using Blocks.Character;
using Blocks.Extras;

namespace Blocks.Movement
{
    /// <summary>
    /// Variante para el nivel del Chuzalongo con movimiento horizontal invertido
    /// y salto activado únicamente con S o Flecha Abajo.
    /// </summary>
    [DisallowMultipleComponent]
    public class PlayerMovementAbilityChuzalongo : MovementAbility
    {
        [Header("Input")]
        [SerializeField] InputActionReference moveAction;
        [SerializeField] InputActionReference sprintAction;
        [Tooltip("Se mantiene por compatibilidad; el salto en este script usa S o Flecha Abajo.")]
        [SerializeField] InputActionReference jumpAction;

        [Header("Walk & Run")]
        [SerializeField] float walkSpeed = 4.0f;
        [Tooltip("Top speed while Sprint is held.")]
        [SerializeField] float runSpeed = 6.5f;
        [Tooltip("How quickly speed builds toward the target, in units/second². Higher = snappier starts.")]
        [SerializeField] float acceleration = 60f;
        [Tooltip("How quickly the character stops once input is released. Higher = less sliding.")]
        [SerializeField] float deceleration = 80f;
        [Tooltip("Acceleration is multiplied by this while reversing direction — extra grip so turns feel responsive instead of skatey.")]
        [SerializeField][Range(1f, 5f)] float turnGrip = 2f;
        [Tooltip("Fraction of ground acceleration available while airborne. 1 = full mid-air steering, 0 = jumps keep their launch momentum.")]
        [SerializeField][Range(0f, 1f)] float airControl = 0.7f;

        [Header("Jump (Solo S o Flecha Abajo)")]
        [SerializeField] float jumpHeight = 2.5f;
        [Tooltip("Grace period after walking off a ledge where a jump still counts, in seconds.")]
        [SerializeField] float coyoteTime = 0.15f;
        [Tooltip("A jump pressed this early before landing is remembered and fires on touchdown.")]
        [SerializeField] float jumpBufferTime = 0.1f;
        [SerializeField] float jumpCooldown = 0.1f;
        [Tooltip("Releasing S / Flecha Abajo while still rising multiplies upward speed by this.")]
        [SerializeField][Range(0f, 1f)] float jumpCutMultiplier = 0.5f;

        [Header("Jump Apex")]
        [Tooltip("Gravity is scaled by this near the top of a jump — lower = floatier hang time at the peak.")]
        [SerializeField][Range(0f, 1f)] float apexGravityMultiplier = 0.6f;
        [Tooltip("Upward speed below which the jump counts as 'near the apex' and hang time kicks in.")]
        [SerializeField] float apexThreshold = 1.5f;

        [Header("Stat Cost")]
        [SerializeField] StatType staminaStat = StatType.Stamina;
        [SerializeField] float sprintCostPerSecond;
        [SerializeField] float jumpCost;

        [Header("Effects")]
        [Tooltip("Spawned at the feet when a jump starts — e.g. a dust puff.")]
        [SerializeField] OneShotVfx jumpVfxPrefab;
        [Tooltip("Spawned at the feet on landing.")]
        [SerializeField] OneShotVfx landVfxPrefab;
        [Tooltip("Spawned at the feet on an interval while running on the ground.")]
        [SerializeField] OneShotVfx runDustVfxPrefab;
        [SerializeField] float runDustInterval = 0.25f;

        [Header("Audio")]
        [Tooltip("Plays the jump and land sounds. Leave empty to use the AudioSource on this GameObject.")]
        [SerializeField] AudioSource audioSource;
        [Tooltip("Single audio clip containing the footsteps rhythm; loops while walking/running on the ground.")]
        [SerializeField] AudioClip footstepClip;
        [Tooltip("Volume for the looping footstep clip.")]
        [SerializeField][Range(0f, 5f)] float footstepVolume = 1f;
        [Tooltip("Played once when a jump starts.")]
        [SerializeField] AudioClip jumpClip;
        [SerializeField][Range(0f, 5f)] float jumpVolume = 2.5f;
        [Tooltip("Played once on touchdown.")]
        [SerializeField] AudioClip landClip;
        [SerializeField][Range(0f, 5f)] float landVolume = 2.5f;
        [Tooltip("Each sound is pitched up or down by up to this much, so repeats don't sound identical. 0 = no variation.")]
        [SerializeField][Range(0f, 0.5f)] float pitchVariation = 0.08f;

        InputHandle m_MoveHandle;
        InputHandle m_SprintHandle;
        float m_HorizontalSpeed;
        bool m_CanCutJump;
        float m_RunDustTimer;
        float m_JumpBufferCounter;
        float m_JumpCooldownCounter;
        AudioHelper m_Audio;
        AudioSource m_FootstepSource;

        protected override void OnInitialize()
        {
            m_MoveHandle = BindInput(moveAction);
            m_SprintHandle = BindInput(sprintAction);

            Character.OnLanded += HandleLanded;

            SetUpAudio();
            WarnAboutCompetingAbilities();
        }

        protected override void OnCleanup()
        {
            StopFootsteps();

            if (Character != null)
            {
                Character.OnLanded -= HandleLanded;
            }
        }

        void OnDisable()
        {
            StopFootsteps();
            m_JumpBufferCounter = 0f;
            m_CanCutJump = false;
        }

        protected override void OnRespawn()
        {
            StopFootsteps();
            m_HorizontalSpeed = 0f;
            m_CanCutJump = false;
            m_RunDustTimer = 0f;
            m_JumpBufferCounter = 0f;
            m_JumpCooldownCounter = 0f;
        }

        protected override void OnUpdate()
        {
            if (Time.timeScale <= 0f || AudioListener.pause)
            {
                StopFootsteps();
                return;
            }

            float deltaTime = Time.deltaTime;

            TickDownJumpInput(deltaTime);

            if (!Character.IsGrounded)
            {
                ApplyApexHang(deltaTime);
            }

            TickLocomotion(deltaTime);
        }

        void TickDownJumpInput(float deltaTime)
        {
            if (m_JumpCooldownCounter > 0f)
            {
                m_JumpCooldownCounter -= deltaTime;
            }

            if (m_JumpBufferCounter > 0f)
            {
                m_JumpBufferCounter -= deltaTime;
            }

            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            bool pressedDownJump = kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame;
            bool releasedDownJump = !kb.sKey.isPressed && !kb.downArrowKey.isPressed &&
                                    (kb.sKey.wasReleasedThisFrame || kb.downArrowKey.wasReleasedThisFrame);

            if (pressedDownJump)
            {
                m_JumpBufferCounter = jumpBufferTime;
            }

            if (m_JumpBufferCounter > 0f && m_JumpCooldownCounter <= 0f && CanJump())
            {
                m_JumpBufferCounter = 0f;
                m_JumpCooldownCounter = jumpCooldown;
                PerformJump();
            }

            if (releasedDownJump)
            {
                CutJump();
            }
        }

        float ObtenerDireccionHorizontalInvertida()
        {
            Keyboard kb = Keyboard.current;
            float rawX = 0f;

            if (kb != null)
            {
                // Derecha real (D / Flecha derecha) -> va a la izquierda (-1)
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed)
                {
                    rawX += 1f;
                }

                // Izquierda real (A / Flecha izquierda) -> va a la derecha (+1)
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)
                {
                    rawX -= 1f;
                }
            }

            // Si no se usaron teclas directas, toma el eje X del InputAction y lo invierte
            if (Mathf.Approximately(rawX, 0f) && moveAction != null && moveAction.action != null)
            {
                rawX = m_MoveHandle.GetValue<Vector2>().x;
            }

            return -Mathf.Clamp(rawX, -1f, 1f);
        }

        void TickLocomotion(float deltaTime)
        {
            float inputX = ObtenerDireccionHorizontalInvertida();
            bool hasInput = Mathf.Abs(inputX) > 0.01f;

            bool isSprinting = hasInput && m_SprintHandle.IsPressed && TryPaySprintCost(deltaTime);

            float maxSpeed = isSprinting ? runSpeed : walkSpeed;
            float targetSpeed = hasInput ? Mathf.Sign(inputX) * maxSpeed : 0f;

            float rate = hasInput ? acceleration : deceleration;
            bool isReversing = hasInput &&
                               Mathf.Abs(m_HorizontalSpeed) > 0.01f &&
                               !Mathf.Approximately(Mathf.Sign(inputX), Mathf.Sign(m_HorizontalSpeed));
            if (isReversing)
            {
                rate *= turnGrip;
            }

            if (!Character.IsGrounded)
            {
                rate *= airControl;
            }

            m_HorizontalSpeed = Mathf.MoveTowards(m_HorizontalSpeed, targetSpeed, rate * deltaTime);
            Character.AddMovement(new Vector2(m_HorizontalSpeed, 0f));

            TickRunDust(deltaTime);
            TickFootsteps();
        }

        bool TryPaySprintCost(float deltaTime)
        {
            if (sprintCostPerSecond <= 0f) return true;

            float cost = sprintCostPerSecond * deltaTime;
            if (!Character.HasAtLeast(staminaStat, cost)) return false;

            Character.Consume(staminaStat, cost);
            return true;
        }

        void ApplyApexHang(float deltaTime)
        {
            float verticalVelocity = Character.VerticalVelocity;
            if (verticalVelocity <= 0f || verticalVelocity > apexThreshold) return;

            float counterGravity = Character.Gravity * (apexGravityMultiplier - 1f) * deltaTime;
            Character.SetVerticalVelocity(verticalVelocity + counterGravity);
        }

        bool CanJump()
        {
            if (Character.IsStunned || Character.IsAttackMovementLocked) return false;
            if (!Character.HasAtLeast(staminaStat, jumpCost)) return false;

            return Character.IsGroundedOrInCoyote(coyoteTime);
        }

        void PerformJump()
        {
            if (!Character.IsGroundedOrInCoyote(coyoteTime)) return;

            StopFootsteps();
            Character.Consume(staminaStat, jumpCost);

            Character.Jump(jumpHeight);
            SpawnVfx(jumpVfxPrefab, FeetPosition);
            m_Audio.Play(jumpClip, jumpVolume);

            m_CanCutJump = true;
        }

        void CutJump()
        {
            if (!m_CanCutJump) return;
            m_CanCutJump = false;

            float verticalVelocity = Character.VerticalVelocity;
            if (verticalVelocity <= 0f) return;

            Character.SetVerticalVelocity(verticalVelocity * jumpCutMultiplier);
        }

        void TickRunDust(float deltaTime)
        {
            if (m_RunDustTimer > 0f)
            {
                m_RunDustTimer -= deltaTime;
            }

            bool isRunning = Character.IsGrounded && Mathf.Abs(m_HorizontalSpeed) > walkSpeed + 0.01f;
            if (!isRunning || m_RunDustTimer > 0f) return;

            m_RunDustTimer = runDustInterval;

            SpawnVfx(runDustVfxPrefab, FeetPosition);
        }

        void HandleLanded(float impactVelocity)
        {
            SpawnVfx(landVfxPrefab, FeetPosition);
            m_Audio.Play(landClip, landVolume);
        }

        void TickFootsteps()
        {
            if (m_FootstepSource == null || footstepClip == null)
            {
                StopFootsteps();
                return;
            }

            bool shouldPlay = Character.IsGrounded && Mathf.Abs(m_HorizontalSpeed) > 0.01f;

            if (!shouldPlay)
            {
                StopFootsteps();
                return;
            }

            m_FootstepSource.volume = Mathf.Clamp01(footstepVolume);

            if (m_FootstepSource.clip != footstepClip)
            {
                m_FootstepSource.clip = footstepClip;
            }

            if (!m_FootstepSource.isPlaying)
            {
                m_FootstepSource.Play();
            }
        }

        void StopFootsteps()
        {
            if (m_FootstepSource != null && m_FootstepSource.isPlaying)
            {
                m_FootstepSource.Stop();
            }
        }

        void SetUpAudio()
        {
            AudioHelper.WarmUp(jumpClip);
            AudioHelper.WarmUp(landClip);
            AudioHelper.WarmUp(footstepClip);

            bool hasClips = jumpClip != null || landClip != null || footstepClip != null;

            m_Audio = new AudioHelper(
                this, audioSource, hasClips,
                clipFieldHint: "'Footstep Clip', 'Jump Clip', 'Land Clip'",
                ownerLabel: Character.name, pitchVariation: pitchVariation);

            GameObject footstepObj = new GameObject("FootstepLoopAudio");
            footstepObj.transform.SetParent(transform, false);
            m_FootstepSource = footstepObj.AddComponent<AudioSource>();
            m_FootstepSource.playOnAwake = false;
            m_FootstepSource.loop = true;
            m_FootstepSource.spatialBlend = 0f;
            m_FootstepSource.panStereo = 0f;
            m_FootstepSource.clip = footstepClip;
            m_FootstepSource.volume = Mathf.Clamp01(footstepVolume);
        }

        void WarnAboutCompetingAbilities()
        {
            MovementAbility[] abilities = Character.GetComponentsInChildren<MovementAbility>();
            foreach (MovementAbility ability in abilities)
            {
                if (ability == this || !ability.enabled) continue;

                Debug.LogWarning(
                    $"[PlayerMovementAbilityChuzalongo] {Character.name}: '{ability.GetType().Name}' is also enabled — " +
                    "this ability already handles walk, run and jump, so both will fight for control. Disable one of them.",
                    this);
            }
        }

        void OnValidate()
        {
            if (walkSpeed < 0f) walkSpeed = 0f;
            if (runSpeed < walkSpeed) runSpeed = walkSpeed;
            if (acceleration < 0f) acceleration = 0f;
            if (deceleration < 0f) deceleration = 0f;
            if (jumpHeight < 0f) jumpHeight = 0f;
            if (coyoteTime < 0f) coyoteTime = 0f;
            if (jumpBufferTime < 0f) jumpBufferTime = 0f;
            if (jumpCooldown < 0f) jumpCooldown = 0f;
            if (apexThreshold < 0f) apexThreshold = 0f;
            if (sprintCostPerSecond < 0f) sprintCostPerSecond = 0f;
            if (jumpCost < 0f) jumpCost = 0f;
            if (runDustInterval < 0.05f) runDustInterval = 0.05f;
        }
    }
}