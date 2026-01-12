using System;
using System.Collections.Generic;

public class Kata
{
  public static int DuplicateCount(string str){
    
    var dict = new Dictionary<char, int>();
    int finalCount = 0;
    
    if (str.Length == 0){
      Console.WriteLine("The string is empty");
    } else {
      Console.WriteLine("The string is not empty: " + str);
    }
    
    
    for (char c = 'a'; c <= 'z'; c++)
      {
        dict[c] = 0;
      }

      for (char c = '0'; c <= '9'; c++)
        {
          dict[c] = 0;
        }

    
    for (var i = 0; i < str.Length; i++){
      
      char lowerCaseChar = char.ToLower(str[i]);
      dict[lowerCaseChar]++;
      
    }
    
    foreach (var inc in dict)
      {
          if (inc.Value > 1){
            finalCount++;
          }
      }
    
    return finalCount;
  }
}