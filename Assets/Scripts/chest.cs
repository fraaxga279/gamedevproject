using UnityEngine;

public class chest : MonoBehaviour, interactable {
    [SerializeField] private item_data item;
    [SerializeField] private player_inv inventory;
    [SerializeField] private Animator animator;
    private bool open = false;
    private bool isEmpty = false;
    public void Interact(){
        if (Time.timeScale == 0f){
            return;
        }
        open = !open;
        if (animator != null){
            animator.SetBool("open", open);
        }
        if (!open){
            return;
        }
        if (isEmpty){
            Debug.Log("пПусто");
            return;
        }
        if (inventory.tryadditem(item)){
            isEmpty = true;
        } else {
            Debug.Log("инвентарь переполнен");
        }
}
    public void Init(item_data newitem, player_inv newinventory){
        item = newitem;
        inventory = newinventory;
        isEmpty = false;
    }
}