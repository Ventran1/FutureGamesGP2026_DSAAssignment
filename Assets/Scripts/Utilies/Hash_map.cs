using Environment;
using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utilies
{ 
   public class Hash_Map
   {
       private List<Student_c>[] hash_map;

       public Hash_Map()
       {
            hash_map = new[] { new List<Student_c>() };
       }
       public static int computer_hash(string value_to_hash, int hash_map_length)
       {
           if (hash_map_length == 0)
           {
               return -1;
           }

           
           return (int)(DateTime.Parse(value_to_hash).Ticks % hash_map_length);
       }

       public void put(Student_c new_value)
       {
            int hash = computer_hash(new_value.lastEntranceInEngineRoom, hash_map.Length);

            if(hash_map[hash].Count == 0)
            {
                hash_map[hash].Add(new_value);
            }
            else
            {
                int i;
                for (i = 0; i < hash_map[hash].Count; i++)
                {
                   hash_map[hash][i] = new_value;
                }
               
            }
       }

       public Student_c get(string new_value_search)
       {
            return hash_map[computer_hash(new_value_search, hash_map.Length)][0];
       }
   }
}
