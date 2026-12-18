using UnityEngine;

public class cart : MonoBehaviour, interactable {
    [SerializeField] private player_inv inventory;
    [SerializeField] private float maxhp = 100f;
    [SerializeField] private float dps = 1f;
    [SerializeField] private int kapustas_to_win = 6;
    private float hp;
    private int delivered = 0;
    private bool lost = false;
    public float Hp => hp;
    public float MaxHp => maxhp;
    public int Delivered => delivered;
    public int Required => kapustas_to_win;
    public bool GameOver => lost;
    public bool Won => lost && delivered >= kapustas_to_win;
    private void Awake(){
        hp = maxhp;
    }
    private void Update(){
        if (lost){
            return;
        }
        hp -= dps * Time.deltaTime;
        if (hp <= 0){
            hp = 0;
            endgame(false);
        }
    }
    public void Interact(){
        if (lost || inventory == null){
            return;
        }
        foreach (item_data item in inventory.takeall()){
            if (item.type == item_type.kapusta){
                delivered++;
            }
            else if (item.type == item_type.repair){
                hp += item.repairpower;
                hp = Mathf.Min(hp, maxhp);
            }
        }
        Debug.Log("закинули " + delivered + "капуст");
        Debug.Log("осталось " + hp + "хп");
        if (delivered >= kapustas_to_win){
            endgame(true);
        }
    }
    private void endgame(bool won){
        lost = true;

        if (won){
            Debug.Log("вы доставили все капусты и победили");
        } else {
            Debug.Log("тележка сломалась и вы проиграли");
        }
        Time.timeScale = 0f;
    }
    
}