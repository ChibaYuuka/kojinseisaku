using UnityEngine;
using TMPro;
using System.Collections;

public class PasswordController : MonoBehaviour
{
    public GameObject passwordPanel;
    public TMP_Text passwordText;
    public TMP_Text messageText;
    public Transform shutter;

    public string correctPassword = "253264";
    public CameraFollow cameraFollow;
    public float messageDuration = 3f;
    public float missmessageDuration = 1f;
    private string inputPassword = "";
    private bool isChecking = false;

    void Start()
    {
        passwordPanel.SetActive(false);
    }

    public void OpenPanel()
    {
        // すでに開いている場合は何もしない
        if (passwordPanel.activeSelf) return;

        passwordPanel.SetActive(true);

        inputPassword = "";
        isChecking = false;
        passwordText.text = "______";
        messageText.text = "";

        // カーソル表示
        cameraFollow.SetCursorState(true);
    }

    public void AddNumber(string number)
    {
        if (isChecking) return;

        if (inputPassword.Length >= 6) return;

        inputPassword += number;
        passwordText.text = inputPassword;

        Debug.Log("現在の入力：" + inputPassword);
    }

    public void ClearPassword()
    {
        if (isChecking) return;
        inputPassword = "";
        passwordText.text = "______";
        messageText.text = "";

        Debug.Log("入力をリセットしました");
    }

    public void CheckPassword()
    {
        if (isChecking) return;
        if (inputPassword.Length != 6)
        {
            messageText.text = "6桁入力してください";
            return;
        }

        if (inputPassword == correctPassword)
        {
            StartCoroutine(CorrectPassword());
        }
        else
        {
            StartCoroutine(WrongPassword());
        }
    }

    // 正解時
    IEnumerator CorrectPassword()
    {
        isChecking = true;

        messageText.text = "正解！扉が開いた！";

        shutter.position += new Vector3(0, 5, 0);

        yield return new WaitForSeconds(messageDuration);

        ClosePanel();
    }

    // 不正解時
    IEnumerator WrongPassword()
    {
        isChecking = true;

        messageText.text = "不正解です";

        yield return new WaitForSeconds(missmessageDuration);

        inputPassword = "";
        passwordText.text = "______";
        messageText.text = "";

        isChecking = false;
    }

    public void ClosePanel()
    {
        passwordPanel.SetActive(false);
        isChecking = false;
        // カーソルを隠して視点操作に戻る
        cameraFollow.SetCursorState(false);
    }
}