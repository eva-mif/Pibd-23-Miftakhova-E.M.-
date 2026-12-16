using RentalApp.Entities;
using RentalApp.Repositories;

namespace RentalApp
{
    public partial class FormRental : Form
    {
        private readonly IRentalRepository _rentalRepository;
        private readonly IMediaProductRepository _mediaProductRepository;

        // Список, куда мы складываем выбранные диски перед сохранением
        private List<RentalItem> _rentalItems = new List<RentalItem>();

        // 1. Пустой конструктор (нужен для того, чтобы открывался дизайнер формы)
        public FormRental()
        {
            InitializeComponent();
        }

        // 2. Рабочий конструктор для программы (сюда Unity передаст все репозитории)
        public FormRental(IRentalRepository rentalRepository,
                          IClientRepository clientRepository,
                          IEmployeeRepository employeeRepository,
                          IMediaProductRepository mediaProductRepository)
        {
            InitializeComponent();
            _rentalRepository = rentalRepository;
            _mediaProductRepository = mediaProductRepository;

            // Заполняем ComboBox клиентов
            comboBoxClient.DataSource = clientRepository.ReadClients();
            comboBoxClient.DisplayMember = "FullName";
            comboBoxClient.ValueMember = "Id";

            // Заполняем ComboBox сотрудников
            comboBoxEmployee.DataSource = employeeRepository.ReadEmployees();
            comboBoxEmployee.DisplayMember = "FullName";
            comboBoxEmployee.ValueMember = "Id";

            // Заполняем ComboBox дисков
            comboBoxMediaProduct.DataSource = mediaProductRepository.ReadMediaProducts();
            comboBoxMediaProduct.DisplayMember = "Title";
            comboBoxMediaProduct.ValueMember = "Id";
        }

        // Кнопка "Добавить диск"
        private void buttonAddItem_Click(object sender, EventArgs e)
        {
            if (comboBoxMediaProduct.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите диск!", "Ошибка");
                return;
            }

            int mediaId = (int)comboBoxMediaProduct.SelectedValue!;
            int quantity = (int)numericUpDownQuantity.Value;

            // Создаем элемент проката
            var item = RentalItem.CreateEntity(0, 0, mediaId, quantity);

            // Достаем название диска, чтобы красиво вывести в таблицу
            var product = _mediaProductRepository.ReadMediaProductById(mediaId);
            item.MediaProductTitle = product?.Title ?? "Неизвестно";

            // Добавляем в наш список
            _rentalItems.Add(item);

            // Обновляем таблицу на форме
            dataGridViewItems.DataSource = null;
            dataGridViewItems.DataSource = _rentalItems;

            // Скрываем лишние колонки для красоты
            if (dataGridViewItems.Columns["Id"] != null) dataGridViewItems.Columns["Id"].Visible = false;
            if (dataGridViewItems.Columns["RentalId"] != null) dataGridViewItems.Columns["RentalId"].Visible = false;
            if (dataGridViewItems.Columns["MediaProductId"] != null) dataGridViewItems.Columns["MediaProductId"].Visible = false;
        }

        // Кнопка "Сохранить"
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboBoxClient.SelectedIndex < 0 || comboBoxEmployee.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите клиента и сотрудника!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_rentalItems.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один диск в прокат!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int clientId = (int)comboBoxClient.SelectedValue!;
                int employeeId = (int)comboBoxEmployee.SelectedValue!;
                DateTime date = dateTimePickerRental.Value;

                // Создаем прокат
                var rental = Rental.CreateEntity(0, clientId, employeeId, date);

                // Передаем в него список дисков!
                rental.SetRentalItems(_rentalItems);

                // Вызываем репозиторий (там сработает транзакция)
                _rentalRepository.CreateRental(rental);

                MessageBox.Show("Прокат успешно сохранен!", "Успех");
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