using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Button btn;

    void Start()
    {
        btn.onClick.Invoke();
        btn.onClick.AddListener(test);
    }
    public void test()
    {

    }

    public void LoadScene(int SceneID)
    {
        SceneManager.LoadScene(SceneID);
    }
    public void ApplicationQuit()
    {
        Application.Quit();
    }

}




public class EnemyBase
{
    public List<Parts> partss;
}


public class Parts
{
    public enum PartType partType;
}

public enum PartType
{
    None,
    Eye,
    Arm,
    Leg,
    Body
}