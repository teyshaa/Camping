using System;
using System.Collections.Generic;
using HikeManager.Models;
using HikeManager.DataAccess;
using HikeManager.Infrastructure;

namespace HikeManager.Services
{
    public class EquipmentService : IEquipmentService
    {
        public const int MaxQuantity = 1000;
        private readonly EquipmentRepository _repository;

        public static readonly List<(string Name, int Quantity)> DefaultBasicKit = new()
        {
            ("Намет туристичний", 1),
            ("Спальний мішок", 1),
            ("Килимок туристичний (каремат)", 1),
            ("Аптечка групова", 1),
            ("Ліхтарик налобний", 1),
            ("Газовий пальник та казанок", 1),
            ("Дощовик / пончо", 1),
            ("Ніж складний туристичний", 1)
        };

        public EquipmentService(EquipmentRepository? repository = null)
        {
            _repository = repository ?? new EquipmentRepository();
        }

        public List<EquipmentItem> GetByHike(int hikeId)
        {
            return _repository.GetByHike(hikeId);
        }

        public void Add(EquipmentItem item)
        {
            Validate(item);

            var existingItems = _repository.GetByHike(item.HikeId);
            var duplicate = existingItems.Find(x => string.Equals(x.Name?.Trim(), item.Name, StringComparison.OrdinalIgnoreCase));

            if (duplicate != null)
            {
                if (duplicate.Quantity > MaxQuantity - item.Quantity)
                    throw new ValidationException($"Загальна кількість не може перевищувати {MaxQuantity}.");
                duplicate.Quantity += item.Quantity;
                _repository.Update(duplicate);
                item.Id = duplicate.Id;
                item.Quantity = duplicate.Quantity;
                AppLogger.Info($"Збільшено кількість спорядження Id={duplicate.Id} до {duplicate.Quantity}, HikeId={item.HikeId}");
            }
            else
            {
                _repository.Insert(item);
                AppLogger.Info($"Додано спорядження до походу HikeId={item.HikeId}");
            }
        }

        public void Update(EquipmentItem item)
        {
            InputValidator.RequirePositiveId(item.Id, "Некоректний ідентифікатор спорядження.");
            Validate(item);

            var existingItems = _repository.GetByHike(item.HikeId);
            var duplicate = existingItems.Find(x => x.Id != item.Id && string.Equals(x.Name?.Trim(), item.Name, StringComparison.OrdinalIgnoreCase));

            if (duplicate != null)
            {
                throw new ValidationException($"Спорядження з назвою «{item.Name}» уже існує у списку цього походу.");
            }

            _repository.Update(item);
            AppLogger.Info($"Оновлено спорядження Id={item.Id}, HikeId={item.HikeId}");
        }

        public void Save(EquipmentItem item)
        {
            if (item.Id == 0)
                Add(item);
            else
                Update(item);
        }

        public void Delete(int id)
        {
            InputValidator.RequirePositiveId(id, "Некоректний ідентифікатор спорядження.");
            _repository.Delete(id);
            AppLogger.Info($"Видалено спорядження Id={id}");
        }

        public int AddBasicKit(int hikeId)
        {
            InputValidator.RequirePositiveId(hikeId, "Не вибрано похід.");
            var existing = _repository.GetByHike(hikeId);
            var existingNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in existing)
            {
                if (!string.IsNullOrWhiteSpace(item.Name))
                {
                    existingNames.Add(item.Name.Trim());
                }
            }

            int addedCount = 0;
            foreach (var (name, qty) in DefaultBasicKit)
            {
                if (!existingNames.Contains(name))
                {
                    _repository.Insert(new EquipmentItem
                    {
                        HikeId = hikeId,
                        Name = name,
                        Quantity = qty
                    });
                    existingNames.Add(name);
                    addedCount++;
                }
            }

            AppLogger.Info($"Додано базовий набір спорядження: {addedCount} позицій, HikeId={hikeId}");
            return addedCount;
        }

        private void Validate(EquipmentItem item)
        {
            item.Name = item.Name?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(item.Name))
            {
                throw new ValidationException("Назва спорядження є обов'язковою.");
            }

            if (item.Name.Length > 100)
            {
                throw new ValidationException("Назва спорядження не може перевищувати 100 символів.");
            }

            if (item.Quantity < 1)
            {
                throw new ValidationException("Кількість повинна бути більшою або рівною 1.");
            }

            if (item.Quantity > MaxQuantity)
            {
                throw new ValidationException("Кількість не може перевищувати 1000.");
            }

            if (InputValidator.ContainsControlCharacters(item.Name))
            {
                throw new ValidationException("Назва спорядження містить недопустимі службові символи.");
            }

            InputValidator.RequirePositiveId(item.HikeId, "Не вибрано похід для спорядження.");
        }
    }
}