using TMPro;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;

public class PlayerPanel : MonoBehaviour
{
    public GameObject player_name;
    public Checker checker;
    public void SetPlayer(Player player)
    {
        player_name.GetComponent<TMP_Text>().text = player.player_name;
        checker.SetFillColor(player.player_color);
    }
    public void SetActive(bool active = true)
    {
        checker.SetKing(active);
    }
}
