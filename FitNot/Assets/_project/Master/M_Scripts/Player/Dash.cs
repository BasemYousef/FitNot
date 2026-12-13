using AyaOmar;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Youssef
{
    public class Dash : MonoBehaviour
    {
        [SerializeField] private float dashDistance = 5f;
        [SerializeField] private float dashDuration = 0.2f;
        [SerializeField] private float dashCooldownDuration = 2f;
        [SerializeField] private ParticleSystem dashVFX;
        [SerializeField] private InputAction dash = new InputAction();
        [SerializeField] private Transform dashForward;


        private Animator anim;
        private bool isDodging = false;
        private float lastDashTime = -999f;
        private CapsuleCollider body;
        private int wallLayers;
        private const float SKIN = 0.05f;

        private void Start()
        {
            anim = GetComponent<Animator>();
            body = GetComponent<CapsuleCollider>();
            // the layers the player physically collides with (enemies are not among them, so dashing through them still works)
            for (int i = 0; i < 32; i++)
            {
                if (i != gameObject.layer && !Physics.GetIgnoreLayerCollision(gameObject.layer, i)) wallLayers |= 1 << i;
            }
        }
        private void Update()
        {
            if (!isDodging)
                    HandleInput();
        }
        private void OnEnable()
        {
            dash.Enable();
        }

        private void OnDisable()
        {
            dash.Disable();
        }

        public void HandleInput()
        {
            float dashValue = dash.ReadValue<float>();
            if (anim.GetBool(AnimParams.Move))
            {
                HandleDash(dashValue);
            }
        }
        private void HandleDash(float dashValue)
        {
            if (dashValue == 1f && !isDodging && Time.time - lastDashTime >= dashCooldownDuration)
            {
                StartCoroutine(DashCo());
                lastDashTime = Time.time;
            }
        }
        // Shortens the dash so the player's capsule stops at the first wall instead of passing through it.
        private Vector3 StopAtWall(Vector3 dashVector)
        {
            float distance = dashVector.magnitude;
            if (distance <= 0f) return dashVector;

            Vector3 direction = dashVector / distance;
            float scale = transform.lossyScale.x;
            float radius = body.radius * scale;
            float halfSpine = Mathf.Max(body.height * scale / 2f - radius, 0f);
            Vector3 center = transform.TransformPoint(body.center);
            Vector3 bottom = center - Vector3.up * halfSpine + Vector3.up * SKIN; // lifted so the floor does not count as a hit
            Vector3 top = center + Vector3.up * halfSpine;

            if (Physics.CapsuleCast(bottom, top, radius, direction, out RaycastHit hit, distance + SKIN, wallLayers, QueryTriggerInteraction.Ignore))
            {
                return direction * Mathf.Max(0f, hit.distance - SKIN);
            }
            return dashVector;
        }

        private IEnumerator DashCo()
        {
            isDodging = true;
            dashVFX.Play();
            anim.SetTrigger(AnimParams.Dash);
            Vector3 startPosition = transform.position;
            Vector3 dashDirection = dashForward.position - startPosition;
            dashDirection.y = 0f;
            Vector3 targetPosition = startPosition + StopAtWall(dashDirection * dashDistance);

            float timer = 0f;
            while (timer < dashDuration)
            {
                float elapsedTime = timer / dashDuration;
                transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime);
                timer += Time.deltaTime;
                yield return null;
            }

            transform.position = targetPosition;

            isDodging = false;
        }
    }
}
