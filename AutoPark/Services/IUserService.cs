using AutoPark.Models;

namespace AutoPark.Services
{
    public interface IUserService
    {
        User CreateUser(User user);
        User GetUser(int id);
        Car AddCar(int userId, Car car);
        List<Car> GetUserCars(int userId);
        bool DeleteCar(int carId);
        bool DeleteUser(int userId);
    }
}