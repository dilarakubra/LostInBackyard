using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    public string PromptText => isOpen ? "[E] Kapat" : "[E] Aç";

    private bool isOpen = false;
    private PlayerInteraction _player;
    private Animator _animator;  // varsa

    void Start()
    {
        _player = FindObjectOfType<PlayerInteraction>();
        _animator = GetComponent<Animator>();
    }

    public void OnPlayerEnter() { }

    public void OnPlayerExit()
    {
        _player?.HideMessage();
    }

    public void OnInteract()
{
    isOpen = !isOpen;
    _animator?.SetBool("isOpen", isOpen);
    _player?.ShowMessage(isOpen ? "The door is open." : "The door is closed.");
}
}
