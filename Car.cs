using System;
namespace OOP_withDotnet
{
    internal class Car
    {
        private String _model;
        private String _branch;
        private bool _isLuxury;

        
        public Car(String model, String branch)
        {
            this._model = model;
            this._branch = branch;

            Console.WriteLine("A Car of the model  " + model + " has been created ! ");
        }
        public bool IsLuxury
        {
            get => _isLuxury;
            set
            {
                _isLuxury = value;
            }
        }
        public String Model
        {
            get;
            set;
        }
        public String Branch
        {
            get
            {
                if (_isLuxury)
                    return $"{_branch} - luxury edition";
                else
                    return _branch;
            }
            set
            {
                if (String.IsNullOrEmpty(value))
                {
                    Console.WriteLine("you ENTER NOTHING");
                    _branch = "default value";
                }
                    
                else _branch = value;
            }
        }
    }
}