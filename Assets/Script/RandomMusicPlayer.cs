using System.Collections;
using UnityEngine;

public class RandomMusicPlayer : MonoBehaviour
{
    [Header("Music Tracks")]
    [SerializeField] private AudioClip[] musicTracks;

    [Header("Silence Delay Between Songs (Seconds)")]
    [SerializeField] private float minDelay = 25f;
    [SerializeField] private float maxDelay = 35f;

    [Header("Optional")]
    [SerializeField] private bool waitBeforeFirstSong = false;

    private AudioSource audioSource;
    private int lastTrackIndex = -1;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource != null && musicTracks != null && musicTracks.Length > 0)
        {
            StartCoroutine(MusicLoopRoutine());
        }
    }

    private IEnumerator MusicLoopRoutine()
    {
        if (waitBeforeFirstSong)
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(minDelay, maxDelay));
        }

        while (true)
        {
            AudioClip nextClip = GetRandomClip();

            if (nextClip != null)
            {
                audioSource.clip = nextClip;
                audioSource.Play();

                // Wait until the current song finishes playing
                yield return new WaitWhile(() => audioSource.isPlaying);
            }

            // Wait 25 to 35 seconds before playing the next random track
            float waitTime = UnityEngine.Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(waitTime);
        }
    }

    private AudioClip GetRandomClip()
    {
        if (musicTracks.Length == 1)
        {
            lastTrackIndex = 0;
            return musicTracks[0];
        }

        // Prevent the exact same song from playing twice in a row
        int randomIndex = UnityEngine.Random.Range(0, musicTracks.Length);
        while (randomIndex == lastTrackIndex)
        {
            randomIndex = UnityEngine.Random.Range(0, musicTracks.Length);
        }

        lastTrackIndex = randomIndex;
        return musicTracks[randomIndex];
    }
}