using RentalApp.Entities;
using RentalApp.Repositories;
using Unity;

namespace RentalApp
{
    public partial class FormMediaProducts : Form
    {
        private readonly IUnityContainer _container;
        private readonly IMediaProductRepository _mediaProductRepository;

        public FormMediaProducts(IUnityContainer container, IMediaProductRepository mediaProductRepository)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _mediaProductRepository = mediaProductRepository ?? throw new ArgumentNullException(nameof(mediaProductRepository));
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            _container.Resolve<FormMediaProduct>().ShowDialog();
            LoadList();
        }

        private void buttonUpd_Click(object sender, EventArgs e)
        {
            if (!TryGetIdentifierFromSelectedRow(out var findId)) return;
            var form = _container.Resolve<FormMediaProduct>();
            form.Id = findId;
            form.ShowDialog();
            LoadList();
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (!TryGetIdentifierFromSelectedRow(out var findId)) return;
            if (MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _mediaProductRepository.DeleteMediaProduct(findId);
                LoadList();
            }
        }

        private void LoadList()
        {
            dataGridViewData.DataSource = _mediaProductRepository.ReadMediaProducts();
            if (dataGridViewData.Columns["Id"] != null) dataGridViewData.Columns["Id"].Visible = false;
        }

        private bool TryGetIdentifierFromSelectedRow(out int id)
        {
            id = 0;
            if (dataGridViewData.SelectedRows.Count < 1) return false;
            id = Convert.ToInt32(dataGridViewData.SelectedRows[0].Cells["Id"].Value);
            return true;
        }
    }
}