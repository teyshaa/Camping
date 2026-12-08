using System;
using System.Collections.Generic;
using System.Globalization;
using HikeManager.DataAccess;
using HikeManager.Infrastructure;
using HikeManager.Models;

namespace HikeManager.Services
{
    public class ExpenseService : IExpenseService
    {
        public const decimal MaxAmount = 1_000_000m;
        private readonly ExpenseRepository _repository;

        public static readonly string[] Categories =
        {
            "Проїзд",
            "Харчування",
            "Спорядження",
            "Страхування",
            "Інше"
        };

        public ExpenseService(ExpenseRepository? repository = null)
        {
            _repository = repository ?? new ExpenseRepository();
        }

        public List<Expense> GetByHike(int hikeId)
        {
            return _repository.GetByHike(hikeId);
        }

        public void Add(Expense expense)
        {
            Insert(expense);
        }

        public void Insert(Expense expense)
        {
            Validate(expense);
            _repository.Insert(expense);
            AppLogger.Info($"Додано витрату категорії «{expense.Category}» до походу HikeId={expense.HikeId}");
        }

        public void Update(Expense expense)
        {
            if (expense.Id <= 0)
                throw new ValidationException("Некоректний ID витрати.");

            Validate(expense);
            _repository.Update(expense);
            AppLogger.Info($"Оновлено витрату Id={expense.Id}, HikeId={expense.HikeId}");
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new ValidationException("Некоректний ID витрати.");

            _repository.Delete(id);
            AppLogger.Info($"Видалено витрату Id={id}");
        }

        public static decimal ParseAmount(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ValidationException("Введіть суму витрати.");

            string normalized = text.Trim()
                .Replace(" ", "")
                .Replace(',', '.');

            if (!decimal.TryParse(
                normalized,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal amount))
            {
                throw new ValidationException(
                    "Некоректна сума. Введіть число, наприклад 150,50.");
            }

            return amount;
        }

        private static void Validate(Expense expense)
        {
            if (expense.HikeId <= 0)
                throw new ValidationException("Не вибрано похід.");

            if (Array.IndexOf(Categories, expense.Category) < 0)
                throw new ValidationException(
                    "Виберіть категорію зі списку.");

            if (expense.Amount <= 0)
                throw new ValidationException(
                    "Сума витрати повинна бути більшою за нуль.");

            if (expense.Amount > MaxAmount)
                throw new ValidationException(
                    $"Сума витрати не може перевищувати {MaxAmount:N0} грн.");

            if (decimal.Round(expense.Amount, 2) != expense.Amount)
                throw new ValidationException(
                    "Сума витрати може містити не більше двох знаків після коми.");

            expense.Description = InputValidator.OptionalText(expense.Description, "Опис", 250);
        }
    }
}
