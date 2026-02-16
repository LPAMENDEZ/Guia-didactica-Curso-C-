namespace retoOperadores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int width, height, area, perimeter;

            width = 7;
            height = 5;
            area = width * height;
            perimeter = (2 * width + 2 * height);

            width += 3;
            height -= 2;

            area = width * height;
            perimeter = 2 * width + 2 * height;

            Console.WriteLine($"Width final: {width}");
            Console.WriteLine($"Height final: {height}");
            Console.WriteLine($"Area final: {area}");
            Console.WriteLine($"Perimeter final: {perimeter}");



        }
    }
}
