using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Лаб1.models;

namespace Лаб1.Tests
{
    [TestClass]
    public class EmployeeManagerTests
    {

        // Проверяет добавление одного сотрудника
        [TestMethod]
        public void AddEmployee_SingleEmployee_AddsSuccessfully()
        {
            if (File.Exists("employees.txt")) File.Delete("employees.txt");

            var manager = new EmployeeManager();
            var employee = new Employee("Петр", "Автомеханик", new DateTime(2020, 1, 1));
            manager.AddEmployee(employee);

            Assert.AreEqual(1, manager.Employees.Count);
            Assert.AreEqual("Петр", manager.Employees[0].Name);
        }

        // Проверяет, что при добавлении null сотрудника выбрасывается исключение
        [TestMethod]
        public void AddEmployee_NullEmployee_ThrowsException()
        {
            var manager = new EmployeeManager();
            Assert.ThrowsException<ArgumentNullException>(() => manager.AddEmployee(null));
        }

        // Пограничное значение
        // Проверяет добавление сотрудника с пустым именем 
        [TestMethod]
        public void AddEmployee_EmptyName_Allowed()
        {
            if (File.Exists("employees.txt")) File.Delete("employees.txt");

            var manager = new EmployeeManager();
            var employee = new Employee("", "Автомеханик", DateTime.Now);
            manager.AddEmployee(employee);

            Assert.AreEqual(1, manager.Employees.Count);
            Assert.AreEqual("", manager.Employees[0].Name);
        }

        // Пограничное значение
        // Проверяет добавление сотрудника с пустой должностью 
        public void AddEmployee_EmptyPosition_Allowed()
        {
            if (File.Exists("employees.txt")) File.Delete("employees.txt");

            var manager = new EmployeeManager();
            var employee = new Employee("Петров", "", DateTime.Now);
            manager.AddEmployee(employee);

            Assert.AreEqual(1, manager.Employees.Count);
            Assert.AreEqual("", manager.Employees[0].Position);
        }

        // Проверяет удаление существующего сотрудника
        [TestMethod]
        public void RemoveEmployee_ExistingEmployee_RemovesSuccessfully()
        {
            if (File.Exists("employees.txt")) File.Delete("employees.txt");

            var manager = new EmployeeManager();
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            manager.AddEmployee(employee);
            Assert.AreEqual(1, manager.Employees.Count);

            manager.RemoveEmployee(employee);
            Assert.AreEqual(0, manager.Employees.Count);
        }

        // Проверяет, что при удалении null сотрудника выбрасывается исключение
        [TestMethod]
        public void RemoveEmployee_NullEmployee_ThrowsException()
        {
            var manager = new EmployeeManager();
            Assert.ThrowsException<ArgumentNullException>(() => manager.RemoveEmployee(null));
        }

        // Пограничное значение
        // Проверяет удаление несуществующего сотрудника 
        [TestMethod]
        public void RemoveEmployee_NonExistentEmployee_NoChange()
        {
            var manager = new EmployeeManager();
            manager.AddEmployee(new Employee("Существующий", "Автомеханик", DateTime.Now));
            var nonExistentEmployee = new Employee("Саша", "Менеджер", DateTime.Now);

            int countBefore = manager.Employees.Count;
            manager.RemoveEmployee(nonExistentEmployee);

            Assert.AreEqual(countBefore, manager.Employees.Count);
        }

        // Проверяет обновление отпуска с корректными датами
        [TestMethod]
        public void UpdateVacation_ValidDates_UpdatesSuccessfully()
        {
            var manager = new EmployeeManager();
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            manager.AddEmployee(employee);

            DateTime start = new DateTime(2025, 7, 1);
            DateTime end = new DateTime(2025, 7, 15);
            manager.UpdateVacation(employee, start, end);

            Assert.AreEqual(start, employee.VacationStart);
            Assert.AreEqual(end, employee.VacationEnd);
        }

        // Проверяет, что при обновлении отпуска с null сотрудником выбрасывается исключение
        [TestMethod]
        public void UpdateVacation_NullEmployee_ThrowsException()
        {
            var manager = new EmployeeManager();
            Assert.ThrowsException<ArgumentNullException>(() =>
                manager.UpdateVacation(null, DateTime.Now, DateTime.Now.AddDays(7)));
        }

        // Пограничное значение
        // Проверяет обновление отпуска для несуществующего сотрудника 
        [TestMethod]
        public void UpdateVacation_NonExistentEmployee_UpdatesEmployeeButNotInManager()
        {
            if (File.Exists("employees.txt")) File.Delete("employees.txt");

            var manager = new EmployeeManager();
            var nonExistentEmployee = new Employee("Саша", "Менеджер", DateTime.Now);
            DateTime start = new DateTime(2025, 7, 1);
            DateTime end = new DateTime(2025, 7, 15);

            manager.UpdateVacation(nonExistentEmployee, start, end);

            Assert.AreEqual(start, nonExistentEmployee.VacationStart);
            Assert.AreEqual(end, nonExistentEmployee.VacationEnd);
            Assert.AreEqual(0, manager.Employees.Count);
        }

        // Пограничное значение
        // Проверяет установку отпуска с датой начала после даты окончания 
        [TestMethod]
        public void UpdateVacation_StartAfterEnd_SetsBothDates()
        {
            var manager = new EmployeeManager();
            var employee = new Employee("Петров", "Автомеханик", DateTime.Now);
            manager.AddEmployee(employee);

            DateTime start = new DateTime(2025, 12, 20);
            DateTime end = new DateTime(2025, 12, 10);
            manager.UpdateVacation(employee, start, end);

            Assert.AreEqual(start, employee.VacationStart);
            Assert.AreEqual(end, employee.VacationEnd);
        }

        // Проверяет очистку отпуска (установка null)
        [TestMethod]
        public void UpdateVacation_SetToNull_ClearsVacation()
        {
            var manager = new EmployeeManager();
            var employee = new Employee("Петр", "Автомеханик", DateTime.Now);
            manager.AddEmployee(employee);
            manager.UpdateVacation(employee, DateTime.Now, DateTime.Now.AddDays(7));
            Assert.IsNotNull(employee.VacationStart);

            manager.UpdateVacation(employee, null, null);

            Assert.IsNull(employee.VacationStart);
            Assert.IsNull(employee.VacationEnd);
        }

        // Проверяет сохранение сотрудников в файл
        [TestMethod]
        public void SaveEmployees_WritesToFile()
        {
            string testFilePath = "employees.txt";
            if (File.Exists(testFilePath)) File.Delete(testFilePath);

            var manager = new EmployeeManager();
            var employee = new Employee("Петр", "Автомеханик", new DateTime(2026, 1, 1));
            manager.AddEmployee(employee);

            Assert.IsTrue(File.Exists(testFilePath));
            string content = File.ReadAllText(testFilePath);
            Assert.IsTrue(content.Contains("Петр"));

            File.Delete(testFilePath);
        }

        // Проверяет загрузку сотрудников из файла
        [TestMethod]
        public void LoadEmployees_ReadsFromFile()
        {
            string testFilePath = "employees.txt";
            if (File.Exists(testFilePath)) File.Delete(testFilePath);

            var manager1 = new EmployeeManager();
            var employee = new Employee("Петр", "Автомеханик", new DateTime(2026, 1, 1));
            manager1.AddEmployee(employee);

            var manager2 = new EmployeeManager();
            Assert.AreEqual("Петр", manager2.Employees[0].Name);

            File.Delete(testFilePath);
        }

        // Пограничное значение
        // Проверяет, что повреждённая строка в файле пропускается
        [TestMethod]
        public void LoadEmployees_CorruptedLine_Skipped()
        {
            string testFilePath = "employees.txt";
            if (File.Exists(testFilePath)) File.Delete(testFilePath);

            File.WriteAllText(testFilePath, "Неверная|строка|с|неправильным|количеством|частей");
            var manager = new EmployeeManager();

            Assert.AreEqual(0, manager.Employees.Count);
            File.Delete(testFilePath);
        }

        // Пограничное значение
        // Проверяет, что неправильный формат даты пропускается 
        [TestMethod]
        public void LoadEmployees_InvalidDateFormat_Skipped()
        {
            string testFilePath = "employees.txt";
            if (File.Exists(testFilePath)) File.Delete(testFilePath);

            File.WriteAllText(testFilePath, "Имя|Должность|не_дата||");
            var manager = new EmployeeManager();

            Assert.AreEqual(0, manager.Employees.Count);
            File.Delete(testFilePath);
        }
    }
}