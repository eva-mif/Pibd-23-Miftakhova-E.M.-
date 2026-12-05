using Unity;
using RentalApp.Repositories;

namespace RentalApp
{
    public partial class FormMediaProductReport : Form
    {
        private readonly IUnityContainer _container;

        public FormMediaProductReport(IUnityContainer container, IMediaProductRepository mediaProductRepository)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));

            comboBoxMediaProduct.DataSource = mediaProductRepository.ReadMediaProducts();
            comboBoxMediaProduct.DisplayMember = "Title";
            comboBoxMediaProduct.ValueMember = "Id";
        }

        private void buttonSelectFile_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog()
            {
                Filter = "Excel Files | *.xlsx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
                textBoxFilePath.Text = sfd.FileName;
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxFilePath.Text))
                    throw new Exception("Не выбран файл для отчёта");

                if (comboBoxMediaProduct.SelectedIndex < 0)
                    throw new Exception("Не выбран диск");

                if (dateTimePickerEnd.Value <= dateTimePickerStart.Value)
                    throw new Exception("Дата окончания должна быть позже даты начала");

                if (_container.Resolve<TableReport>().CreateTable(
                    textBoxFilePath.Text,
                    (int)comboBoxMediaProduct.SelectedValue!,
                    dateTimePickerStart.Value,
                    dateTimePickerEnd.Value))
                {
                    MessageBox.Show("Документ сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Ошибки при формировании. Подробности в логах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}