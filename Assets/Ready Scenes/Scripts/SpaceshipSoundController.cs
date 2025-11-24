using UnityEngine;

public class SpaceshipSoundController : MonoBehaviour
{
    public AudioClip spaceshipSound;  // Assign the spaceship sound clip
    private AudioSource audioSource;
    public float volumeDecreaseSpeed = 1f;  // Speed at which volume decreases

    private SpaceshipController spaceshipController;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        spaceshipController = GetComponent<SpaceshipController>();

        if (spaceshipController == null)
        {
            Debug.LogError("SpaceshipController script not found!");
            return;
        }

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.clip = spaceshipSound;
        audioSource.loop = true;
        audioSource.Play();
    }

    void Update()
    {
        // Check if any movement keys are pressed
        if (Input.GetAxis("Vertical") != 0 || Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Hover") != 0 || Input.GetAxis("Roll") != 0)
        {
            // Increase the volume when keys are pressed
            audioSource.volume = Mathf.Lerp(audioSource.volume, 1f, Time.deltaTime * volumeDecreaseSpeed);
        }
        else
        {
            // Gradually decrease the volume when no keys are pressed
            audioSource.volume = Mathf.Lerp(audioSource.volume, 0f, Time.deltaTime * volumeDecreaseSpeed);
        }
    }
}
