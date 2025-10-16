using LSPISP;

namespace LPSISP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Car car = new Car();
            car.Drive();
            AirPlane airplane = new AirPlane();
            airplane.Fly();
            airplane.Drive();

        }
    }
}