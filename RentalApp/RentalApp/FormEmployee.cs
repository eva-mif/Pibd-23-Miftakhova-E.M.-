using System.ComponentModel;
using RentalApp.Entities;
using RentalApp.Enums;
using RentalApp.Repositories;

namespace RentalApp
{
    public partial class FormEmployee : Form
    {
        private readonly IEmployeeRepository _employeeRepository;
        private int? _employeeId;

        // Эти атрибуты нужны, чтобы дизайнер Visual Studio не ругался на свойство Id
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                try
                {
                    var employee = _employeeRepository.ReadEmployeeById(value);
                    if (employee == null)
                    {
                        throw new InvalidDataException("Сотрудник не найден");
                    }
                    // ИСПРАВЛЕНО: используем textBox вместо label
                    textBoxFirstName.Text = employee.FirstName;
                    textBoxLastName.Text = employee.LastName;
                    comboBoxPost.SelectedItem = employee.Post;
                    _employeeId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public FormEmployee(IEmployeeRepository employeeRepository)
        {
            InitializeComponent();
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));

            // Заполняем ComboBox значениями из перечисления
            comboBoxPost.DataSource = Enum.GetValues(typeof(EmployeePost));
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                // ИСПРАВЛЕНО: проверяем текст в TextBox и индекс в ComboBox
                if (string.IsNullOrWhiteSpace(textBoxFirstName.Text) ||
                    string.IsNullOrWhiteSpace(textBoxLastName.Text) ||
                    comboBoxPost.SelectedIndex < 0)
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                var post = (EmployeePost)comboBoxPost.SelectedItem!;

                if (_employeeId.HasValue)
                {
                    var employee = Employee.CreateEntity(_employeeId.Value, textBoxFirstName.Text, textBoxLastName.Text, post);
                    _employeeRepository.UpdateEmployee(employee);
                }
                else
                {
                    var employee = Employee.CreateEntity(0, textBoxFirstName.Text, textBoxLastName.Text, post);
                    _employeeRepository.CreateEmployee(employee);
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();
    }
}