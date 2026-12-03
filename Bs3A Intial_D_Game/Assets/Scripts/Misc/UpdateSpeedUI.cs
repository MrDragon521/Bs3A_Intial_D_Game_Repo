using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpdateSpeedUI : MonoBehaviour
{
    public Player player;
    private TextMeshProUGUI speedometerText;

    private void Awake()
    {
       speedometerText = GetComponent<TextMeshProUGUI>();
    }

    private void LateUpdate()
    {
        speedometerText.text = "speed: " + Mathf.Round(player.currentSpeed).ToString();
    }
}
