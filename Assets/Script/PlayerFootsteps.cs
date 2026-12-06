using UnityEngine;
using StarterAssets;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("Footstep Audio")]
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private float walkStepInterval = 0.5f;
    [SerializeField] private float sprintStepInterval = 0.32f;
    [SerializeField] private float sprintSpeedThreshold = 4.0f;

    private AudioSource audioSource;
    private CharacterController characterController;
    private FirstPersonController firstPersonController;
    private float stepTimer;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        characterController = GetComponent<CharacterController>();
        firstPersonController = GetComponent<FirstPersonController>();
    }

    private void Update()
    {
        // Pause footsteps when frozen in NPC dialogue or while airborne
        if (firstPersonController != null && !firstPersonController.enabled) return;
        if (characterController == null || !characterController.isGrounded)
        {
            stepTimer = 0.1f;
            return;
        }

        Vector3 horizontalVelocity = new Vector3(characterController.velocity.x, 0f, characterController.velocity.z);
        float currentSpeed = horizontalVelocity.magnitude;

        if (currentSpeed > 0.2f)
        {
            float interval = currentSpeed > sprintSpeedThreshold ? sprintStepInterval : walkStepInterval;
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                PlayFootstep();
                stepTimer = interval;
            }
        }
        else
        {
            stepTimer = 0.1f;
        }
    }

    private void PlayFootstep()
    {
        if (audioSource == null || footstepClips == null || footstepClips.Length == 0) return;

        AudioClip clip = footstepClips[UnityEngine.Random.Range(0, footstepClips.Length)];
        audioSource.pitch = UnityEngine.Random.Range(0.92f, 1.08f);
        audioSource.PlayOneShot(clip);
    }
}