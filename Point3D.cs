using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    internal class Point3D : IComparable,ICloneable
    {
        public int x;
        public int y;
        public int z;

        public Point3D() : this(0) { }
        public Point3D(int dim) : this(dim, dim, dim) { }
        public Point3D(int _x, int _y, int _z)
        {
            x = _x;
            y = _y;
            z = _z;
        }
        public override string ToString()
        {
            return $"Point Coordinates: ({x}, {y}, {z})";
        }
        public static bool operator == (Point3D left, Point3D right)
        {
            return left.x==right.x&&left.y==right.y&&left.z==right.z;
        }
        public static bool operator != (Point3D left, Point3D right)
        {
            return left.x != right.x || left.y != right.y || left.z != right.z;
        }
        public override bool Equals(object? obj)
        {

            if (obj is Point3D r)
                return this.x == r.x && this.y == r.y && this.z == r.z;
            return false;
        }

      public  int CompareTo(object? obj)
        {
            Point3D other = obj as Point3D;
            if (x == other.x) return y.CompareTo(other.y);
            return x.CompareTo(other.x);
        }

        public object  Clone()
        {
        
            return new Point3D() { x = x,y = y,z=z };
            
        }
    }
}