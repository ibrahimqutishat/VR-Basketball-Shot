using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // مهم جداً لو تستخدم TextMeshPro

public class TimeManager : MonoBehaviour
{
    public float timeLimit = 30f;        // عدد الثواني المحددة
    public ScoreTrigger scoreScript;     // مرجع إلى سكربت السكور
    public TMP_Text timeText;            // النص اللي يعرض الوقت

    private float timer;

    void Start()
    {
        timer = timeLimit; // يبدأ العداد
    }

    void Update()
    {
        // قلل الوقت
        timer -= Time.deltaTime;

        // عرض الوقت على الشاشة
        if (timeText != null)
        {
            // نحافظ على عدم نزول القيمة تحت الصفر
            timeText.text = "Time: " + Mathf.Ceil(Mathf.Max(timer, 0)).ToString();
        }

        // إذا خلص الوقت والسكور أقل من 14 ➜ Game Over
        if (timer <= 0f)
        {
            if (scoreScript != null && scoreScript.GetScore() < 14)
            {
                SceneManager.LoadScene("game over");
            }
        }
    }
}