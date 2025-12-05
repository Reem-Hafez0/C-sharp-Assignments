using System;
using System.Collections.Generic;

namespace Advanced_Assignment_03
{
    class Program
    {
        public static void ReverseQueue<T>(Queue<T> q)
        {
            Stack<T> stack = new Stack<T>();
            while (q.Count > 0)
            {
                stack.Push(q.Dequeue());
            }
            while (stack.Count > 0)
            {
                q.Enqueue(stack.Pop());
            }
        }
        public static bool IsBalanced(string s)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in s)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == '}' || c == ']')
                {
                    if (stack.Count == 0)
                        return false;

                    char top = stack.Pop();

                    if ((c == ')' && top != '(') ||
                        (c == '}' && top != '{') ||
                        (c == ']' && top != '['))
                        return false;
                }
            }

            return stack.Count == 0;
        }
        static void Main(string[] args)
        {
            //Queue<int> q = new Queue<int>();
            //q.Enqueue(1);
            //q.Enqueue(2);
            //q.Enqueue(3);
            //q.Enqueue(4);
            //q.Enqueue(5);
            //ReverseQueue(q);
            //foreach (var x in q)
            //    Console.WriteLine(x);

            string input = "[()]{}";

            if (IsBalanced(input))
                Console.WriteLine("Balanced");
            else
                Console.WriteLine("Not Balanced");

           

        }
    }
}
