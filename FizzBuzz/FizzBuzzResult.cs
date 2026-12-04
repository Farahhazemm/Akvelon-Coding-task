using System;
using System.Collections.Generic;
using System.Text;

namespace FizzBuzz
{
    public class FizzBuzzResult
    {
        public string _Result { get; set; } = "";

        public int _Count { get; set; }

        public FizzBuzzResult(string Result, int Count)
        {
            _Result = Result;
            _Count = Count;
        }
    }
}
