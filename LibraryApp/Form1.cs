using LibraryApp.Models;
using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Data;

namespace LibraryApp
{
    public partial class Form1 : Form
    {
        private const string AuthorsQuery = "SELECT Id, FirstName, LastName, DateOfBirth FROM Authors";
        private const string BooksQuery =
            "SELECT B.Id, B.Title, CONCAT(A.LastName, ' ', A.FirstName) AS Author, B.AuthorId, B.PublishedDate, B.Price " +
            "FROM Books B JOIN Authors A ON A.Id = B.AuthorId";

        private string connectionString = string.Empty;
        private DataTable? dataTable = null;

        public Form1()
        {
            InitializeComponent();
            btnDeleteBook.Click += btnDeleteBook_Click;
            btnSerch.Click += btnSerch_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            LoadAuthors();
            LoadBooks();
        }

        private void btnLoadData_Click(object sender, EventArgs e)
        {
            LoadAuthors();
            LoadBooks();
        }

        private void LoadAuthors()
        {
            UploadDB(AuthorsQuery, dataGridViewAuthors);
        }

        private void LoadBooks()
        {
            UploadDB(BooksQuery, dataGridViewBooks);
            HideAuthorIdColumn();
        }

        private void HideAuthorIdColumn()
        {
            if (dataGridViewBooks.Columns["AuthorId"] != null)
            {
                dataGridViewBooks.Columns["AuthorId"].Visible = false;
            }
        }

        private void UploadDB(string query, DataGridView dataGridView)
        {
            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();
                dataTable = new DataTable();

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader dataReader = command.ExecuteReader())
                {
                    dataTable.Load(dataReader);
                    dataGridView.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            }
            finally
            {
                connection?.Close();
            }
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            Author author = new Author();
            AuthorForm authorForm = new AuthorForm(author);
            if (authorForm.ShowDialog() == DialogResult.OK)
            {
                AddAuthorToDB(author);
                LoadAuthors();
            }
        }

        private void AddAuthorToDB(Author author)
        {
            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();

                string query = "INSERT INTO Authors(FirstName, LastName, DateOfBirth) VALUES (@FirstName, @LastName, @DateOfBirth)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = author.FirstName;
                    command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = author.LastName;
                    command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = author.DateofBirth.Date;

                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Додано {count} рядків. Автора додано до БД!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                connection?.Close();
            }
        }

        private void btnEditAuthor_Click(object sender, EventArgs e)
        {
            if (dataGridViewAuthors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Виберіть автора для редагування!");
                return;
            }

            DataGridViewRow selectedRow = dataGridViewAuthors.SelectedRows[0];
            Author author = new Author
            {
                Id = Convert.ToInt32(selectedRow.Cells["Id"].Value),
                FirstName = selectedRow.Cells["FirstName"].Value?.ToString() ?? string.Empty,
                LastName = selectedRow.Cells["LastName"].Value?.ToString() ?? string.Empty,
                DateofBirth = Convert.ToDateTime(selectedRow.Cells["DateOfBirth"].Value)
            };

            AuthorForm authorForm = new AuthorForm(author);
            if (authorForm.ShowDialog() == DialogResult.OK)
            {
                UpdateAuthorInDB(author);
                LoadAuthors();
            }
        }

        private void UpdateAuthorInDB(Author author)
        {
            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();

                string query = "UPDATE Authors SET FirstName = @FirstName, LastName = @LastName, DateOfBirth = @DateOfBirth WHERE Id = @Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = author.FirstName;
                    command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = author.LastName;
                    command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = author.DateofBirth.Date;
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = author.Id;

                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Оновлено {count} рядків. Автор оновлений у БД!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                connection?.Close();
            }
        }

        private void btnDeleteAuthor_Click(object sender, EventArgs e)
        {
            if (dataGridViewAuthors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Виберіть автора для видалення!");
                return;
            }

            DataGridViewRow selectedRow = dataGridViewAuthors.SelectedRows[0];
            int authorId = Convert.ToInt32(selectedRow.Cells["Id"].Value);

            var result = MessageBox.Show(
                "Ви впевнені, що хочете видалити цього автора?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                DeleteAuthorFromDB(authorId);
                LoadAuthors();
                LoadBooks();
            }
        }

        private void DeleteAuthorFromDB(int authorId)
        {
            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();

                string query = "DELETE FROM Authors WHERE Id = @Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = authorId;
                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Видалено {count} рядків. Автора видалено з БД!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                connection?.Close();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                MessageBox.Show("Введіть текст для пошуку!");
                return;
            }

            string query = "SELECT Id, FirstName, LastName, DateOfBirth FROM Authors WHERE LastName LIKE @search";
            SearchAuthorToListView(query, search);
        }

        private void SearchAuthorToListView(string query, string search)
        {
            listViewInfo.Items.Clear();
            listViewInfo.Columns.Clear();
            listViewInfo.View = View.Details;
            listViewInfo.FullRowSelect = true;

            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@search", SqlDbType.NVarChar, 50).Value = $"%{search}%";

                    using (SqlDataReader dataReader = command.ExecuteReader())
                    {
                        for (int i = 0; i < dataReader.FieldCount; i++)
                        {
                            int width = dataReader.GetName(i) == "Id" ? 50 : 110;
                            listViewInfo.Columns.Add(dataReader.GetName(i), width);
                        }

                        while (dataReader.Read())
                        {
                            ListViewItem item = new ListViewItem(dataReader[0]?.ToString() ?? string.Empty);
                            for (int i = 1; i < dataReader.FieldCount; i++)
                            {
                                item.SubItems.Add(dataReader[i]?.ToString() ?? string.Empty);
                            }
                            listViewInfo.Items.Add(item);
                        }

                        if (listViewInfo.Items.Count == 0)
                        {
                            MessageBox.Show("Нічого не знайдено");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            }
            finally
            {
                connection?.Close();
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            Book book = new Book();
            BookForm bookForm = new BookForm(book);
            if (bookForm.ShowDialog() == DialogResult.OK)
            {
                AddBookToDB(book);
                LoadBooks();
            }
        }

        private void AddBookToDB(Book book)
        {
            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();

                string query = "INSERT INTO Books(Title, AuthorId, PublishedDate, Price) VALUES (@Title, @AuthorId, @PublishedDate, @Price)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Title", SqlDbType.NVarChar, 100).Value = book.Title;
                    command.Parameters.Add("@AuthorId", SqlDbType.Int).Value = book.AuthorId;
                    command.Parameters.Add("@PublishedDate", SqlDbType.Date).Value = book.PublishedDate.Date;
                    command.Parameters.Add("@Price", SqlDbType.Decimal).Value = book.Price;

                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Додано {count} рядків. Книгу додано до БД!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                connection?.Close();
            }
        }

        private void btnEditBook_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Виберіть книгу для редагування!");
                return;
            }

            DataGridViewRow selectedRow = dataGridViewBooks.SelectedRows[0];
            Book book = new Book
            {
                Id = Convert.ToInt32(selectedRow.Cells["Id"].Value),
                Title = selectedRow.Cells["Title"].Value?.ToString() ?? string.Empty,
                AuthorId = Convert.ToInt32(selectedRow.Cells["AuthorId"].Value),
                Price = Convert.ToDecimal(selectedRow.Cells["Price"].Value),
                PublishedDate = Convert.ToDateTime(selectedRow.Cells["PublishedDate"].Value)
            };

            BookForm bookForm = new BookForm(book);
            if (bookForm.ShowDialog() == DialogResult.OK)
            {
                UpdateBookToDB(book);
                LoadBooks();
            }
        }

        private void UpdateBookToDB(Book book)
        {
            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();

                string query = "UPDATE Books SET Title = @Title, AuthorId = @AuthorId, PublishedDate = @PublishedDate, Price = @Price WHERE Id = @Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Title", SqlDbType.NVarChar, 100).Value = book.Title;
                    command.Parameters.Add("@AuthorId", SqlDbType.Int).Value = book.AuthorId;
                    command.Parameters.Add("@PublishedDate", SqlDbType.Date).Value = book.PublishedDate.Date;
                    command.Parameters.Add("@Price", SqlDbType.Decimal).Value = book.Price;
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = book.Id;

                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Оновлено {count} рядків. Книгу оновлено у БД!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                connection?.Close();
            }
        }

        private void btnDeleteBook_Click(object? sender, EventArgs e)
        {
            if (dataGridViewBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Виберіть книгу для видалення!");
                return;
            }

            DataGridViewRow selectedRow = dataGridViewBooks.SelectedRows[0];
            int bookId = Convert.ToInt32(selectedRow.Cells["Id"].Value);

            var result = MessageBox.Show(
                "Ви впевнені, що хочете видалити цю книгу?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                DeleteBookFromDB(bookId);
                LoadBooks();
            }
        }

        private void DeleteBookFromDB(int bookId)
        {
            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();

                string query = "DELETE FROM Books WHERE Id = @Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = bookId;
                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Видалено {count} рядків. Книгу видалено з БД!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                connection?.Close();
            }
        }

        private void btnSerch_Click(object? sender, EventArgs e)
        {
            string title = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Введіть назву книги для пошуку!");
                return;
            }

            SearchBooksByTitle(title);
        }

        private void SearchBooksByTitle(string title)
        {
            SqlConnection connection = null;
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();

                string query =
                    "SELECT B.Id, B.Title, CONCAT(A.LastName, ' ', A.FirstName) AS Author, B.AuthorId, B.PublishedDate, B.Price " +
                    "FROM Books B JOIN Authors A ON A.Id = B.AuthorId " +
                    "WHERE B.Title LIKE @title";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@title", SqlDbType.NVarChar, 100).Value = $"%{title}%";

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewBooks.DataSource = dt;
                    HideAuthorIdColumn();

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Книг за таким запитом не знайдено.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                connection?.Close();
            }
        }
    }
}