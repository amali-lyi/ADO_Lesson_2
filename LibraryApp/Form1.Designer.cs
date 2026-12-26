namespace LibraryApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPageAuthors = new TabPage();
            btnSearch = new Button();
            btnDeleteAuthor = new Button();
            btnEditAuthor = new Button();
            btnAddAuthor = new Button();
            dataGridViewAuthors = new DataGridView();
            tabPageBooks = new TabPage();
            btnSerch = new Button();
            btnDeleteBook = new Button();
            btnEditBook = new Button();
            btnAddBook = new Button();
            dataGridViewBooks = new DataGridView();
            txtSearch = new TextBox();
            labelSearch = new Label();
            btnLoadData = new Button();
            listViewInfo = new ListView();
            tabControl1.SuspendLayout();
            tabPageAuthors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAuthors).BeginInit();
            tabPageBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageAuthors);
            tabControl1.Controls.Add(tabPageBooks);
            tabControl1.Location = new Point(-3, 46);
            tabControl1.Margin = new Padding(3, 2, 3, 2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(751, 332);
            tabControl1.TabIndex = 0;
            // 
            // tabPageAuthors
            // 
            tabPageAuthors.Controls.Add(btnSearch);
            tabPageAuthors.Controls.Add(btnDeleteAuthor);
            tabPageAuthors.Controls.Add(btnEditAuthor);
            tabPageAuthors.Controls.Add(btnAddAuthor);
            tabPageAuthors.Controls.Add(dataGridViewAuthors);
            tabPageAuthors.Location = new Point(4, 24);
            tabPageAuthors.Margin = new Padding(3, 2, 3, 2);
            tabPageAuthors.Name = "tabPageAuthors";
            tabPageAuthors.Padding = new Padding(3, 2, 3, 2);
            tabPageAuthors.Size = new Size(743, 304);
            tabPageAuthors.TabIndex = 0;
            tabPageAuthors.Text = "Authors";
            tabPageAuthors.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(333, 277);
            btnSearch.Margin = new Padding(3, 2, 3, 2);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(82, 22);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDeleteAuthor
            // 
            btnDeleteAuthor.Location = new Point(228, 277);
            btnDeleteAuthor.Margin = new Padding(3, 2, 3, 2);
            btnDeleteAuthor.Name = "btnDeleteAuthor";
            btnDeleteAuthor.Size = new Size(82, 22);
            btnDeleteAuthor.TabIndex = 3;
            btnDeleteAuthor.Text = "Delete";
            btnDeleteAuthor.UseVisualStyleBackColor = true;
            btnDeleteAuthor.Click += btnDeleteAuthor_Click;
            // 
            // btnEditAuthor
            // 
            btnEditAuthor.Location = new Point(130, 277);
            btnEditAuthor.Margin = new Padding(3, 2, 3, 2);
            btnEditAuthor.Name = "btnEditAuthor";
            btnEditAuthor.Size = new Size(82, 22);
            btnEditAuthor.TabIndex = 2;
            btnEditAuthor.Text = "Edit";
            btnEditAuthor.UseVisualStyleBackColor = true;
            btnEditAuthor.Click += btnEditAuthor_Click;
            // 
            // btnAddAuthor
            // 
            btnAddAuthor.Location = new Point(28, 277);
            btnAddAuthor.Margin = new Padding(3, 2, 3, 2);
            btnAddAuthor.Name = "btnAddAuthor";
            btnAddAuthor.Size = new Size(82, 22);
            btnAddAuthor.TabIndex = 1;
            btnAddAuthor.Text = "Add";
            btnAddAuthor.UseVisualStyleBackColor = true;
            btnAddAuthor.Click += btnAddAuthor_Click;
            // 
            // dataGridViewAuthors
            // 
            dataGridViewAuthors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAuthors.Location = new Point(10, 16);
            dataGridViewAuthors.Margin = new Padding(3, 2, 3, 2);
            dataGridViewAuthors.Name = "dataGridViewAuthors";
            dataGridViewAuthors.RowHeadersWidth = 51;
            dataGridViewAuthors.Size = new Size(716, 248);
            dataGridViewAuthors.TabIndex = 0;
            // 
            // tabPageBooks
            // 
            tabPageBooks.Controls.Add(btnSerch);
            tabPageBooks.Controls.Add(btnDeleteBook);
            tabPageBooks.Controls.Add(btnEditBook);
            tabPageBooks.Controls.Add(btnAddBook);
            tabPageBooks.Controls.Add(dataGridViewBooks);
            tabPageBooks.Location = new Point(4, 24);
            tabPageBooks.Margin = new Padding(3, 2, 3, 2);
            tabPageBooks.Name = "tabPageBooks";
            tabPageBooks.Padding = new Padding(3, 2, 3, 2);
            tabPageBooks.Size = new Size(743, 304);
            tabPageBooks.TabIndex = 1;
            tabPageBooks.Text = "Books";
            tabPageBooks.UseVisualStyleBackColor = true;
            // 
            // btnSerch
            // 
            btnSerch.Location = new Point(325, 282);
            btnSerch.Margin = new Padding(3, 2, 3, 2);
            btnSerch.Name = "btnSerch";
            btnSerch.Size = new Size(82, 22);
            btnSerch.TabIndex = 5;
            btnSerch.Text = "Search";
            btnSerch.UseVisualStyleBackColor = true;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.Location = new Point(217, 281);
            btnDeleteBook.Margin = new Padding(3, 2, 3, 2);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(82, 22);
            btnDeleteBook.TabIndex = 4;
            btnDeleteBook.Text = "Delete";
            btnDeleteBook.UseVisualStyleBackColor = true;
            // 
            // btnEditBook
            // 
            btnEditBook.Location = new Point(111, 281);
            btnEditBook.Margin = new Padding(3, 2, 3, 2);
            btnEditBook.Name = "btnEditBook";
            btnEditBook.Size = new Size(82, 22);
            btnEditBook.TabIndex = 3;
            btnEditBook.Text = "Edit";
            btnEditBook.UseVisualStyleBackColor = true;
            btnEditBook.Click += btnEditBook_Click;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(10, 281);
            btnAddBook.Margin = new Padding(3, 2, 3, 2);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(82, 22);
            btnAddBook.TabIndex = 2;
            btnAddBook.Text = "Add";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // dataGridViewBooks
            // 
            dataGridViewBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBooks.Location = new Point(8, 6);
            dataGridViewBooks.Margin = new Padding(3, 2, 3, 2);
            dataGridViewBooks.Name = "dataGridViewBooks";
            dataGridViewBooks.RowHeadersWidth = 51;
            dataGridViewBooks.Size = new Size(731, 262);
            dataGridViewBooks.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(169, 9);
            txtSearch.Margin = new Padding(3, 2, 3, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(358, 23);
            txtSearch.TabIndex = 1;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(10, 11);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(116, 15);
            labelSearch.TabIndex = 2;
            labelSearch.Text = "Enter author or book";
            // 
            // btnLoadData
            // 
            btnLoadData.Location = new Point(626, -2);
            btnLoadData.Margin = new Padding(3, 2, 3, 2);
            btnLoadData.Name = "btnLoadData";
            btnLoadData.Size = new Size(82, 58);
            btnLoadData.TabIndex = 3;
            btnLoadData.Text = "Load data";
            btnLoadData.UseVisualStyleBackColor = true;
            btnLoadData.Click += btnLoadData_Click;
            // 
            // listViewInfo
            // 
            listViewInfo.Location = new Point(753, 84);
            listViewInfo.Margin = new Padding(3, 2, 3, 2);
            listViewInfo.Name = "listViewInfo";
            listViewInfo.Size = new Size(371, 248);
            listViewInfo.TabIndex = 4;
            listViewInfo.UseCompatibleStateImageBehavior = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(1105, 585);
            Controls.Add(listViewInfo);
            Controls.Add(btnLoadData);
            Controls.Add(labelSearch);
            Controls.Add(txtSearch);
            Controls.Add(tabControl1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Library app";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPageAuthors.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewAuthors).EndInit();
            tabPageBooks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPageAuthors;
        private DataGridView dataGridViewAuthors;
        private TabPage tabPageBooks;
        private Button btnSearch;
        private Button btnDeleteAuthor;
        private Button btnEditAuthor;
        private Button btnAddAuthor;
        private DataGridView dataGridViewBooks;
        private TextBox txtSearch;
        private Button btnSerch;
        private Button btnDeleteBook;
        private Button btnEditBook;
        private Button btnAddBook;
        private Label labelSearch;
        private Button btnLoadData;
        private ListView listViewInfo;
    }
}
