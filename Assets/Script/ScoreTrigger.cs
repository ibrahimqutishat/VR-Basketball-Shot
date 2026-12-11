using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System.Drawing;
using UnityEngine.SceneManagement; // áæ ÊÓÊÎÏã TextMeshPro

public class ScoreTrigger : MonoBehaviour
{
    public int points = 2;          // ÇáäÞÇØ áßá ÊÓÌíá
    public TMP_Text scoreText;      // ÇáäÕ Çááí íÙåÑ Ýíå ÇáäÊíÌÉ
    private int score = 0;          // ÇáÚÏÇÏ ÇáÏÇÎáí ááäÞÇØ
    public AudioSource Audio;
    public int wining_points = 14;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            score += points;
            UpdateScore();
            Audio.Play();
        }
    }

    void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
    public int GetScore()
    {
        return score;
    }
    public void winsece()
    {
        SceneManager.LoadScene("Win");
    }
    public void Update()
    {
        if (score>=wining_points)
            winsece();
    }
}