using Unity;

namespace RentalApp
{
    public partial class FormMediaProductChartReport : Form
    {
        private string _fileName = string.Empty;
        private readonly IUnityContainer _container;

        public FormMediaProductChartReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
            dateTimePicker.Value = DateTime.Today;
        }

        private void buttonSelectFile_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog()
            {
                Filter = "Pdf Files | *.pdf"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _fileName = sfd.FileName;
                labelFileName.Text = Path.GetFileName(_fileName);
            }
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_fileName))
                    throw new Exception("Не выбран файл для отчёта");

                if (_container.Resolve<ChartReport>().CreateChart(_fileName, dateTimePicker.Value))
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