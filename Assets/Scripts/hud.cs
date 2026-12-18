using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class hud : MonoBehaviour {
    [SerializeField] private cart telezhka;
    [SerializeField] private player_inv inventory;
    [SerializeField] private Slider hp;
    [SerializeField] private Text hptext;
    [SerializeField] private Text kapustastext;
    [SerializeField] private Text fixiktext;
    [SerializeField] private Text deliveredtext;
    [SerializeField] private GameObject endpanel;
    [SerializeField] private Text resulttext;
    [SerializeField] private Button restartbutton;
    private void Start(){
        endpanel.SetActive(false);
        restartbutton.onClick.AddListener(restart);
        hp.maxValue = telezhka.MaxHp;
    }
    private void Update(){
        hp.value = telezhka.Hp;
        hptext.text = "хп: " + Mathf.CeilToInt(telezhka.Hp) + "/" + telezhka.MaxHp;
        kapustastext.text = "капуст: " + inventory.countitems(item_type.kapusta);
        fixiktext.text = "чинилок: " + inventory.countitems(item_type.repair);
        deliveredtext.text = "доставили капуст: " + telezhka.Delivered + "/" + telezhka.Required;
        if (telezhka.GameOver){
            endpanel.SetActive(true);
        }
        if (telezhka.Won){
            resulttext.text = "вы победили";
            resulttext.color = Color.green;
        } else {
            resulttext.text = "вы проиграли";
            resulttext.color = Color.red;
        }
    }
    public void restart(){
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}   