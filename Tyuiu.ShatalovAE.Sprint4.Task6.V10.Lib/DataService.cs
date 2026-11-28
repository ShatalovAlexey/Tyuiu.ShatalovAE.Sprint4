using System;
using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.ShatalovAE.Sprint4.Task6.V10.Lib
{
    public class DataService : ISprint4Task6V10
    {
        public string[] Calculate(string[] array)
        {
            return Array.FindAll(array, x => x.Length < 7);
        }
    }
}
