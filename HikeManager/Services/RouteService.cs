using System;
using System.Collections.Generic;
using HikeManager.DataAccess;
using HikeManager.Infrastructure;
using HikeManager.Models;

namespace HikeManager.Services
{
    public class RouteService : IRouteService
    {
        private readonly RouteRepository _repository;
        public const int MaxDurationDays = 365;
        public const double MaxLengthKm = 10000;
        public static readonly HashSet<string> AllowedDifficulties = new(StringComparer.OrdinalIgnoreCase)
        {
            "Легкий",
            "Середній",
            "Складний"
        };

        public RouteService(RouteRepository? repository = null)
        {
            _repository = repository ?? new RouteRepository();
        }

        public List<Route> GetAll()
        {
            return _repository.GetAll().FindAll(r => !r.IsDeleted);
        }

        public List<Route> GetHistory()
        {
            return _repository.GetAll().FindAll(r => r.IsDeleted);
        }

        public Route? GetById(int id)
        {
            if (id <= 0) return null;
            return _repository.GetById(id);
        }

        public void Add(Route route)
        {
            Validate(route);
            _repository.Insert(route);
            AppLogger.Info($"Додано маршрут Id={route.Id}");
        }

        public void Update(Route route)
        {
            if (route.Id <= 0)
            {
                throw new ValidationException("Некоректний ідентифікатор маршруту для оновлення.");
            }

            Validate(route);

            var existing = _repository.GetById(route.Id);
            if (existing == null)
            {
                throw new ValidationException("Маршрут із вказаним ID не знайдено.");
            }

            _repository.Update(route);
            AppLogger.Info($"Оновлено маршрут Id={route.Id}");
        }

        public void Delete(int id)
        {
            if (id <= 0)
            {
                throw new ValidationException("Некоректний ідентифікатор маршруту.");
            }

            var existing = _repository.GetById(id);
            if (existing == null)
            {
                throw new ValidationException("Маршрут не знайдено.");
            }

            _repository.SoftDelete(id);
            AppLogger.Info($"Маршрут Id={id} перенесено в архів");
        }

        public void Restore(int id)
        {
            if (id <= 0)
            {
                throw new ValidationException("Некоректний ідентифікатор маршруту.");
            }

            var existing = _repository.GetById(id);
            if (existing == null)
            {
                throw new ValidationException("Маршрут не знайдено.");
            }

            _repository.Restore(id);
            AppLogger.Info($"Маршрут Id={id} відновлено з архіву");
        }

        public void HardDelete(int id)
        {
            if (id <= 0)
            {
                throw new ValidationException("Некоректний ідентифікатор маршруту.");
            }

            var existing = _repository.GetById(id);
            if (existing == null)
            {
                throw new ValidationException("Маршрут не знайдено.");
            }

            int countHikes = _repository.CountHikesUsingRoute(id);
            if (countHikes > 0)
            {
                throw new ValidationException($"Неможливо остаточно видалити маршрут «{existing.Name}», оскільки він використовується у {countHikes} поході(ах).");
            }

            _repository.Delete(id);
            AppLogger.Warning($"Маршрут Id={id} видалено остаточно");
        }

        private static void Validate(Route route)
        {
            if (route == null)
            {
                throw new ValidationException("Дані маршруту не можуть бути порожніми.");
            }

            if (string.IsNullOrWhiteSpace(route.Name))
            {
                throw new ValidationException("Назва маршруту є обов'язковою для заповнення.");
            }

            if (string.IsNullOrWhiteSpace(route.Difficulty) || !AllowedDifficulties.Contains(route.Difficulty.Trim()))
            {
                throw new ValidationException("Складність повинна бути однією з наступних: «Легкий», «Середній», «Складний».");
            }

            if (route.DurationDays < 1)
            {
                throw new ValidationException("Тривалість маршруту повинна бути не менше 1 дня.");
            }

            if (route.LengthKm.HasValue && route.LengthKm.Value < 0)
            {
                throw new ValidationException("Довжина маршруту не може бути від'ємною.");
            }

            if (route.DurationDays > MaxDurationDays)
            {
                throw new ValidationException($"Тривалість маршруту не може перевищувати {MaxDurationDays} днів.");
            }

            if (route.LengthKm.HasValue)
            {
                InputValidator.RequireFinite(route.LengthKm.Value, "Довжина, км");

                if (route.LengthKm.Value > MaxLengthKm)
                {
                    throw new ValidationException($"Довжина маршруту не може перевищувати {MaxLengthKm:N0} км.");
                }
            }

            route.Name = InputValidator.RequireText(route.Name, "Назва маршруту", 100);
            route.Location = InputValidator.OptionalText(route.Location, "Місцевість", 150);
            route.Difficulty = route.Difficulty.Trim();
        }
    }
}
