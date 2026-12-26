using LibraryApp.Models;
using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Globalization;

namespace LibraryApp
{
    public partial class BookForm : Form
    {
        private readonly Book book;
        private string connectionString = string.Empty;

        public BookForm(Book book)
        {
            InitializeComponent();
            this.book = book;

            txtBoxTitle.Text = book.Title ?? string.Empty;
            txtBoxPrice.Text = book.Price > 0 ? book.Price.ToString(CultureInfo.CurrentCulture) : string.Empty;

            if (book.PublishedDate > DateTimePicker.MinimumDateTime && book.PublishedDate < DateTimePicker.MaximumDateTime)
                dateTimePublish.Value = book.PublishedDate;
            else
                dateTimePublish.Value = DateTime.Now;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBoxTitle.Text))
            {
                MessageBox.Show("Введіть назву книги!");
                return;
            }

            string priceText = txtBoxPrice.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                MessageBox.Show("Введіть коректну вартість книги!");
                return;
            }

            if (comboBoxAuthor.SelectedIndex == -1 || comboBoxAuthor.SelectedValue == null)
            {
                MessageBox.Show("Виберіть автора!");
                return;
            }

            book.Title = txtBoxTitle.Text.Trim();
            book.Price = price;
            book.PublishedDate = dateTimePublish.Value;
            book.AuthorId = Convert.ToInt32(comboBoxAuthor.SelectedValue);
            DialogResult = DialogResult.OK;
        }

        private void BookForm_Load(object sender, EventArgs e)
        {
            connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            List<Author> authors = new List<Author>();
            SqlConnection connection = null;

            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();

                string query = "SELECT Id, FirstName, LastName, DateOfBirth FROM Authors";
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Author author = new Author
                        {
                            Id = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            DateofBirth = reader.GetDateTime(3)
                        };
                        authors.Add(author);
                    }
                }

                comboBoxAuthor.DataSource = null;
                comboBoxAuthor.DisplayMember = "Fullname";
                comboBoxAuthor.ValueMember = "Id";
                comboBoxAuthor.DataSource = authors;

                if (book.AuthorId > 0 && authors.Any(a => a.Id == book.AuthorId))
                {
                    comboBoxAuthor.SelectedValue = book.AuthorId;
                }
                else if (comboBoxAuthor.Items.Count > 0)
                {
                    comboBoxAuthor.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження авторів: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                connection?.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}