using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
public class Cutscene : MonoBehaviour
{
    public DialogueLine[] lines;
    public Image picture;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    public string nextScene;
    private int index = 0;

    bool isShown = false;
    void Start()
    {
        Time.timeScale = 1f;
        Invoke("Show", 2f);
    }
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame && isShown)
        {
            index += 1;
            if (index < lines.Length) { Show(); }
            else { SceneManager.LoadScene(nextScene); }
        }
    }
    void Show()
    {
        if (!isShown)
            isShown = true;


        nameText.text = lines[index].speaker;
        bodyText.text = lines[index].text;
        if (lines[index].portrait != null)
        {
            picture.sprite = lines[index].portrait;
        }
    }
}
