using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SceneManagement;

public class gameover : MonoBehaviour
{
    // åĞå ÇáÏÇáÉ ÊÓÊÏÚì ÚäÏ ÇáÖÛØ Úáì ÇáÒÑ
    public void LoadNewScene()
    {
        SceneManager.LoadScene("main menu"); // ÛíøÑ "GameScene" Åáì ÇÓã ÇáÓíä Çááí ÈÏß ÊİÊÍå
    }
}
