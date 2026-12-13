using UnityEngine;

public class Window : MonoBehaviour, IInteractable
{
    public string PromptText => "[E] Look";

    [TextArea]
    public string windowMessage = "Something seems different outside...";

    private PlayerInteraction _player;

    void Start()
    {
        _player = FindObjectOfType<PlayerInteraction>();
    }

    public void OnPlayerEnter() { }

    public void OnPlayerExit()
    {
        _player?.HideMessage();
    }

    public void OnInteract()
    {
        _player?.ShowMessage(windowMessage);
    }
}