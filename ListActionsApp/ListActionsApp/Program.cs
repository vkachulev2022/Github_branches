
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
       
        List<int> myList = new List<int> { 1, 2, 3, 4, 5 };

      
        myList = ListOperations.InsertElement(myList, 2, 10);
        ListOperations.PrintList(myList);

    
        myList = ListOperations.DeleteElement(myList, 3);
        ListOperations.PrintList(myList);
    }
}
