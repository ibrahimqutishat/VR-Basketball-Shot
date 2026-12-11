using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SceneManagement;
public class mnu : MonoBehaviour
{
    // åĞå ÇáÏÇáÉ ÊÓÊÏÚì ÚäÏ ÇáÖÛØ Úáì ÇáÒÑ
    public void LoadNewScene()
    {
        SceneManager.LoadScene("SampleScene"); // ÛíøÑ "GameScene" Åáì ÇÓã ÇáÓíä Çááí ÈÏß ÊİÊÍå
    }
    public void LoadNewScenee()
    {
        SceneManager.LoadScene("main menu"); // ÛíøÑ "GameScene" Åáì ÇÓã ÇáÓíä Çááí ÈÏß ÊİÊÍå
    }
}