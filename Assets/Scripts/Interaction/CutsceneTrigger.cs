using FMOD.Studio;
using FMODUnity;
using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class CutsceneTrigger : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private VideoClip videoClip;
    [SerializeField] private float cutsceneDuration = 6f; // длительность катсцены в секундах
    [SerializeField] private EventReference fmodEvent;

    private bool isActive = false;
    private Coroutine cutsceneCoroutine;
    private EventInstance musicInstance;

    private void Start()
    {
        videoPlayer.playOnAwake = false;
        musicInstance = RuntimeManager.CreateInstance(fmodEvent);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isActive && collision.CompareTag("Player"))
        {
            StartCutscene();
        }
    }

    private void StartCutscene()
    {
        isActive = true;

        videoPlayer.clip = videoClip;
        videoPlayer.Play();

        musicInstance.start();

        BaseLevelCotroller.Instance.StartCutscene();

        cutsceneCoroutine = StartCoroutine(EndCutsceneAfterDelay(cutsceneDuration));
    }

    private IEnumerator EndCutsceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        EndCutscene();
    }

    public void EndCutscene()
    {
        if (cutsceneCoroutine != null)
        {
            StopCoroutine(cutsceneCoroutine);
            cutsceneCoroutine = null;
        }

        videoPlayer.Stop();

        if (musicInstance.isValid())
        {
            musicInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            musicInstance.release();
        }

        BaseLevelCotroller.Instance.EndCutscene();

        Destroy(gameObject);
    }
}