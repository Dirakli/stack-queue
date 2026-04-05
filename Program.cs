using System.Collections;

namespace ConsoleApp218
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Stack: ");
            Console.WriteLine();
            MyStack stack = new MyStack();
            stack.Push("Paladin");
            //stack.Push("Human");
            //stack.Push("Hunter");
            Console.WriteLine(stack.Peek());

            //while (stack.Count > 0)
            //{
            //    Console.ForegroundColor = ConsoleColor.DarkRed;
            //    Console.WriteLine(stack.Peek());
            //    stack.Pop();
            //    Console.ResetColor();
            //}

            //Console.WriteLine();
            //Console.WriteLine("Queue: ");
            //Console.WriteLine();

            //MyQueue queue = new MyQueue();
            //queue.Enqueue("Mercedes Benz");
            //queue.Enqueue("Tesla");
            //queue.Enqueue("Suzuki");

            //while (queue.Count > 0)
            //{
            //    Console.ForegroundColor = ConsoleColor.DarkCyan;
            //    Console.WriteLine(queue.Peek());
            //    queue.Dequeue();
            //    Console.ResetColor();
            //}
        }
    }
}