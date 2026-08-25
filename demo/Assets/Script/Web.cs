
using IGG.Game.Managers.NativePlatform;
using UnityEngine;

public class Web : MonoBehaviour
{
    // Start is called before the first frame update
    private IGGSdkLogin m_login;
    void Start()
    {
        m_login = new IGGSdkLogin();
        m_login.InitSdk();
    }

    // Update is called once per frame
    void Update()
    {
        
    }



}
