using UnityEditor;
using UnityEngine;

public class SpeedMessurment 
{
    private double timer;
    private bool task_compiling = false;

    public void StartTimer()
    {
        timer = EditorApplication.timeSinceStartup;
    }
    public void StopTimer()
    {
        double taks_compiled = EditorApplication.timeSinceStartup - timer;
        Debug.Log("Task took: " + taks_compiled.ToString("f4") + " seconds.");
    }
    public void Update()
    {
        if (task_compiling)
        {
            if(EditorApplication.isCompiling)
            {
                task_compiling = true;
                StartTimer();
            }
            else if(!EditorApplication.isCompiling)
            {
                task_compiling = false;
                StopTimer(); 
            }
        }

    }
}
