using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ItemPlace : Interactable
{
    [SerializeField] private Item _requireItem;
    [SerializeField] private GameObject _projection;

    private Collider _trigger;
    private Player _player;

    private void Awake()
    {
        _trigger = GetComponent<Collider>();
        _player = FindAnyObjectByType<Player>();
    }

    private void Update()
    {
        bool isItem = _player.PlayerHand.CurrentItem == _requireItem;

        _trigger.enabled = isItem;
        _projection.SetActive(isItem);
    }

    public override void Interact(PlayerInteractive interactive)
    {
        base.Interact(interactive);

        var item = interactive.Hand.CurrentItem;

        if (item == _requireItem)
        {
            interactive.Hand.DropItem();
            _requireItem.SetBlockInteract(true);
            _requireItem.PickUp(transform);
        }
    }
}