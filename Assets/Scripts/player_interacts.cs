using UnityEngine;
using System.Collections.Generic;

public class player_interacts : MonoBehaviour{
    private List<interactable> nearby = new List<interactable>();
    private void OnTriggerEnter(Collider other){
        interactable obj = other.GetComponent<interactable>();
        if (obj != null && !nearby.Contains(obj)){
            nearby.Add(obj);
        }
    }
    private void OnTriggerExit(Collider other){
        interactable obj = other.GetComponent<interactable>();
        if (obj != null) {
            nearby.Remove(obj);
        }
    }
    private void Update(){
        if (Input.GetKeyDown(KeyCode.E) && nearby.Count > 0) {
            nearby[0].Interact();
        }
    }
}