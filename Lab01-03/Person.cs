using System;
using System.Collections.Generic;
using System.Text;

namespace Lab01_03
{
    public class Person
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }

        public Person(string maSo, string hoTen, string khoa)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
        }

        public override string ToString()
        {
            return $"MaSo: {MaSo} | HoTen: {HoTen} | Khoa: {Khoa}";
        }
    }
}