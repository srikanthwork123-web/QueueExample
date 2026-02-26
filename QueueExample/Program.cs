using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueueExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             3) Queue:-
            ================
Queue will arrange the data in FIFO (first in first out)
It has two methods
1. Enqueue:-it is used to add items to the queue
2. Dequeue: - it is used to remove items from the queue
            */
            //For collections classes like(Arraylist,stack,Queue.....it contains count property.it will count the data in class object)
            Queue q = new Queue();
            q.Enqueue(12);//Enqueue:-it is used to add items to the queue
            q.Enqueue(15);
            q.Enqueue(14);
            q.Enqueue(13);
            
            q.Dequeue();//Dequeue: - it is used to remove items from the queue(Always removed First item in the Queue)
            foreach (object o in q)
            {
                Console.WriteLine(o);
            }
            Console.ReadLine();
        }
    }
}

