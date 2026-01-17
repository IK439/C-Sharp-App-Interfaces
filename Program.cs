using System;

namespace SavingInterface
{
    class Program
    {
        static void Main(string[] args)
        {
            // ===== TodoList Test =====
            TodoList tdl = new TodoList();
            tdl.Add("Code");
            tdl.Add("Eat");
            tdl.Add("Sleep");
            tdl.Display(); // displays todos

            tdl.Reset(); // clear todos
            tdl.Display(); // show empty list

            tdl.Add("Read a book");
            tdl.Add("Play a game");
            tdl.Add("Eat");
            tdl.Add("Wash dishes");
            tdl.Add("Go grocery shopping");
            tdl.Display(); // displays todos

            // ===== PasswordManager Test =====
            PasswordManager pm = new PasswordManager("ILoveCoding123", true);
            pm.Display();

            pm.Reset(); // reset password
            tdl.Display(); // verify TodoList unaffected

            pm = new PasswordManager("ILoveCoding123", true);

            // ===== Change Password Test =====
            bool changed = pm.ChangePassword("ILoveCoding123", "newpassword123");
            Console.WriteLine("\nPassword changed: " + changed);
        }
    }
}