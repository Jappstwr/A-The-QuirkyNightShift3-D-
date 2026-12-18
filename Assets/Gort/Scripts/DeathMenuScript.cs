using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class DeathMenuScript : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public AudioClip InterractSound;
    public AudioClip HoverSound;

    public bool isRestart;
    public bool isMainMenu;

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

        if (isRestart)
        {
            SceneManager.LoadScene(1);
        }
        else if (isMainMenu)
        {
            SceneManager.LoadScene(0);
        }
    }

    private void OnDisable()
    {
        targetScale = originalScale;
        transform.localScale = originalScale;
    }
}
