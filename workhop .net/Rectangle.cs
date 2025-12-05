namespace workhop_.net
{
    public class Rectangle
    {
        public double Length { get; set; }
        public double Breadth { get; set; }

        public Rectangle(double length, double breadth) =>
            (Length, Breadth) = (length, breadth);

        public double Area() => Length * Breadth;

        public double Perimeter() => 2 * (Length + Breadth);
    }
}
