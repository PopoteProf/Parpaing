using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;
using Random = UnityEngine.Random;

[RequireComponent(typeof(MultiplayerEventSystem))]
public class UILobbyPlayerPanel : MonoBehaviour
{
    public event EventHandler<string> OnPlayerChangeName;
    public event EventHandler<Color> OnPlayerChangeColor;
    public event EventHandler<bool> OnPlayerChangeReady;
    public event EventHandler<UILobbyPlayerPanel> OnLobbyPlayerPanelDestroy;
    
    
    
    [Space(10)]
    [SerializeField] private TMP_Text _txtPlayerId;
    [SerializeField] private TMP_Dropdown _dropdownPlayerName;
    [SerializeField] private string[] _names = new[]{"Marcel", "Lore", "Yoan", "Fred"};
    [SerializeField] private TMP_Dropdown _dropdownPlayerColor;
    [SerializeField] private Sprite _defaultSprite;
    [SerializeField] private Color[] _colors = new[]
        { Color.firebrick, Color.darkGreen, Color.darkCyan, Color.darkOrange };
    [SerializeField] private Button _bpReady;
    [SerializeField] private GameObject _panelReady;
    
    public InputSystemUIInputModule InputSystemUIInputModule=> _inputSystemUIInputModule;
    private InputSystemUIInputModule _inputSystemUIInputModule;
    private MultiplayerEventSystem _multiplayerEventSystem;

    public bool IsReady => _isReady;
    private bool _isReady;
    

    public void SetupPanel(int playerid) {
        _txtPlayerId.text = "Player " + (playerid+1).ToString();
    }

    public void UnReady() {
        _isReady = false;
        _multiplayerEventSystem.SetSelectedGameObject(_bpReady.gameObject);
        OnPlayerChangeReady?.Invoke(this, false);
        _panelReady.SetActive(false);
    }

    private void Awake() {
        _inputSystemUIInputModule = GetComponent<InputSystemUIInputModule>();
        _multiplayerEventSystem = GetComponent<MultiplayerEventSystem>();
        
        _dropdownPlayerName.ClearOptions();
        _dropdownPlayerName.AddOptions(_names.ToList());
        _dropdownPlayerName.onValueChanged.AddListener(UIChangePlayerName);
        
        _dropdownPlayerColor.ClearOptions();
        List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();
        foreach (var color in _colors) options.Add(new TMP_Dropdown.OptionData("0", _defaultSprite, color));
        _dropdownPlayerColor.AddOptions(options);
        _dropdownPlayerColor.onValueChanged.AddListener(UIChangePlayerColor);
        
        _bpReady.onClick.AddListener(UIPlayerReady);
    }
    
    private void UIChangePlayerName(int index) {
       OnPlayerChangeName?.Invoke(this, _names[index]);
    }

    private void UIChangePlayerColor(int index)
    {
        OnPlayerChangeColor?.Invoke(this, _colors[index]);
    }

    private void UIPlayerReady() {
        _isReady = true;
        OnPlayerChangeReady?.Invoke(this, true);
        _multiplayerEventSystem.SetSelectedGameObject(null);
        _panelReady.SetActive(true);
    }

    public void DestroyPanel() {
        OnLobbyPlayerPanelDestroy?.Invoke(this, this);
        Destroy(gameObject);
    }

    public void SelectRandomSetting() {
        int nameIndex = Random.Range(0, _names.Length);
        int colorIndex = Random.Range(0, _colors.Length);
        _dropdownPlayerName.value = nameIndex;
        _dropdownPlayerName.onValueChanged.Invoke(nameIndex);
        _dropdownPlayerColor.value = colorIndex;
        _dropdownPlayerColor.onValueChanged.Invoke(colorIndex);
    }
    
}