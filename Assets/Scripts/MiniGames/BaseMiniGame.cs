using UnityEngine;

public abstract class BaseMiniGame : MonoBehaviour
{
    public static BaseMiniGame Instance;

    [SerializeField] protected GameObject uiPanel;

    protected bool isPlaying = false;

    protected virtual void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
    }

    public virtual void StartGame()
    {
        gameObject.SetActive(true);
        isPlaying = true;
        Debug.Log("Мини-игра началась!");
    }

    public virtual void EndGame()
    {
        isPlaying = false;
        gameObject.SetActive(false);
        BaseLevelCotroller.Instance.EndMiniGame();
        Debug.Log("Мини-игра закончилась!");
    }
}
