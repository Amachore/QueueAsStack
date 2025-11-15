using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueueUsingTwo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> numbers = new Stack<int>();
            numbers.Push(20);
            numbers.Push(30);
            numbers.Push(40);
            numbers.Pop();
            numbers.Pop();
            
        }
    }
}

/*Write a C# class that behaves like a queue (FIFO: first in, first out), but internally it only uses two stacks
 * - Input: The program accepts queue operations like Enqueue(x), Dequeue(), and optionally Peek().
- Constraints: You must implement the queue using only two stacks, with efficient amortized operations.
- Edge Case 1: Dequeuing from an empty queue should be handled gracefully (error or default).
- Edge Case 2: Peeking into an empty queue should also be handled safely.
- Edge Case 3: A single element enqueued and dequeued should behave correctly.
- Edge Case 4: Alternating enqueue and dequeue operations must preserve FIFO order.
- Edge Case 5: Large numbers of operations should still run efficiently.
- Edge Case 6: If generic, the queue should work with different data types.
- Output: Each Dequeue() returns the front element, Peek() shows it, and invalid operations give an error or default.
*/