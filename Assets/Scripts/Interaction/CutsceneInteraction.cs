using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class CutsceneInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private PlayableDirector playableDirector;
    [SerializeField] private GameObject cutsceneObject;
    [SerializeField] private List<ReplacSprite> modifiedSprites;

    private void OnEnable()
    {
        playableDirector.stopped += OnCutsceneStopped;
    }

    private void OnDisable()
    {
        playableDirector.stopped -= OnCutsceneStopped;
    }

    public void Interact()
    {
        StartCoroutine(DelayedStart());
    }

    private IEnumerator DelayedStart()
    {
        yield return null;
        BaseLevelCotroller.Instance.StartCutscene();
        StartCutscene();
    }

    private void StartCutscene()
    {
        playableDirector.Play();
    }

    private void OnCutsceneStopped(PlayableDirector director)
    {
        StopCutscene();
    }

    private void StopCutscene()
    {
        foreach(var c in modifiedSprites)
        {
            c.spriteRenderer.sprite = c.newSprite;
        }
        BaseLevelCotroller.Instance.EndCutscene();


        Destroy(cutsceneObject);
    }
}

[System.Serializable]
public class ReplacSprite
{
    public SpriteRenderer spriteRenderer;
    public Sprite newSprite;
}