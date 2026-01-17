using System;

namespace SavingInterface
{
    class TodoList : IDisplayable, IResetable
    {
        // Symbol for header line
        public string HeaderSymbol { get; } = "-";

        public string[] Todos { get; private set; }

        private int nextOpenIndex;

        public TodoList()
        {
            Todos = new string[5]; // fixed size array
            nextOpenIndex = 0;
        }

        // Add a new todo to the list
        public void Add(string todo)
        {
            if (nextOpenIndex < Todos.Length)
            {
                Todos[nextOpenIndex] = todo;
                nextOpenIndex++;
            }
            else
            {
                Console.WriteLine("\nTodos limit reached!");
            }
        }

        // Display the current todo list with a header
        public void Display()
        {
            Console.WriteLine("\nTodos");
            Console.WriteLine(new string(HeaderSymbol[0], 8)); // header line
            foreach (string todo in Todos)
            {
                if (string.IsNullOrEmpty(todo))
                    Console.WriteLine("[]"); // empty slot
                else
                    Console.WriteLine(todo);
            }
        }

        // Reset the todo list
        public void Reset()
        {
            Todos = new string[5];
            nextOpenIndex = 0;
        }
    }
}