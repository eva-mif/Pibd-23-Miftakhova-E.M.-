using RentalApp.Entities;
using RentalApp.Repositories;
using Unity;

namespace RentalApp
{
    public partial class FormRentals : Form
    {
        private readonly IUnityContainer _container;
        private readonly IRentalRepository _rentalRepository;

        public FormRentals(IUnityContainer container, IRentalRepository rentalRepository)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _rentalRepository = rentalRepository ?? throw new ArgumentNullException(nameof(rentalRepository));
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormRental>().ShowDialog();
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии: {ex.Message}", "Ошибка");
            }
        }

        private void LoadList()
        {
            dataGridViewData.DataSource = _rentalRepository.ReadRentals();
            if (dataGridViewData.Columns["Id"] != null) dataGridViewData.Columns["Id"].Visible = false;
        }
    }
}