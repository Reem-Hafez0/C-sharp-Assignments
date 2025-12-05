using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_02
{
    internal class Point3D : ICloneable
    {
        #region q1
        public int X, Y, Z;

        public Point3D(): this(0, 0, 0) { }
        public Point3D(int x, int y): this(x, y, 0) { }
        public Point3D(int x, int y, int z)
        {
            X = x; 
            Y = y; 
            Z = z;
        }
        #endregion

        #region q2
        public override string ToString()
        {
            return $"Point Coordinates: ({X},{Y},{Z})";
        }
        #endregion

        #region q6
        public object Clone()
        {
            return new Point3D(this.X, this.Y, this.Z);
        }
        #endregion
    }
}
