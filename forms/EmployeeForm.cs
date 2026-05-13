using System;
using System.Windows.Forms;
using Лаб1.models;

namespace Лаб1.forms
{
    public class EmployeeForm : Form
    {
        private EmployeeManager employeeManager;
        private TextBox nameTextBox;
        private TextBox positionTextBox;
        private DateTimePicker hireDatePicker;
        private DateTimePicker vacationStartPicker;
        private DateTimePicker vacationEndPicker;
        private Button addEmployeeButton;
        private Button removeEmployeeButton;
        private Button updateVacationButton;
        private ListBox employeesListBox;
        private Label hireDateLabel;
        private Label vacationStartLabel;
        private Label vacationEndLabel;

        public EmployeeForm()
        {
            this.Text = "Управление сотрудниками";
            this.Width = 540;
            this.Height = 480;

            nameTextBox = new TextBox
            {
                Location = new System.Drawing.Point(10, 10),
                Width = 130
            };
            nameTextBox.Text = "Имя";
            nameTextBox.ForeColor = System.Drawing.Color.Gray;
            nameTextBox.Enter += (s, ev) =>
            {
                if (nameTextBox.Text == "Имя")
                {
                    nameTextBox.Text = "";
                    nameTextBox.ForeColor = System.Drawing.Color.Black;
                }
            };
            nameTextBox.Leave += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(nameTextBox.Text))
                {
                    nameTextBox.Text = "Имя";
                    nameTextBox.ForeColor = System.Drawing.Color.Gray;
                }
            };

            positionTextBox = new TextBox
            {
                Location = new System.Drawing.Point(150, 10),
                Width = 130
            };
            positionTextBox.Text = "Должность";
            positionTextBox.ForeColor = System.Drawing.Color.Gray;
            positionTextBox.Enter += (s, ev) =>
            {
                if (positionTextBox.Text == "Должность")
                {
                    positionTextBox.Text = "";
                    positionTextBox.ForeColor = System.Drawing.Color.Black;
                }
            };
            positionTextBox.Leave += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(positionTextBox.Text))
                {
                    positionTextBox.Text = "Должность";
                    positionTextBox.ForeColor = System.Drawing.Color.Gray;
                }
            };

            hireDateLabel = new Label
            {
                Text = "Дата приема:",
                Location = new System.Drawing.Point(290, 12),
                Width = 75,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight
            };

            hireDatePicker = new DateTimePicker
            {
                Location = new System.Drawing.Point(370, 8),
                Width = 145
            };

            vacationStartLabel = new Label
            {
                Text = "Начало отпуска:",
                Location = new System.Drawing.Point(10, 45),
                Width = 90,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight
            };

            vacationStartPicker = new DateTimePicker
            {
                Location = new System.Drawing.Point(105, 42),
                Width = 180
            };

            vacationEndLabel = new Label
            {
                Text = "Конец отпуска:",
                Location = new System.Drawing.Point(295, 45),
                Width = 85,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight
            };

            vacationEndPicker = new DateTimePicker
            {
                Location = new System.Drawing.Point(385, 42),
                Width = 130
            };

            addEmployeeButton = new Button
            {
                Location = new System.Drawing.Point(10, 75),
                Text = "Добавить",
                Width = 100
            };
            addEmployeeButton.Click += AddEmployeeButton_Click;

            removeEmployeeButton = new Button
            {
                Location = new System.Drawing.Point(120, 75),
                Text = "Удалить",
                Width = 100
            };
            removeEmployeeButton.Click += RemoveEmployeeButton_Click;

            updateVacationButton = new Button
            {
                Location = new System.Drawing.Point(230, 75),
                Text = "Обновить отпуск",
                Width = 110
            };
            updateVacationButton.Click += UpdateVacationButton_Click;

            employeesListBox = new ListBox
            {
                Location = new System.Drawing.Point(10, 110),
                Width = 505,
                Height = 320
            };

            this.Controls.Add(nameTextBox);
            this.Controls.Add(positionTextBox);
            this.Controls.Add(hireDateLabel);
            this.Controls.Add(hireDatePicker);
            this.Controls.Add(vacationStartLabel);
            this.Controls.Add(vacationStartPicker);
            this.Controls.Add(vacationEndLabel);
            this.Controls.Add(vacationEndPicker);
            this.Controls.Add(addEmployeeButton);
            this.Controls.Add(removeEmployeeButton);
            this.Controls.Add(updateVacationButton);
            this.Controls.Add(employeesListBox);

            employeeManager = new EmployeeManager();
            UpdateEmployeesList();
        }

        private void UpdateEmployeesList()
        {
            employeesListBox.Items.Clear();
            foreach (var employee in employeeManager.Employees)
            {
                string vacationStatus = employee.IsOnVacation ? "В отпуске" : "На работе";
                employeesListBox.Items.Add($"{employee.Name} - {employee.Position} ({vacationStatus})");
            }
        }

        private void AddEmployeeButton_Click(object sender, EventArgs e)
        {
            string name = nameTextBox.Text;
            string position = positionTextBox.Text;

            if (string.IsNullOrEmpty(name) || name == "Имя" ||
                string.IsNullOrEmpty(position) || position == "Должность")
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            DateTime hireDate = hireDatePicker.Value;
            Employee newEmployee = new Employee(name, position, hireDate);

            try
            {
                employeeManager.AddEmployee(newEmployee);
                nameTextBox.Text = "Имя";
                nameTextBox.ForeColor = System.Drawing.Color.Gray;
                positionTextBox.Text = "Должность";
                positionTextBox.ForeColor = System.Drawing.Color.Gray;
                UpdateEmployeesList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RemoveEmployeeButton_Click(object sender, EventArgs e)
        {
            if (employeesListBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите сотрудника для удаления!");
                return;
            }

            string selectedItem = employeesListBox.SelectedItem.ToString();
            string[] parts = selectedItem.Split(new[] { '-' }, StringSplitOptions.None);
            if (parts.Length >= 2)
            {
                string name = parts[0].Trim();
                string positionWithStatus = parts[1].Trim();
                string position = positionWithStatus.Split(' ')[0];

                var employeeToRemove = employeeManager.Employees.Find(emp => emp.Name == name && emp.Position == position);
                if (employeeToRemove != null)
                {
                    try
                    {
                        employeeManager.RemoveEmployee(employeeToRemove);
                        UpdateEmployeesList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void UpdateVacationButton_Click(object sender, EventArgs ev)
        {
            if (employeesListBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите сотрудника для обновления отпуска!");
                return;
            }

            string selectedItem = employeesListBox.SelectedItem.ToString();
            string[] parts = selectedItem.Split(new[] { '-' }, StringSplitOptions.None);
            if (parts.Length >= 2)
            {
                string name = parts[0].Trim();
                string positionWithStatus = parts[1].Trim();
                string position = positionWithStatus.Split(' ')[0];

                var employeeToUpdate = employeeManager.Employees.Find(emp => emp.Name == name && emp.Position == position);
                if (employeeToUpdate != null)
                {
                    DateTime vacationStart = vacationStartPicker.Value;
                    DateTime vacationEnd = vacationEndPicker.Value;

                    if (vacationStart >= vacationEnd)
                    {
                        MessageBox.Show("Дата начала должна быть раньше даты окончания!");
                        return;
                    }

                    try
                    {
                        employeeManager.UpdateVacation(employeeToUpdate, vacationStart, vacationEnd);
                        UpdateEmployeesList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }
    }
}