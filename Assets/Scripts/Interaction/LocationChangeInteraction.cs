using FMOD;
using FMODUnity;
using System.Collections;
using UnityEngine;

public class LocationChangeInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject prevLocation;
    [SerializeField] private GameObject nextLocation;
    [SerializeField] private GameObject soundObject;

    public void Interact()
    {
        soundObject.SetActive(false);
        StartCoroutine(DelayedStart());
    }

    private IEnumerator DelayedStart()
    {
        soundObject.SetActive(true);
        yield return 1;
        prevLocation.SetActive(false);
        nextLocation.SetActive(true);
    }
}
