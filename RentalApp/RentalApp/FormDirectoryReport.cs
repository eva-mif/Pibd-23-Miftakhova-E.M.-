using Unity;

namespace RentalApp
{
    public partial class FormDirectoryReport : Form
    {
        private readonly IUnityContainer _container;

        public FormDirectoryReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                if (!checkBoxClients.Checked && !checkBoxEmployees.Checked && !checkBoxMediaProducts.Checked)
                {
                    throw new Exception("Не выбран ни один справочник для выгрузки");
                }

                var sfd = new SaveFileDialog()
                {
                    Filter = "Word Documents | *.docx"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                {
                    return; // Если пользователь передумал сохранять, просто выходим
                }

                if (_container.Resolve<DocReport>().CreateDoc(sfd.FileName,
                    checkBoxClients.Checked,
                    checkBoxEmployees.Checked,
                    checkBoxMediaProducts.Checked))
                {
                    MessageBox.Show("Документ успешно сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Возникли ошибки. Подробности в логах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при создании отчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}