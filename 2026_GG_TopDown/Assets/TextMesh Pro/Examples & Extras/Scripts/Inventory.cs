
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    // 열쇠
    public int keys = 0;
    public TMP_Text keyText;

    // 톱니바퀴
    public int gears = 0;
    public TMP_Text gearText;
    public GameObject gearObject;


    // 아이템 목록
    public List<string> items = new List<string>();

    // 처음 화면 표시
    void Start()
    {
        GameData.keys = keys;
        UpdateUI();
    }

    // UI 업데이트

    void UpdateUI()
    {
        if (keyText != null)
            keyText.text = "열쇠 " + keys;

        if (gearText != null)
            gearText.text = "톱니바퀴 " + gears;

    }

    // 열쇠 획득
    public void AddKey()
    {
        keys++;
        UpdateUI();
        Debug.Log("열쇠 획득!");
    }

    // 톱니바퀴 획득
    public void AddGear()
    {
        gears++;
        items.Add("Gear");

        UpdateUI();

        Debug.Log("톱니바퀴 획득!");

        if (gearObject != null)
        {
            Destroy(gearObject);
        }
    }

    // 톱니바퀴 사용
    public bool UseGear()
    {
        if (gears <= 0)
        {
            Debug.Log("톱니바퀴가 없어!");
            return false;
        }

        gears--;

        if (items.Contains("Gear"))
        {
            items.Remove("Gear");
        }

        UpdateUI();

        Debug.Log("톱니바퀴 사용!");
        return true;
    }

}
