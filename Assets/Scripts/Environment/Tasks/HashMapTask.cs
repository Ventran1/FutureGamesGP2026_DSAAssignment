using Environment;
using Environment.Tasks;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Utilies;

namespace Assets.Scripts.Environment.Tasks {
    [CreateAssetMenu(fileName = "Hashmap", menuName = "")]
    public class HashMapTask : Task {

        [SerializeField] private TextAsset json_file;
        [SerializeField] private Read read;
        private Hash_Map hm = new();
        public override void Execute() {

            List<Student_c> elements = new(read.employee);

            for(int i = 0; i < read.employee.Length; i++)
            {
                elements.Add(read.employee[i]);
            }

            foreach (Student_c s in elements) {

                hm.put(s);
               Debug.Log("Name: " + s.name + ".\n" +
                     "Employee_ID:" + s.employeeId + ".\n" +
                     "Has engine room clearence:" + s.hasEngineRoomClearance + ".\n" +
                     "First Time visit:" + s.lastEntranceInEngineRoom + ".\n" +
                     "Lateset Time visit:" + s.lastExitFromEngineRoom + ".\n");
            }
            Student_c a = hm.get("2234-08-09T22:13:12");
        }
    }
}
