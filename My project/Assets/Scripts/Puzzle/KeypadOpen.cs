using UnityEngine;
using UnityEngine.InputSystem;

public class KeypadOpen : MonoBehaviour
{
    public PasswordController passwordController;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (passwordController == null) return;

        // パネルが開いている間はクリック判定しない
        if (passwordController.passwordPanel.activeSelf) return;

        if (Mouse.current == null) return;
        if (mainCamera == null) return;

        // マウスが存在するか確認
        if (Mouse.current == null) return;

        // 左クリックされた瞬間
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100f))
            {
                // クリックしたオブジェクトが自分か確認
                if (hit.collider.gameObject == gameObject)
                {
                    Debug.Log("入力装置をクリックした！");

                    passwordController.OpenPanel();
                }
            }
        }
    }
}