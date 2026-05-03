using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UserData
{
    public int id { get; private set; }
    public string username { get; private set; }

    public UserData(int id, string username)
    {
        this.id = id;
        this.username = username;
    }
}

public class LoginTemp
{
    public string username { get; private set; }
    public string password { get; private set; }

    public LoginTemp(string username, string password)
    {
        this.username = username;
        this.password = password;
    }
}

public class ProgramController : MonoBehaviour
{
    public static LoginTemp loginTemp { get; set; }
    public static ProgramController instance { get; private set; }
    public static UserData userData { get; private set; }
    public static void UpdateUserData(UserData data)
    {
        userData = data;
    }

    public delegate void OnReconnectedAction();
    public static event OnReconnectedAction onReconnected;

    protected void Awake()
    {
        if (instance)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        Application.runInBackground = true;
        WebSocketClient.OnDisconnected += OnDisconnected;

        Init();
    }

    private void Init()
    {
        userData = null;
        Connect();
    }

    private async void Connect()
    {
        if (!Application.isPlaying) return;

        if (await WebSocketClient.Connect())
        {
            //SceneManager.LoadScene("Login");
            
            loginTemp = new LoginTemp("kanut308", "zxcvbnma");
            PacketHandler.SendLogin(loginTemp.username, loginTemp.password);
            EventManager.onAcceptLogin += OnAcceptLogin;
        }
        else
        {
            Connect();
        }
    }

    private void OnAcceptLogin(UserData data)
    {
        EventManager.onAcceptLogin -= OnAcceptLogin;
        UpdateUserData(data);
        SceneManager.LoadScene("Menu");
    }

    private void OnDisconnected()
    {
        Reconnect();
    }

    private bool reconnecting = false;
    private async void Reconnect()
    {
        await new WaitForSeconds(1);

        if (!Application.isPlaying || reconnecting) return;

        reconnecting = true;

        if (await WebSocketClient.Connect())
        {
            if (userData != null)
            {
                EventManager.onAcceptLogin += ReconnectOnAcceptLogin;
                PacketHandler.SendLogin(loginTemp.username, loginTemp.password);
            }
        }
        else
        {
            Reconnect();
        }

        reconnecting = false;
    }

    private void ReconnectOnAcceptLogin(UserData data)
    {
        userData = data;
        EventManager.onAcceptLogin -= ReconnectOnAcceptLogin;
        onReconnected?.Invoke();
    }

    protected void OnDestroy()
    {
        WebSocketClient.OnDisconnected -= OnDisconnected;
    }
}
