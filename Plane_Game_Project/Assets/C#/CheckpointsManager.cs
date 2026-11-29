using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CheckpointsManager : MonoBehaviour
{
    public List<Checkpoint> Checkpoints;
    public TextMeshProUGUI CheckpointsText;

    [NonSerialized] public int CompletedCheckpoints;

    [Space(20)]
    [Header("Win panel")]
    public TextMeshProUGUI StatsText;
    public GameObject WinPanel;
    public Button RestartButton1;
    public Button RestartButton2;


    private void Start()
    {
        CompletedCheckpoints = 0;
        UpdateCheckpoints();

        RestartButton1.onClick.AddListener(Restart);
        RestartButton2.onClick.AddListener(Restart);
    }

    public void UnlockNextCheckpoint()
    {
        CompletedCheckpoints++;
        UpdateCheckpoints();
    }

    private void UpdateCheckpoints()
    {
        for (int i = 0; i < Checkpoints.Count; i++)
        {
            if (Checkpoints[i])
            {
                Checkpoints[i].gameObject.SetActive(i == CompletedCheckpoints);
            }   
        }
        CheckpointsText.text = "Checkpoints " + CompletedCheckpoints + "/" + Checkpoints.Count;

        if (Checkpoints.Count == CompletedCheckpoints)
        {
            WonVoid();
        }
    }

    void WonVoid()
    {
        WinPanel.gameObject.SetActive(true);

        float bestTime = PlayerPrefs.GetFloat("best");

        if (bestTime > Time.time || bestTime == 0)
        {
            bestTime = Time.time;
        }

        StatsText.text = "Time: " + Time.time.ToString("F2") + " s\n" + "Best: " + bestTime.ToString("F2") + " s";

        if (PlayerPrefs.GetFloat("best") > Time.time || PlayerPrefs.GetFloat("best") == 0)
        {
            PlayerPrefs.SetFloat("best", Time.time);
            PlayerPrefs.Save();
        }
    }
    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}





