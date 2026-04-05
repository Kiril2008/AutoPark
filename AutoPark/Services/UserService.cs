using AutoPark.Models;

namespace AutoPark.Services
{
    public class UserService : IUserService
    {
        private List<User> users = new List<User>();
        private int userIdCounter = 1;
        private int carIdCounter = 1;

        public User CreateUser(User user)
        {
            user.Id = userIdCounter++;
            users.Add(user);
            return user;
        }

        public User GetUser(int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }

        public Car AddCar(int userId, Car car)
        {
            var user = GetUser(userId);
            if (user == null) return null;

            car.Id = carIdCounter++;
            car.UserId = userId;

            user.Cars.Add(car);
            return car;
        }

        public List<Car> GetUserCars(int userId)
        {
            var user = GetUser(userId);
            return user?.Cars;
        }

        public bool DeleteCar(int carId)
        {
            foreach (var user in users)
            {
                var car = user.Cars.FirstOrDefault(c => c.Id == carId);
                if (car != null)
                {
                    user.Cars.Remove(car);
                    return true;
                }
            }
            return false;
        }

        public bool DeleteUser(int userId)
        {
            var user = GetUser(userId);
            if (user == null) return false;

            users.Remove(user); // каскадное удаление (машины внутри)
            return true;
        }
    }
}