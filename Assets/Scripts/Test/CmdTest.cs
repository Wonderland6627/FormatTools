using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CmdTest : MonoBehaviour
{
    public string cmd;
    public List<string> cmdsList;

    private string info = "";

    private void OnGUI()
    {
        if (GUILayout.Button("Run"))
        {
            info = "";
            FT.FTCmd fTCmd = new FT.FTCmd();
            fTCmd.RunCmd(cmd, Log);
        }

        if (GUILayout.Button("Run List"))
        {
            info = "";
            FT.FTCmd fTCmd = new FT.FTCmd();
            fTCmd.RunCmd(cmdsList, Log);
        }

        if (GUILayout.Button("Thread Run"))
        {
            info = "";
            FT.FTCmd fTCmd = new FT.FTCmd();
            fTCmd.ThreadRunCmd(cmd, Log);
        }

        if (GUILayout.Button("Thread Run List"))
        {
            info = "";
            FT.FTCmd fTCmd = new FT.FTCmd();
            fTCmd.ThreadRunCmd(cmdsList, Log);
        }

        GUILayout.Label(info);
    }

    private void Log(string info)
    {
        Debug.Log(info);
        this.info += "\n" + DateTime.Now.ToString();
        this.info += "\n" + info;
    }
}