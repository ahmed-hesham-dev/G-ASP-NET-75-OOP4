using Assignment3_OOP.classes;
using System;

namespace Assignment4_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions1
            // Q1 - Abstraction
            //
            // a) Abstraction is an OOP concept that hides unnecessary implementation
            // details and shows only the essential features of an object to the user.
            //
            // b) Abstraction is one of the four pillars of OOP because it reduces
            // complexity and allows the programmer to focus on what an object does
            // instead of how it works internally.
            #endregion

            #region Theoretical Questions2
            // Q2 - Abstract Classes vs. Interfaces
            //
            // a) An Abstract Class is a class that cannot be instantiated directly.
            // It can contain abstract methods, implemented methods, fields, properties,
            // and constructors.
            //
            // An Interface defines a contract that a class must follow. A class that
            // implements an interface must provide implementations for its required
            // members. Interfaces are mainly used to define common behavior between
            // different and unrelated classes.
            //
            // b) We choose an Interface when we want different classes to share the
            // same behavior or contract without requiring them to have a common base
            // class. It is also useful when a class needs to implement multiple
            // behaviors.
            //
            // c) A class cannot inherit from multiple abstract classes because C#
            // supports single class inheritance.
            //
            // However, a class can implement multiple interfaces because C# allows
            // multiple interface implementation.
            #endregion


            Console.WriteLine();
            Console.ReadKey();
        }
    }
}