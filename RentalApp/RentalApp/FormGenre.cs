using System.ComponentModel;
using RentalApp.Entities;
using RentalApp.Repositories;

namespace RentalApp
{
    public partial class FormGenre : Form
    {
        private readonly IGenreRepository _genreRepository;
        private int? _genreId;

        // ВОТ ЭТИ ДВЕ СТРОКИ ЛЕЧАТ ОШИБКУ СЕРИАЛИЗАЦИИ
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                var genre = _genreRepository.ReadGenreById(value);
                if (genre != null)
                {
                    textBoxName.Text = genre.Name;
                    _genreId = value;
                }
            }
        }

        public FormGenre(IGenreRepository genreRepository)
        {
            InitializeComponent();
            _genreRepository = genreRepository;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите название!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_genreId.HasValue)
            {
                _genreRepository.UpdateGenre(Genre.CreateEntity(_genreId.Value, textBoxName.Text));
            }
            else
            {
                _genreRepository.CreateGenre(Genre.CreateEntity(0, textBoxName.Text));
            }
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();
    }
}