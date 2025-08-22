using System;

namespace GeometryAnimalProject
{
    // ================== BÀI 1: GEOMETRY (CYLINDER) ==================
    class Cylinder
    {
        public double Radius { get; set; }
        public double Height { get; set; }

        private double BaseArea, LateralArea, TotalArea, Volume;

        public Cylinder(double radius, double height)
        {
            Radius = radius;
            Height = height;
        }

        // Tính toán các giá trị
        public void Process()
        {
            BaseArea = Math.PI * Radius * Radius;
            LateralArea = 2 * Math.PI * Radius * Height;
            TotalArea = 2 * Math.PI * Radius * (Height + Radius);
            Volume = Math.PI * Radius * Radius * Height;
        }

        // Xuất kết quả
        public void Result()
        {
            Console.WriteLine("\nCylinder Characteristics");
            Console.WriteLine($"Radius: {Radius:0.00}, Height: {Height:0.00}");
            Console.WriteLine($"Base: {BaseArea:0.00}; Lateral: {LateralArea:0.00}; " +
                              $"Total: {TotalArea:0.00}; Volume: {Volume:0.00}");
        }
    }

    // ================== BÀI 2: ANIMAL ==================
    class Animal
    {
        protected int Weight;
        protected string Name;

        public void SetMe(int weight, string name)
        {
            Weight = weight;
            Name = name;
        }

        public virtual void Show()
        {
            Console.WriteLine($"Name: {Name}, Weight: {Weight}");
        }
    }

    class Lion : Animal
    {
        public Lion(int weight, string name)
        {
            SetMe(weight, name);
        }

        public override void Show()
        {
            Console.WriteLine($"[Lion] Name: {Name}, Weight: {Weight}");
        }
    }

    class Tiger : Animal
    {
        public Tiger(int weight, string name)
        {
            SetMe(weight, name);
        }

        public override void Show()
        {
            Console.WriteLine($"[Tiger] Name: {Name}, Weight: {Weight}");
        }
    }

    // ================== MAIN ==================
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // ==== BÀI 1: Cylinder ====
            Console.WriteLine("Enter the dimensions of the cylinder");
            Console.Write("Radius: ");
            double radius = Convert.ToDouble(Console.ReadLine());
            Console.Write("Height: ");
            double height = Convert.ToDouble(Console.ReadLine());

            Cylinder c = new Cylinder(radius, height);
            c.Process();
            c.Result();

            // ==== BÀI 2: Animal ====
            Console.WriteLine("\n--- Animal Test ---");
            Animal tiger = new Tiger(100, "tiger");
            Animal lion = new Lion(200, "lion");

            tiger.Show();
            lion.Show();
        }
    }
}