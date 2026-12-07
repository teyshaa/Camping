using System;
using System.Collections.Generic;
using System.Linq;
using HikeManager.DataAccess;
using HikeManager.Infrastructure;
using HikeManager.Models;

namespace HikeManager.Services
{
    public class HikeService : IHikeService
    {
        public static readonly DateTime MinStartDate = new(2000, 1, 1);
        public const int MaxYearsAhead = 10;
        private readonly HikeRepository _hikeRepository;
        private readonly IRouteService  _routeService;

        public HikeService(HikeRepository? hikeRepository = null,
                           IRouteService?  routeService   = null)
        {
            _hikeRepository = hikeRepository ?? new HikeRepository();
            _routeService   = routeService   ?? new RouteService();
        }

        public List<Hike> GetActive()
        {
            return _hikeRepository
                .GetAll()
                .Where(h => !h.IsDeleted && h.EndDate.Date >= DateTime.Today)
                .OrderBy(h => h.StartDate)
                .ToList();
        }

        public List<Hike> GetHistory()
        {
            return _hikeRepository
                .GetAll()
                .Where(h => h.IsDeleted || h.EndDate.Date < DateTime.Today)
                .OrderByDescending(h => h.StartDate)
                .ToList();
        }

        public Hike? GetById(int id)
        {
            if (id <= 0) return null;
            return _hikeRepository.GetById(id);
        }

        public void Create(Hike hike)
        {
            Validate(hike);
            _hikeRepository.Insert(hike);
            AppLogger.Info($"Створено похід Id={hike.Id}, RouteId={hike.RouteId}");
        }

        public void Update(Hike hike)
        {
            if (hike.Id <= 0)
                throw new ValidationException("Некоректний ідентифікатор походу для оновлення.");

            var saved = _hikeRepository.GetById(hike.Id);
            if (saved == null)
                throw new ValidationException("Похід із вказаним ID не знайдено.");

            hike.IsDeleted = saved.IsDeleted;
            Validate(hike, saved.RouteId);
            _hikeRepository.Update(hike);
            AppLogger.Info($"Оновлено похід Id={hike.Id}");
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new ValidationException("Некоректний ідентифікатор походу.");

            if (_hikeRepository.GetById(id) == null)
                throw new ValidationException("Похід не знайдено.");

            _hikeRepository.SoftDelete(id);
            AppLogger.Info($"Похід Id={id} перенесено в історію");
        }

        public void RestoreHike(int id)
        {
            if (id <= 0)
                throw new ValidationException("Некоректний ідентифікатор походу.");

            if (_hikeRepository.GetById(id) == null)
                throw new ValidationException("Похід не знайдено.");

            _hikeRepository.Restore(id);
            AppLogger.Info($"Похід Id={id} відновлено з історії");
        }

        public void HardDelete(int id)
        {
            if (id <= 0)
                throw new ValidationException("Некоректний ідентифікатор походу.");

            if (_hikeRepository.GetById(id) == null)
                throw new ValidationException("Похід не знайдено.");

            _hikeRepository.Delete(id);
            AppLogger.Warning($"Похід Id={id} видалено остаточно разом з пов'язаними даними");
        }

        private void Validate(Hike hike, int? originalRouteId = null)
        {
            if (hike == null)
                throw new ValidationException("Дані походу не можуть бути порожніми.");

            if (string.IsNullOrWhiteSpace(hike.Name))
                throw new ValidationException("Назва походу є обов'язковою для заповнення.");

            if (hike.Name.Trim().Length > 100)
                throw new ValidationException("Назва походу не може перевищувати 100 символів.");

            if (InputValidator.ContainsControlCharacters(hike.Name))
                throw new ValidationException("Назва походу містить недопустимі службові символи.");

            hike.Name = hike.Name.Trim();

            if (hike.StartDate == default)
                throw new ValidationException("Дата початку походу є обов'язковою для заповнення.");

            if (hike.StartDate.Date < MinStartDate || hike.StartDate.Date > DateTime.Today.AddYears(MaxYearsAhead))
                throw new ValidationException(
                    $"Дата початку походу повинна бути в межах від {MinStartDate:dd.MM.yyyy} до {DateTime.Today.AddYears(MaxYearsAhead):dd.MM.yyyy}.");

            if (hike.RouteId <= 0)
                throw new ValidationException("Необхідно обрати маршрут для походу.");

            var route = _routeService.GetById(hike.RouteId);
            if (route != null && route.IsDeleted && originalRouteId != hike.RouteId)
                throw new ValidationException("Оберіть маршрут з активного каталогу.");
            if (route == null)
                throw new ValidationException(
                    $"Маршрут з ID {hike.RouteId} не знайдено. Оберіть коректний маршрут.");
        }
    }
}
