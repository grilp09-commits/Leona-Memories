using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class BaseLevelCotroller : MonoBehaviour
{
    public static BaseLevelCotroller Instance;

    [SerializeField] private GameObject mainLocation;

    protected bool ñanMove = true;
    protected bool canInteract = true;

    public bool CanMove => ñanMove;
    public bool CanInteract => canInteract;

    private void Awake()
    {
        Instance = this;
    }

    public virtual void StartMiniGame(int miniGameId)
    {
        if (mainLocation != null)
        {
            mainLocation.SetActive(false);
        }
        ñanMove = false;
        canInteract = false;
    }

    public void EndMiniGame()
    {
        if (mainLocation != null)
        {
            mainLocation.SetActive(true);
        }
        ñanMove = true;
        canInteract = true;
    }

    //public void StartDialogue(Scenario scenario)
    //{
    //    if (DialogueController.Instance != null)
    //    {
    //        ñanMove = false;
    //        canInteract = false;
    //        DialogueController.Instance.StartDialog(scenario);
    //    }
    //    else
    //    {
    //        Debugger.CheckNull(DialogueController.Instance, gameObject, nameof(DialogueController));
    //    }
    //}

    public void EndDialogue()
    {
        ñanMove = true;
        canInteract = true;
    }


    public void SceneChange(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void StartCutscene()
    {
        ñanMove = false;
        canInteract = false;
    }

    public void EndCutscene()
    {
        ñanMove = true;
        canInteract = true;
    }
}
