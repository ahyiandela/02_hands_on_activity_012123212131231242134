using LibraryCatalog.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace LibraryCatalog
{
    public partial class Form1 : Form
    {
        private List<Book> books;

        public Form1()
        {
            InitializeComponent();
            books = new List<Book>();
            books.Add(new Book()); 
            RefreshCatalog();
        }

        private void RefreshCatalog()
        {
            lstBooks.Items.Clear();
            foreach (var book in books)
            {
                lstBooks.Items.Add($"{book.Title} - {book.ISBN}");
            }
        }

      
                private void button2_Click(object sender, EventArgs e)
        {
            {
                txtISBN.Clear();
                txtTitle.Clear();
                txtAuthor.Clear();
                txtYear.Clear();
                txtCopies.Clear();
                txtISBN.Focus();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                if (lstBooks.SelectedIndex >= 0)
                {
                    books.RemoveAt(lstBooks.SelectedIndex);
                    RefreshCatalog();
                    txtDetails.Clear();
                }
            }
        }
          private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                Book selectedBook = books[lstBooks.SelectedIndex];
                txtDetails.Text = selectedBook.GetDetails();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (lstBooks.SelectedIndex >= 0)
            {
                Book selectedBook = books[lstBooks.SelectedIndex];
                if (!selectedBook.BorrowCopy())
                {
                    MessageBox.Show("No copies available.");
                }
                txtDetails.Text = selectedBook.GetDetails();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
            {
                if (lstBooks.SelectedIndex >= 0)
                {
                    Book selectedBook = books[lstBooks.SelectedIndex];
                    selectedBook.ReturnCopy();
                    txtDetails.Text = selectedBook.GetDetails();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                string isbn = txtISBN.Text;
                string title = txtTitle.Text;
                string author = txtAuthor.Text;
                string yearText = txtYear.Text;
                string copiesText = txtCopies.Text;

                if (string.IsNullOrWhiteSpace(isbn) || string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
                {
                    MessageBox.Show("ISBN, Title, and Author are required.");
                    return;
                }

                Book newBook;
                if (string.IsNullOrWhiteSpace(yearText) || string.IsNullOrWhiteSpace(copiesText))
                {
                    newBook = new Book(isbn, title, author);
                }
                else
                {
                    if (!int.TryParse(yearText, out int year) || !int.TryParse(copiesText, out int copies))
                    {
                        MessageBox.Show("Year and Copies must be valid numbers.");
                        return;
                    }
                    newBook = new Book(isbn, title, author, year, copies);
                }

                books.Add(newBook);
                RefreshCatalog();
            }
        }
    }
}
