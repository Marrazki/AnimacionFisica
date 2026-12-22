
using System.Collections;
using UnityEngine;

public class RagdollRecovery : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public CharacterController characterController;
    public Transform hips;
    public MonoBehaviour movimientoPlayer;

    [Header("Get Up Animations")]
    public string getUpFaceUp = "LevantarseBocaArriba";
    public string getUpFaceDown = "LevantarseBocaAbajo";

    [Header("Fall Detection")]
    public float fallTimeRequired = 1f;
    public float minimumFallSpeed = 0.5f;

    [Header("Recovery")]
    public float stableTimeRequired = 1f;
    public float maximumStableSpeed = 0.15f;
    public float groundCheckDistance = 0.3f;
    public LayerMask groundMask = ~0;
    public float capsuleCheckRadius = 0.25f;
    public float capsuleCheckHeight = 1.8f;
    public float recoveryDelay = 0.5f;

    private Rigidbody[] ragdollBodies;
    private Collider[] ragdollColliders;

    private bool isRagdoll;
    private bool recovering;
    private float fallingTime;
    private float stableTime;
    private float recoveryAnimationLength = 1.5f;

    void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        ragdollBodies = GetComponentsInChildren<Rigidbody>(true);

        ragdollColliders = GetComponentsInChildren<Collider>(true);

        SetRagdoll(false);
    }

    void Update()
    {
        if (isRagdoll)
        {
            CheckRecovery();
            return;
        }

        if (characterController == null || !characterController.enabled)
            return;

        if (!characterController.isGrounded &&
            characterController.velocity.y < -minimumFallSpeed)
        {
            fallingTime += Time.deltaTime;

            if (fallingTime >= fallTimeRequired)
                ActivateRagdoll();
        }
        else
        {
            fallingTime = 0f;
        }
    }

    public void ActivateRagdoll()
    {
        if (isRagdoll || recovering)
            return;

        isRagdoll = true;
        stableTime = 0f;
        fallingTime = 0f;

        if (movimientoPlayer != null)
            movimientoPlayer.enabled = false;

        if (characterController != null)
            characterController.enabled = false;

        if (animator != null)
            animator.enabled = false;

        SetRagdoll(true);
    }

    private void SetRagdoll(bool active)
    {
        foreach (Rigidbody rb in ragdollBodies)
        {
            rb.isKinematic = !active;
            rb.detectCollisions = active;

            if (!active)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        foreach (Collider col in ragdollColliders)
        {
            if (col == characterController)
                continue;

            col.enabled = active;
        }
    }

    private void CheckRecovery()
    {
        if (hips == null)
            return;

        Rigidbody hipsBody = hips.GetComponent<Rigidbody>();

        if (hipsBody == null)
            return;

        bool supported = Physics.Raycast(
            hips.position,
            Vector3.down,
            groundCheckDistance + 0.5f,
            groundMask,
            QueryTriggerInteraction.Ignore
        );

        bool stable =
            hipsBody.linearVelocity.magnitude <= maximumStableSpeed &&
            hipsBody.angularVelocity.magnitude <= maximumStableSpeed;

        if (supported && stable)
        {
            stableTime += Time.deltaTime;

            if (stableTime >= stableTimeRequired)
                StartCoroutine(RecoverCharacter());
        }
        else
        {
            stableTime = 0f;
        }
    }

    private IEnumerator RecoverCharacter()
    {
        if (recovering)
            yield break;

        recovering = true;

        Vector3 hipsPosition = hips.position;

        Vector3 forward = Vector3.ProjectOnPlane(
            hips.forward,
            Vector3.up
        );

        if (forward.sqrMagnitude < 0.01f)
            forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up);

        forward.Normalize();

        bool faceUp = Vector3.Dot(hips.up, Vector3.up) > 0f;

        string animationName = faceUp ? getUpFaceUp : getUpFaceDown;

        Vector3 rootPosition = transform.position;
        rootPosition.x = hipsPosition.x;
        rootPosition.z = hipsPosition.z;

        RaycastHit groundHit;

        if (Physics.Raycast(
            hipsPosition + Vector3.up * 0.5f,
            Vector3.down,
            out groundHit,
            3f,
            groundMask,
            QueryTriggerInteraction.Ignore))
        {
            rootPosition.y = groundHit.point.y;
        }

        transform.position = rootPosition;
        transform.rotation = Quaternion.LookRotation(forward, Vector3.up);

        yield return new WaitForSeconds(recoveryDelay);

        if (!HasCapsuleSpace(rootPosition))
        {
            Debug.LogWarning(
                "No hay espacio suficiente para levantarse. Se mantiene el ragdoll."
            );

            recovering = false;
            stableTime = 0f;
            yield break;
        }

        SetRagdoll(false);

        if (animator != null)
        {
            animator.enabled = true;
            animator.Rebind();
            animator.Update(0f);

            animator.Play(animationName, 0, 0f);
        }

        yield return new WaitForSeconds(recoveryAnimationLength);

        if (characterController != null)
            characterController.enabled = true;

        if (movimientoPlayer != null)
            movimientoPlayer.enabled = true;

        isRagdoll = false;
        recovering = false;
        stableTime = 0f;
        fallingTime = 0f;
    }

    private bool HasCapsuleSpace(Vector3 position)
    {
        float radius = capsuleCheckRadius;
        float height = Mathf.Max(capsuleCheckHeight, radius * 2f);

        Vector3 bottom = position + Vector3.up * radius;
        Vector3 top = position + Vector3.up * (height - radius);

        return !Physics.CheckCapsule(
            bottom,
            top,
            radius,
            groundMask,
            QueryTriggerInteraction.Ignore
        );
    }
}
