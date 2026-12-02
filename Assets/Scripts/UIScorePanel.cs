using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIScorePanel : MonoBehaviour {
    [SerializeField] private Button _mainMenuButton;
    [SerializeField] private UIKillLogDisplay _prfUIKillLogDisplay;
    [SerializeField] private Transform _transformLogHolder;
    [SerializeField] private string _SceneMenuName;

    private void Start() {
        foreach (var killLog in StaticData.KillLogs) {
            UIKillLogDisplay UIKillLog=Instantiate(_prfUIKillLogDisplay, _transformLogHolder);
            UIKillLog.SetUpLog(killLog);
        }

        _mainMenuButton.onClick.AddListener(UILoadMenuScene);
    }

    private void UILoadMenuScene() {
        StaticData.ClearPlayers();
        SceneManager.LoadScene(_SceneMenuName);
    }
}
