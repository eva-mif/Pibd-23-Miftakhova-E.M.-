using System.ComponentModel;
using RentalApp.Entities;
using RentalApp.Enums;
using RentalApp.Repositories;

namespace RentalApp
{
    public partial class FormMediaProduct : Form
    {
        private readonly IMediaProductRepository _mediaProductRepository;
        private readonly IGenreRepository _genreRepository;
        private int? _productId;

        // Атрибуты, чтобы дизайнер не ругался на свойство Id
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Id
        {
            set
            {
                var product = _mediaProductRepository.ReadMediaProductById(value);
                if (product != null)
                {
                    textBoxTitle.Text = product.Title;
                    comboBoxGenre.SelectedValue = product.GenreId;
                    comboBoxFormat.SelectedItem = product.Format;
                    numericUpDownPrice.Value = product.Price;
                    _productId = value;
                }
            }
        }

        // Внедряем сразу ДВА репозитория: диски и жанры (для выпадающего списка жанров)
        public FormMediaProduct(IMediaProductRepository mediaProductRepository, IGenreRepository genreRepository)
        {
            InitializeComponent();
            _mediaProductRepository = mediaProductRepository;
            _genreRepository = genreRepository;

            // Заполняем ComboBox жанров данными из БД (пока пустыми, так как репозиторий-заглушка)
            comboBoxGenre.DataSource = _genreRepository.ReadGenres();
            comboBoxGenre.DisplayMember = "Name"; // Показывать пользователю название жанра
            comboBoxGenre.ValueMember = "Id";     // Внутри хранить Id жанра

            // Заполняем ComboBox форматов значениями из перечисления MediaFormat (CD, DVD, BluRay)
            comboBoxFormat.DataSource = Enum.GetValues(typeof(MediaFormat));
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxTitle.Text) || comboBoxGenre.SelectedIndex < 0 || comboBoxFormat.SelectedIndex < 0)
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var format = (MediaFormat)comboBoxFormat.SelectedItem!;
            int genreId = (int)comboBoxGenre.SelectedValue!;

            if (_productId.HasValue)
            {
                _mediaProductRepository.UpdateMediaProduct(MediaProduct.CreateEntity(_productId.Value, textBoxTitle.Text, genreId, format, numericUpDownPrice.Value));
            }
            else
            {
                _mediaProductRepository.CreateMediaProduct(MediaProduct.CreateEntity(0, textBoxTitle.Text, genreId, format, numericUpDownPrice.Value));
            }
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();
    }
}