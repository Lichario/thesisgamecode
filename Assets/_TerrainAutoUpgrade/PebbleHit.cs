using UnityEngine;

public class PebbleHit : MonoBehaviour
{
    [SerializeField] public AudioClip pebbleOnHitSound;
    [Range(0f, 1f)][SerializeField] public float pebbleOnHitSoundVolume = 1.0f; // Slider for volume control

    void OnCollisionEnter(Collision collision){
        if(gameObject.tag != "Player"){
            if (pebbleOnHitSound != null)
            {
                PlaySoundAtPosition(pebbleOnHitSound, collision.transform.position);
            }
            //Destroy(gameObject);
        }

    }

    private void PlaySoundAtPosition(AudioClip clip, Vector3 position)
    {
        GameObject tempAudioSource = new GameObject("TempAudio");
        tempAudioSource.transform.position = position;

        AudioSource tempAudio = tempAudioSource.AddComponent<AudioSource>();
        tempAudio.clip = clip;
        tempAudio.spatialBlend = 1.0f;
        tempAudio.volume = pebbleOnHitSoundVolume;
        tempAudio.Play();

        Destroy(tempAudioSource, clip.length);
    }
}
