using UnityEngine;
using System.Collections.Generic;
public class player_inv : MonoBehaviour{
    [SerializeField] private int size = 3;
    private List<item_data> items = new List<item_data>();
    public bool tryadditem(item_data item){
        if (item == null || items.Count >= size) {
            return false;
        }
        items.Add(item);
        Debug.Log("забрали " + item.name);
        return true;
    }
    public List<item_data> takeall(){
        List<item_data> result = new List<item_data>(items);
        items.Clear();
        return result;
    }
    public int countitems(item_type type){
        int count = 0;
        foreach (item_data item in items){
            if (item.type == type){
                count++;
            }
        }
        return count;
    }
}
