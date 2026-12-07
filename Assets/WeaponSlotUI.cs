using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class WeaponSlotUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI weaponNameText;
    [SerializeField] private Button selectButton;
    [SerializeField] private Image background;
    [SerializeField] private Color selectedColor = new Color(0.3f, 0.8f, 0.3f, 1f);
    [SerializeField] private Color normalColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    [SerializeField] private Image weaponIcon;

    public void Setup(string weaponName, bool isSelected, Sprite icon, Action onSelect)
    {
        weaponNameText.text = weaponName;
        if (weaponIcon != null && icon != null)
            weaponIcon.sprite = icon;
        background.color = isSelected ? selectedColor : normalColor;
        selectButton.onClick.RemoveAllListeners();
        selectButton.onClick.AddListener(() => onSelect());
    }
}