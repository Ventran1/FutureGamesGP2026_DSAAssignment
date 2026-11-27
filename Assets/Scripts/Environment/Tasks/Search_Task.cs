using Environment;
using Environment.Tasks;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Environment.Tasks
{
    [CreateAssetMenu(fileName = "Search_Task", menuName = "")]
    public class Search_Task : Task
    {

        [SerializeField] private TextAsset json_file;
        [SerializeField] private Read read;

        private SpeedMessurment sm = new();
        private static int BinarySearch(List<Student_c> element ,string x)
        {
            int low = 0;
            int high = element.Count - 1;
            int median = (int) ( (low + high) / 2);

            while(element[median].lastEntranceInEngineRoom != x && low < high)
            {
                if(element[median].lastEntranceInEngineRoom == x) { return median; }

                if(element[median].lastEntranceInEngineRoom == null) { low = median + 1; }
                else { high = element[median].lastEntranceInEngineRoom.Length; }

                median = (int) ( (low + high) / 2);

            }
            return (element[median].lastEntranceInEngineRoom != x) ? -1 : median;
        }

        public override void Execute()
        {
            sm.StartTimer();

            string x = "2234-08-09T22:13:12";

            List<Student_c> elements = new(read.employee);
           
            for(int i = 0; i < read.employee.Length; i++)
            {
                elements.Add(read.employee[i] );
            }

            Student_c s = elements[BinarySearch(elements, x)];

            Debug.Log("Name: " + s.name + ".\n" +
                 "Employee_ID:" + s.employeeId + ".\n" +
                 "Has engine room clearence:" + s.hasEngineRoomClearance + ".\n" +
                 "First Time visit:" + s.lastEntranceInEngineRoom + ".\n" +
                 "Lateset Time visit:" + s.lastExitFromEngineRoom + ".\n");

            sm.StopTimer();
        }
    }
}
