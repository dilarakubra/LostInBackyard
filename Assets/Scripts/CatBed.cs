using UnityEngine;

public class CatBed : MonoBehaviour, IInteractable
{
    public string PromptText => "[E] Empty Bed";

    private PlayerInteraction _player;

    void Start()
    {
        _player = FindObjectOfType<PlayerInteraction>();
    }

    public void OnPlayerEnter()
    {
        Debug.Log("CatBed yakinda");
    }

    public void OnPlayerExit()
    {
        Debug.Log("CatBed uzaklasti");
        _player?.HideMessage();
    }

    public void OnInteract()
{
    Debug.Log("E basildi, mesaj gosteriliyor");
    _player?.ShowMessage("My cat isn't here...");
}
}