using Unity;

namespace RentalApp
{
    public partial class FormMain : Form
    {
        // Поле для хранения контейнера
        private readonly IUnityContainer _container;

        // Конструктор, который принимает контейнер
        public FormMain(IUnityContainer container)
        {
            InitializeComponent();
            _container = container;
        }

        private void клиентыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Через контейнер достаем форму и показываем
            _container.Resolve<FormClients>().ShowDialog();
        }

        private void сотрудникиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _container.Resolve<FormEmployees>().ShowDialog();
        }

        private void жанрыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _container.Resolve<FormGenres>().ShowDialog();
        }

        private void дискиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _container.Resolve<FormMediaProducts>().ShowDialog();
        }

        private void прокатToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _container.Resolve<FormRentals>().ShowDialog();
        }

        private void ДокументСоСправочникамиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _container.Resolve<FormDirectoryReport>().ShowDialog();

        }

        private void движениеДискаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _container.Resolve<FormMediaProductReport>().ShowDialog();
        }

        private void распределениеДисковToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _container.Resolve<FormMediaProductChartReport>().ShowDialog();
        }
    }
}