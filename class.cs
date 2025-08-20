using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Net;

namespace ConsoleApp9
{

    internal class Program
    {

        static void Main(string[] args)
        {
            //  int x = int.Parse(Console.ReadLine());  make exception
            // int y = int.Parse(Console.ReadLine());
            //   int z = int.Parse(Console.ReadLine());
            //int x = Convert.ToInt32(Console.ReadLine()); //make exception too
            //int y = Convert.ToInt32(Console.ReadLine());
            //int z = Convert.ToInt32(Console.ReadLine());
            int x, y, z;
            while (!int.TryParse(Console.ReadLine(), out  x))
            {
                Console.WriteLine("not valid");
            }
            ;
            while (!int.TryParse(Console.ReadLine(), out  y))
            {
                Console.WriteLine("not valid");
            }
            while (!int.TryParse(Console.ReadLine(), out  z))
            {
                Console.WriteLine("not valid");
            }
            Point3D point = new Point3D(x, y, z);
            Console.WriteLine(point.ToString());


            Point3D point1=new Point3D(1, 2, 3);
            Point3D point2 = new Point3D(1, 2, 3);
            Point3D point3 = new Point3D(2, 2, 2);
            if(point1==point2) Console.WriteLine("equal");
            else Console.WriteLine("not equal");
            if (point1 == point3) Console.WriteLine("equal");
            else Console.WriteLine("not equal");

            point2.x = 3; point2.y = 3;
            Point3D[] points = { point1, point2, point3 };
            Array.Sort(points);
            foreach(Point3D i in points)
            {
                Console.WriteLine(i);
            }

            Point3D point4 = new Point3D(1, 2, 3);
              point4=  (Point3D)point3.Clone();
            Console.WriteLine(point4.GetHashCode());
                Console.WriteLine(point3.GetHashCode());
            

        }
    }
}