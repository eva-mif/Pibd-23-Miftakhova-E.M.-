using RentalApp.Entities;
using RentalApp.Repositories;
using System.ComponentModel;

namespace RentalApp
{
    public partial class FormClient : Form
    {
        private readonly IClientRepository _clientRepository;
        private int? _clientId; // Храним ID, если это редактирование

        // Свойство для передачи ID из формы списка (как на стр. 52)
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                try
                {
                    var client = _clientRepository.ReadClientById(value);
                    if (client == null)
                    {
                        throw new InvalidDataException("Клиент не найден");
                    }
                    textBoxFirstName.Text = client.FirstName;
                    textBoxLastName.Text = client.LastName;
                    textBoxPhone.Text = client.Phone;
                    _clientId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public FormClient(IClientRepository clientRepository)
        {
            InitializeComponent();
            _clientRepository = clientRepository ?? throw new ArgumentNullException(nameof(clientRepository));
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxFirstName.Text) ||
                    string.IsNullOrWhiteSpace(textBoxLastName.Text) ||
                    string.IsNullOrWhiteSpace(textBoxPhone.Text))
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                if (_clientId.HasValue)
                {
                    // Редактирование
                    var client = Client.CreateEntity(_clientId.Value, textBoxFirstName.Text, textBoxLastName.Text, textBoxPhone.Text);
                    _clientRepository.UpdateClient(client);
                }
                else
                {
                    // Создание
                    var client = Client.CreateEntity(0, textBoxFirstName.Text, textBoxLastName.Text, textBoxPhone.Text);
                    _clientRepository.CreateClient(client);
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