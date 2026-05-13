using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Лаб1.models;

namespace Лаб1.Tests
{
    [TestClass]
    public class EmployeeTests
    {
        // Проверяет, что конструктор правильно инициализирует все поля
        [TestMethod]
        public void Constructor_InitializesPropertiesCorrectly()
        {
            DateTime hireDate = new DateTime(2026, 1, 15);
            var employee = new Employee("Петр", "Автомеханик", hireDate);

            Assert.AreEqual("Петр", employee.Name);
            Assert.AreEqual("Автомеханик", employee.Position);
            Assert.AreEqual(hireDate, employee.HireDate);
        }

        // Пограничное значение
        // Проверяет, что можно создать сотрудника с пустым именем
        [TestMethod]
        public void Constructor_EmptyName_Allowed()
        {
            var employee = new Employee("", "Автомеханик", DateTime.Now);
            Assert.AreEqual("", employee.Name);
        }


        // Пограничное значение
        // Проверяет, что можно создать сотрудника с именем = null
        [TestMethod]
        public void Constructor_NullName_Allowed()
        {
            var employee = new Employee(null, "Автомеханик", DateTime.Now);
            Assert.IsNull(employee.Name);
        }

        // Пограничное значение
        // Проверяет, что можно создать сотрудника с пустой должностью
        [TestMethod]
        public void Constructor_EmptyPosition_Allowed()
        {
            var employee = new Employee("Петр", "", DateTime.Now);
            Assert.AreEqual("", employee.Position);
        }

        // Проверяет изменение имени сотрудника
        [TestMethod]
        public void Name_CanBeChanged()
        {
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            employee.Name = "Саша";
            Assert.AreEqual("Саша", employee.Name);
        }

        // Проверяет изменение должности сотрудника
        [TestMethod]
        public void Position_CanBeChanged()
        {
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            employee.Position = "Менеджер";
            Assert.AreEqual("Менеджер", employee.Position);
        }

        // Проверяет изменение даты приёма
        [TestMethod]
        public void HireDate_CanBeChanged()
        {
            DateTime hireDate1 = new DateTime(2026, 1, 15);
            var employee = new Employee("Петр", "Автомеханик", hireDate1);
            DateTime hireDate2 = new DateTime(2025, 6, 15);
            employee.HireDate = hireDate2;
            Assert.AreEqual(hireDate2, employee.HireDate);
        }

        // Проверяет установку даты начала отпуска
        [TestMethod]
        public void VacationStart_CanBeSet()
        {
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            DateTime startDate = new DateTime(2025, 6, 15);
            employee.VacationStart = startDate;
            Assert.AreEqual(startDate, employee.VacationStart);
        }

        // Проверяет установку даты окончания отпуска
        [TestMethod]
        public void VacationEnd_CanBeSet()
        {
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            DateTime endDate = new DateTime(2025, 7, 15);
            employee.VacationEnd = endDate;
            Assert.AreEqual(endDate, employee.VacationEnd);
        }

        // Проверяет, что без отпуска статус "На работе" (false)
        [TestMethod]
        public void IsOnVacation_NoVacation_ReturnsFalse()
        {
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            Assert.IsFalse(employee.IsOnVacation);
        }

        // Проверяет, что в середине отпуска статус "В отпуске" (true)
        [TestMethod]
        public void IsOnVacation_MiddleOfVacation_ReturnsTrue()
        {
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            var today = DateTime.Now.Date;
            employee.VacationStart = today.AddDays(-10);
            employee.VacationEnd = today.AddDays(10);
            Assert.IsTrue(employee.IsOnVacation);
        }

        // Пограничное значение
        // Проверяет, что если дата начала > даты окончания, то статус "На работе" 
        [TestMethod]
        public void IsOnVacation_StartAfterEnd_ReturnsFalse()
        {
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            employee.VacationStart = new DateTime(2025, 12, 20);
            employee.VacationEnd = new DateTime(2025, 12, 10);
            Assert.IsFalse(employee.IsOnVacation);
        }

        // Пограничное значение
        // Проверяет однодневный отпуск 
        [TestMethod]
        public void IsOnVacation_SingleDayVacation_ReturnsTrue()
        {
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            var today = DateTime.Now.Date;
            employee.VacationStart = today;
            employee.VacationEnd = today;
            Assert.IsTrue(employee.IsOnVacation);
        }

        // Пограничное значение
        // Проверяет, что до начала отпуска статус "На работе" 
        [TestMethod]
        public void IsOnVacation_BeforeVacation_ReturnsFalse()
        {
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            employee.VacationStart = DateTime.Now.AddDays(10);
            employee.VacationEnd = DateTime.Now.AddDays(20);
            Assert.IsFalse(employee.IsOnVacation);
        }

        // Пограничное значение
        // Проверяет, что после окончания отпуска статус "На работе" 
        [TestMethod]
        public void IsOnVacation_AfterVacation_ReturnsFalse()
        {
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            employee.VacationStart = DateTime.Now.AddDays(-20);
            employee.VacationEnd = DateTime.Now.AddDays(-10);
            Assert.IsFalse(employee.IsOnVacation);
        }

        // Проверяет, что в первый день отпуска статус "В отпуске"
        [TestMethod]
        public void IsOnVacation_FirstDayOfVacation_ReturnsTrue()
        {
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            var today = DateTime.Now.Date;
            employee.VacationStart = today;
            employee.VacationEnd = today.AddDays(10);
            Assert.IsTrue(employee.IsOnVacation);
        }

        // Проверяет, что в последний день отпуска статус "В отпуске"
        [TestMethod]
        public void IsOnVacation_LastDayOfVacation_ReturnsTrue()
        {
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            var today = DateTime.Now.Date;
            employee.VacationStart = today.AddDays(-10);
            employee.VacationEnd = today;
            Assert.IsTrue(employee.IsOnVacation);
        }
    }
}