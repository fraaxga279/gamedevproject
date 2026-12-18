using UnityEngine;
using System.Collections.Generic;
public class chest_spawner : MonoBehaviour {
    [SerializeField] private chest chestprefab;
    [SerializeField] private player_inv inventory;
    [SerializeField] private Transform spawnpoints;
    [SerializeField] private item_data kapusta;
    [SerializeField] private item_data repair;
    [SerializeField] private int chest_amount = 12;
    [SerializeField] private int kapusta_amount = 8;
    private void Start(){
        List<Transform> points = new List<Transform>();
        foreach (Transform point in spawnpoints)
        {
            points.Add(point);
        }
        if (chest_amount > points.Count || kapusta_amount > chest_amount || kapusta_amount < 0 || chest_amount <=0){
            Debug.LogError("чето не так");
            return;
        }
        for (int i = 0; i < chest_amount; ++i) {
            int index = Random.Range(0, points.Count);
            Transform point = points[index];
            points.RemoveAt(index);
            chest newchest = Instantiate(
                chestprefab,
                point.position,
                Quaternion.identity
            );
            if (i < kapusta_amount){
                newchest.Init(kapusta, inventory);
            } else {
                newchest.Init(repair, inventory);
            }
        }
    }
}

