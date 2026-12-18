using UnityEngine;

public class camera_follow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset = new Vector3(0, 6, -8);
    private void LateUpdate(){
        transform.position = player.position + offset;
    }
}
