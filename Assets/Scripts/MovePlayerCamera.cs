using UnityEngine;

public class AutoWalkByAngle : MonoBehaviour
{
    public Rigidbody playerRb;        // Player Rigidbody (with collider)
    public float moveSpeed = 2f;
    public float minLookAngle = 50f;  // Start walking angle
    public float maxLookAngle = 60f;  // Stop walking angle
    public AudioSource footstepAudio; // Footstep sound

    private bool isWalking = false;

    void Update()
    {
        // Check camera pitch
        float lookAngle = Camera.main.transform.eulerAngles.x;
        if (lookAngle > 180) lookAngle -= 360;

        bool shouldWalk = (lookAngle >= minLookAngle && lookAngle <= maxLookAngle);

        // Handle walking sound
        if (shouldWalk && !isWalking)
        {
            isWalking = true;
            if (footstepAudio != null && !footstepAudio.isPlaying)
                footstepAudio.Play();
        }
        else if (!shouldWalk && isWalking)
        {
            isWalking = false;
            if (footstepAudio != null && footstepAudio.isPlaying)
                footstepAudio.Stop();
        }
    }

    void FixedUpdate()
    {
        if (isWalking)
        {
            Vector3 forward = Camera.main.transform.forward;
            forward.y = 0; // keep movement flat
            forward.Normalize();

            playerRb.MovePosition(playerRb.position + forward * moveSpeed * Time.fixedDeltaTime);
        }
    }
}
