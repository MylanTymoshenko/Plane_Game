using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CheckpointsManager : MonoBehaviour
{
    public List<Checkpoint> Checkpoints;
    public TextMeshProUGUI CheckpointsText;

    [NonSerialized] public int CompletedCheckpoints;

    private void Start()
    {
        CompletedCheckpoints = 0;
        UpdateCheckpoints();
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
    }
}