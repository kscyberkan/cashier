using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UILogin : MonoBehaviour
{
    [SerializeField] private TMP_InputField _usernameInput;
    [SerializeField] private TMP_InputField _passwordInput;

    protected void Awake()
    {
        EventManager.onAcceptLogin += OnAcceptLogin;
    }

    private void OnAcceptLogin(UserData data)
    {
        ProgramController.loginTemp = new LoginTemp(_usernameInput.text, _passwordInput.text);
        ProgramController.UpdateUserData(data);
        SceneManager.LoadScene("Menu");
    }

    public void OnClickLogin()
    {
        PacketHandler.SendLogin(_usernameInput.text, _passwordInput.text);
    }

    protected void OnDestroy()
    {
        EventManager.onAcceptLogin -= OnAcceptLogin;
    }
}
