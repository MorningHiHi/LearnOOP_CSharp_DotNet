using System;
namespace OOP_withDotnet
{
    internal class Car
    {
        private String model;
        private String branch;
        public Car(String model,String branch)
        {
            this.model = model;
            this.branch = branch;

            Console.WriteLine("A Car of the model  " + model + " has been created ! ");
        }
    }
}