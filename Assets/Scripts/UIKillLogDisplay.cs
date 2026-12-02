using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIKillLogDisplay : MonoBehaviour {
    [SerializeField] private TMP_Text _killTime;
    [SerializeField] private TMP_Text _KillerName;
    [SerializeField] private TMP_Text _VictimeName;
    [SerializeField] private Image _killSprite;
    [SerializeField] private Image _VictimeSprite;


    public void SetUpLog(KillLog kl) {
        _killTime.text = kl.KillTime.ToString();
        _KillerName.text = StaticData.Player[kl.KillerId].PlayerName;
        _killSprite.color = StaticData.Player[kl.KillerId].PlayerColor;
        _VictimeName.text = StaticData.Player[kl.VictimeId].PlayerName;
        _VictimeSprite.color = StaticData.Player[kl.VictimeId].PlayerColor;
    }
}