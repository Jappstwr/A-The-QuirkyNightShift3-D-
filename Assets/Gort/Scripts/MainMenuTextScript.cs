using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenuTextScript : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public MainMenuManager MMM;

    public AudioClip InterractSound;
    public AudioClip HoverSound;

    public bool isNewGame;
    public bool isContinue;
    public bool isOptions;
    public bool isCredits;
    public bool isExit;
    public bool isReturn;

    [Header("Hover Settings")]
    public float hoverScale = 1.2f;
    public float animationSpeed = 8f;

    private Vector3 originalScale;
    private Vector3 targetScale;

    private void Start()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * animationSpeed
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SoundFXScript.Instance.PlaySoundEffect(HoverSound, 0.5f);

        targetScale = originalScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        SoundFXScript.Instance.PlaySoundEffect(InterractSound, 1f);

        Debug.Log(gameObject.name + " was clicked!");

        if (isNewGame)
        {
            SceneManager.LoadScene(1);
        }
        else if (isContinue)
        {

        }
        else if (isOptions)
        {
            Debug.Log("Options selected!");
            MMM.Options();
        }
        else if (isCredits)
        {
            Debug.Log("Credits selected!");
            MMM.Credits();
        }
        else if (isExit)
        {

        }
        else if (isReturn)
        {
            Debug.Log("Return selected!");
            MMM.Return();
        }
    }

    private void OnDisable()
    {
        targetScale = originalScale;
        transform.localScale = originalScale;
    }
}
