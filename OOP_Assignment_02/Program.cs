using System.Threading.Channels;

namespace OOP_Assignment_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region First Project
            #region q3
            //Console.WriteLine("Enter Point1 (x,y,z)");
            //int x1 = int.Parse(Console.ReadLine());
            //int y1 = int.Parse(Console.ReadLine());
            //int z1 = int.Parse(Console.ReadLine());
            //Point3D p1 = new Point3D(x1, y1, z1);

            //Console.WriteLine("Enter Point2 (x,y,z)");
            //int x2 = int.Parse(Console.ReadLine());
            //int y2 = int.Parse(Console.ReadLine());
            //int z2 = int.Parse(Console.ReadLine());
            //Point3D p2 = new Point3D(x2, y2, z2);
            #endregion

            #region q4
            //if (p1 == p2)   // it doesnot work properly
            //    Console.WriteLine("equal");
            //else
            //    Console.WriteLine("not equal");
            #endregion

            #region q5
            //Point3D[] points =
            //{
            //    new Point3D(1, 2, 3),
            //    new Point3D(4, 5, 6),
            //    new Point3D(7, 8, 9),
            //    new Point3D(3, 1, 2),
            //    new Point3D(6, 4, 9)
            //};

            //var sorted = points.OrderBy(p => p.X).ThenBy(p => p.Y).ToList();

            //foreach (var p in sorted)
            //{
            //    Console.WriteLine(p);
            //}
            #endregion

            #region q6
            //Point3D p1 = new Point3D(10, 20, 30);
            //Point3D p2 = (Point3D)p1.Clone();
            //Console.WriteLine("Original: " + p1);
            //Console.WriteLine("Clone: " + p2);
            #endregion
            #endregion

            #region Second Project
            //Console.WriteLine("Add: " + Maths.sum(5, 3));
            //Console.WriteLine("Subtract: " + Maths.sub(5, 3));
            //Console.WriteLine("Multiply: " + Maths.multiply(5, 3));
            //Console.WriteLine("Divide: " + Maths.devision(10, 2));
            #endregion

            #region Third Project
            Duration D1 = new Duration(1, 10, 15);
            Duration D2 = new Duration(7800); 
            Duration D3;

            D3 = D1 + D2;
            Console.WriteLine("D1 + D2 = " + D3);

            D3 = D1 + 7800;
            Console.WriteLine("D1 + 7800 = " + D3);

            D3 = 666 + D3;
            Console.WriteLine("666 + D3 = " + D3);

            D3 = ++D1;
            Console.WriteLine("++D1 = " + D3);

            D3 = --D2;
            Console.WriteLine("--D2 = " + D3);

            D1 = D1 - D2;
            Console.WriteLine("D1 - D2 = " + D1);

            if (D1 > D2)
                Console.WriteLine("D1 is greater than D2");
            if (D1 <= D2)
                Console.WriteLine("D1 is less than or equal to D2");

            if (D1)
                Console.WriteLine("D1 is not zero");

            DateTime Obj = (DateTime)D1;
            Console.WriteLine("DateTime object from D1: " + Obj);
            #endregion
        }
    }
}
