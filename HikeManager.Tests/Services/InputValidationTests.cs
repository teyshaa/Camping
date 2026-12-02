using System;
using HikeManager.DataAccess;
using HikeManager.Models;
using HikeManager.Services;
using HikeManager.Tests.TestHelpers;
using Xunit;

namespace HikeManager.Tests.Services
{
    [Collection("DatabaseCollection")]
    public class InputValidationTests : IDisposable
    {
        private readonly SqliteTestDatabase _db;
        private readonly RouteService _routeService;
        private readonly HikeService _hikeService;
        private readonly ParticipantService _participantService;
        private readonly EquipmentService _equipmentService;
        private readonly ExpenseService _expenseService;
        private readonly int _hikeId;

        public InputValidationTests()
        {
            _db = new SqliteTestDatabase();
            _routeService = new RouteService(new RouteRepository());
            _hikeService = new HikeService(new HikeRepository(), _routeService);
            _participantService = new ParticipantService(new ParticipantRepository());
            _equipmentService = new EquipmentService(new EquipmentRepository());
            _expenseService = new ExpenseService(new ExpenseRepository());

            var route = TestDataFactory.CreateValidRoute();
            _routeService.Add(route);
            var hike = TestDataFactory.CreateValidHike(route.Id);
            _hikeService.Create(hike);
            _hikeId = hike.Id;
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        [Fact]
        public void RequireText_TrimsValue()
        {
            Assert.Equal("Говерла", InputValidator.RequireText("  Говерла  ", "Назва", 50));
        }

        [Fact]
        public void RequireText_ControlCharacters_Throws()
        {
            var ex = Assert.Throws<ValidationException>(() => InputValidator.RequireText("Назва\u0000", "Назва", 50));
            Assert.Contains("службові символи", ex.Message);
        }

        [Fact]
        public void OptionalText_EmptyValue_ReturnsNull()
        {
            Assert.Null(InputValidator.OptionalText("   ", "Опис", 50));
        }

        [Fact]
        public void OptionalText_TooLong_Throws()
        {
            Assert.Throws<ValidationException>(() => InputValidator.OptionalText(new string('a', 51), "Опис", 50));
        }

        [Fact]
        public void Hike_NameLongerThan100_Throws()
        {
            var hike = TestDataFactory.CreateValidHike(1, new string('П', 101));

            var ex = Assert.Throws<ValidationException>(() => _hikeService.Create(hike));
            Assert.Contains("100 символів", ex.Message);
        }

        [Theory]
        [InlineData(1999, 12, 31)]
        [InlineData(2100, 1, 1)]
        public void Hike_StartDateOutOfRange_Throws(int year, int month, int day)
        {
            var hike = TestDataFactory.CreateValidHike(1, "Похід", new DateTime(year, month, day));

            var ex = Assert.Throws<ValidationException>(() => _hikeService.Create(hike));
            Assert.Contains("Дата початку походу повинна бути в межах", ex.Message);
        }

        [Fact]
        public void Route_LengthAboveLimit_Throws()
        {
            var route = TestDataFactory.CreateValidRoute(lengthKm: RouteService.MaxLengthKm + 1);

            Assert.Throws<ValidationException>(() => _routeService.Add(route));
        }

        [Theory]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        public void Route_LengthNotFinite_Throws(double length)
        {
            var route = TestDataFactory.CreateValidRoute(lengthKm: length);

            Assert.Throws<ValidationException>(() => _routeService.Add(route));
        }

        [Fact]
        public void Route_LocationTooLong_Throws()
        {
            var route = TestDataFactory.CreateValidRoute(location: new string('М', 151));

            Assert.Throws<ValidationException>(() => _routeService.Add(route));
        }

        [Fact]
        public void Participant_NoteTooLong_Throws()
        {
            var participant = TestDataFactory.CreateValidParticipant(_hikeId, note: new string('N', 251));

            Assert.Throws<ValidationException>(() => _participantService.Add(participant));
        }

        [Fact]
        public void Participant_WithoutHike_Throws()
        {
            var participant = TestDataFactory.CreateValidParticipant(0);

            var ex = Assert.Throws<ValidationException>(() => _participantService.Add(participant));
            Assert.Contains("Не вибрано похід", ex.Message);
        }

        [Fact]
        public void Participant_DeleteWithInvalidId_Throws()
        {
            Assert.Throws<ValidationException>(() => _participantService.Delete(0));
        }

        [Fact]
        public void Equipment_DeleteWithInvalidId_Throws()
        {
            Assert.Throws<ValidationException>(() => _equipmentService.Delete(-1));
        }

        [Fact]
        public void Expense_AmountAboveLimit_Throws()
        {
            var expense = TestDataFactory.CreateValidExpense(_hikeId, amount: ExpenseService.MaxAmount + 1);

            var ex = Assert.Throws<ValidationException>(() => _expenseService.Add(expense));
            Assert.Contains("не може перевищувати", ex.Message);
        }

        [Fact]
        public void Expense_MoreThanTwoDecimals_Throws()
        {
            var expense = TestDataFactory.CreateValidExpense(_hikeId, amount: 10.555m);

            Assert.Throws<ValidationException>(() => _expenseService.Add(expense));
        }

        [Fact]
        public void Expense_DescriptionTooLong_Throws()
        {
            var expense = TestDataFactory.CreateValidExpense(_hikeId, description: new string('D', 251));

            Assert.Throws<ValidationException>(() => _expenseService.Add(expense));
        }

        [Fact]
        public void Expense_ValidData_IsSavedWithTrimmedDescription()
        {
            var expense = TestDataFactory.CreateValidExpense(_hikeId, description: "  Квитки  ");

            _expenseService.Add(expense);

            Assert.Equal("Квитки", expense.Description);
        }
    }
}
