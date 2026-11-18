using Environment;
using Environment.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.Environment.Tasks
{
    [CreateAssetMenu(fileName = "Search_Task", menuName = "")]
    public class Search_Task : Task
    {

        [SerializeField] private TextAsset json_file;
        private Student_c[] employee;

        private static int BinarySearch(List<Student_c> element ,string x)
        {
            int low = 0;
            int high = element.Count - 1;
            int median = (int) ( (low + high) / 2);

            while(element[median].lastEntranceInEngineRoom != x && low < high)
            {
                if(element[median].lastEntranceInEngineRoom == x) { return median; }

                if(element[median].lastEntranceInEngineRoom == null) { low = median + 1; }
                //else { high = element[median] - 1; }

                median = (int) ( (low + high) / 2);

            }
            return (element[median].lastEntranceInEngineRoom != x) ? -1 : median;
        }

        public override void Execute()
        {
            string x = "2234-08-09T22:13:12";

            List<Student_c> elements = new();

            /*for(int i = 0; i < employee.Length; i++)
            {
                elements.Add(employee[i].lastExitFromEngineRoom.ToIntArray()[1] );
            }*/

            BinarySearch(elements, x);

            foreach(Student_c employeee in employee) {

                

                Debug.Log("Name: " + employeee.name + ".\n" +
                    "Employee_ID:" + employeee.employeeId + ".\n" +
                    "Has engine room clearence:" + employeee.hasEngineRoomClearance + ".\n" +
                    "First Time visit:" + employeee.lastEntranceInEngineRoom + ".\n" +
                    "Lateset Time visit:" + employeee.lastExitFromEngineRoom + ".\n");
            }
        }
    }
}
