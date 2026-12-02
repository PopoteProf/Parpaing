using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPlayerHealth : MonoBehaviour
{
    [SerializeField] private TMP_Text _txtPlayerName;
    [SerializeField] private Image _imgPanel;
    [SerializeField] private Image _imgHealthBar;
    [SerializeField] private GameObject _panelDeath;
    [SerializeField] private GameObject _panelRespawn;
    [SerializeField] private TMP_Text _txtRespawnCounter;
    
    private PlayerController _playerController;


    public void SetupPanel(Color color, string playerName, PlayerController playerController) {
        _txtPlayerName.text = playerName;
        _imgPanel.color = color;
        _imgHealthBar.fillAmount = 1;
        playerController.OnPlayerHealthChange+= PlayerControllerOnOnPlayerHealthChange;
        playerController.OnPlayerDeath+= PlayerControllerOnOnPlayerDeath;
        _panelRespawn.SetActive(false);
        gameObject.SetActive(true);
    }

    private void PlayerControllerOnOnPlayerDeath(object sender, PlayerController e) {
        _panelRespawn.SetActive(true);
    }

    private void PlayerControllerOnOnPlayerHealthChange(object sender, float e) {
        _imgHealthBar.fillAmount = e;
    }

    public void ManagerRespawnTimer(int time)
    {
        _txtRespawnCounter.text = "Respawn : "+time.ToString();
    }
    
}
