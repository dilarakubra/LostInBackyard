using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Detection")]
    public float interactionRadius = 1.5f;
    public LayerMask interactableLayer;

    [Header("UI")]
    public TextMeshProUGUI promptText;
    public TextMeshProUGUI messageText;
    public RectTransform promptContainer;

    private IInteractable _current;

    void Start()
    {
        if (messageText == null)
            messageText = GameObject.Find("MessageText")?.GetComponent<TextMeshProUGUI>();
        if (promptText == null)
            promptText = GameObject.Find("PromptText")?.GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        DetectNearest();

        if (_current != null && Input.GetKeyDown(KeyCode.E))
        {
            _current.OnInteract();
            HidePrompt();
        }
    }

    void DetectNearest()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactionRadius, interactableLayer);

        IInteractable nearest = null;
        float bestDist = Mathf.Infinity;

        foreach (var hit in hits)
        {
            IInteractable interactable = hit.GetComponent<IInteractable>();
            if (interactable == null)
                interactable = hit.GetComponentInParent<IInteractable>();
            if (interactable == null) continue;

            float d = Vector2.Distance(transform.position, hit.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                nearest = interactable;
            }
        }

        if (nearest != _current)
        {
            _current?.OnPlayerExit();
            _current = nearest;
            _current?.OnPlayerEnter();

            if (_current != null)
            {
                ShowPrompt(_current.PromptText);
                HideMessage();
            }
            else
            {
                HidePrompt();
                HideMessage();
            }
        }
    }

    public void ShowMessage(string msg)
    {
        if (messageText == null)
        {
            Debug.LogError("messageText NULL! Inspector'da ata.");
            return;
        }
        messageText.text = msg;
        messageText.gameObject.SetActive(true);
    }

    public void HideMessage()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    public void ShowPrompt(string msg)
{
    if (promptContainer == null) return;
    
    if (promptText != null)
        promptText.text = msg;

    if (_current != null)
    {
        Vector3 worldPos = ((MonoBehaviour)_current).transform.position + Vector3.up * 1f;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
        promptContainer.position = screenPos;
    }

    promptContainer.gameObject.SetActive(true);
}

public void HidePrompt()
{
    if (promptContainer != null)
        promptContainer.gameObject.SetActive(false);
}

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}