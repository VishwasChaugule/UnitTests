using System;
using System.Numerics;

namespace UnitTestApp
{
	public class ArithmeticOperation
	{
		public ArithmeticOperation()
		{
		}

        public T Add<T>(T number1, T number2)
            where T : INumber<T>
        {
            return number1 + number2;
        }

    }
}

