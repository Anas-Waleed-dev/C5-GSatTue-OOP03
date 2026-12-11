namespace Assignment_OOP_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions
            #region Question 1
            /*Q1 Overloading, Overriding, and Binding
            a) What is the difference between Method Overloading and Method Overriding?
            b) What is the difference between Static Binding and Dynamic Binding?
             */
            //---------------Answer : a------------
            /*
             * Overloading : Allow a class to have amultiple methods have the same name but different number and type and order of parameters and accessmodifiers can be different.
             * 
             * OVerriding : can a derived class provides a new implementation of a method inherited from the base class
             * the method override in parent class must be declared a virtual and the derived class must be use the override.
             */

            //---------------Answer : b------------
            /*
             * static Binding: The method call is resolved at compile time based on the declared type and method signature.
             
               Dynamic Binding: The method implementation  at runtime based on theactual object type usually through virtual and override methods. 
             */

            #endregion
            #region Quection 2
            /*Q2 Sealed Classes and Methods
            a) What is the purpose of the sealed keyword when applied to a class?
            b) What is the difference between a sealed class and a sealed method?
            c) Can a sealed method be overridden? Why?

             */
            //--------Answer a---------------
            /*
             The sealed prevents other classes from inherite from the sealed class.
             */
            //--------Answer b---------------
            /*
             *  Sealed Class: Prevents other classes from inherite from it.
               Sealed Method: Prevents further override of an overridden method in derived classes.
             */
            //--------Answer c---------------
            /*
             *  sealed method cannot be overridden again because the sealed keyword prevents further override in derived classes.
             */

            #endregion

            #endregion
        }
    }
}
