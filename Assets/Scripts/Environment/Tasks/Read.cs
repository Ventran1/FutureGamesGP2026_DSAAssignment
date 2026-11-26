using Environment;
using Environment.Tasks;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Utilies;

namespace Assets.Scripts.Environment.Tasks {
    [CreateAssetMenu(fileName = "Read Jason", menuName = "")]
    public class Read : Task {

        [SerializeField] private TextAsset json_file;
        public Student_c[] employee;

        

        public override void Execute()
        {
            if(json_file == null) { return; }

            employee = JsonUtility.FromJson<StudenArray_c>(json_file.text)?.employees;

            if(employee == null || employee.Length <= 0) { return; }

            foreach(Student_c employeee in employee) {
                
                Array.Sort(employeee.lastEntranceInEngineRoom.ToIntArray());

                Debug.Log("Name: " + employeee.name + ".\n" +
                    "Employee_ID:" + employeee.employeeId + ".\n" +
                    "Has engine room clearence:" + employeee.hasEngineRoomClearance + ".\n" +
                    "First Time visit:" + employeee.lastEntranceInEngineRoom + ".\n" +
                    "Lateset Time visit:" + employeee.lastExitFromEngineRoom + ".\n");
            }

        }
    }
}
