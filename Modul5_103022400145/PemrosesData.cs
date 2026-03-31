using System;

namespace Modul5_103022400145_
{
    public class PemrosesData
    {
        public T getmaxnilai<T>(T n1, T n2, T n3)
        {

            dynamic nilai1 = (dynamic)n1;
            dynamic nilai2 = (dynamic)n2;
            dynamic nilai3 = (dynamic)n3;
            dynamic largest = (dynamic)n1;
            if (n2 > largest)
            {
                largest = n2;
            }
            if (n3 > largest)
            {
                largest = n3;
            }
            return largest;

        }
    }
}
