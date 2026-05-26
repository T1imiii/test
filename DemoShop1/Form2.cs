using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoShop1
{
    public partial class Form2 : Form
    {
        public string UserRole { get; private set; }
        private ObuvShop1DataSet.ProductsDataTable AllProducts;

        private Form1 ParentForm;
        private bool IsGoingBack = false;

        public Form2(string Surname, string Name, string Lastname, string Role, Form1 ParentForm)
        {
            InitializeComponent();
            this.ParentForm = ParentForm;
            UserRole = Role;
            label1.Text = $"Привествуем, {Surname} {Name} {Lastname}!";

            textBox1.TextChanged += (s, e) => ApplyFilters();
            comboBox1.SelectedIndexChanged += (s, e) => ApplyFilters();
            radioButton1.CheckedChanged += (s, e) => ApplyFilters();
            radioButton2.CheckedChanged += (s, e) => ApplyFilters();

            if(UserRole != "Менеджер" && UserRole != "Администратор")
            {
                panel1.Visible = false;
                button3.Visible = false;
            }

            if (UserRole != "Администратор")
            {
                button2.Visible = false;
            }

            this.FormClosed += (s, e) =>
            {
                if (!IsGoingBack)
                {
                    Application.Exit();
                }
            };
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
            LoadProducts();
            ApplyFilters();
            radioButton1.Checked = true;
        }

        private void LoadSuppliers()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Все поставщики");
            using (var Adapter = new DemoShop1.ObuvShop1DataSetTableAdapters.ProductsTableAdapter())
            {
                var Suppliers = Adapter.GetData()
                    .Select(r => r.Supplier)
                    .Distinct();
                foreach (var Supplier in Suppliers)
                {
                    if (!string.IsNullOrEmpty(Supplier))
                        comboBox1.Items.Add(Supplier);
                }
            }
            comboBox1.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            try
            {
                using (var Adapter = new DemoShop1.ObuvShop1DataSetTableAdapters.ProductsTableAdapter())
                {
                    AllProducts = Adapter.GetData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilters()
        {
            if(AllProducts == null) { return; }

            DataView Dv = new DataView(AllProducts);
            string Filters = "";

            //фильтр поставщика
            if (comboBox1.SelectedIndex > 0)
            {
                string SelectedSupplier = comboBox1.SelectedItem.ToString();
                Filters += $"Supplier = '{SelectedSupplier.Replace("'", "''")}'";
            }

            //Поисковая строка
            string SearchText = textBox1.Text.Trim();
            if (!string.IsNullOrEmpty(SearchText))
            {
                string EscapedSearch = SearchText.Replace("'", "''");
                string SearchFilter =
                    $"(Category LIKE '%{EscapedSearch}%' OR" +
                    $"Name LIKE '%{EscapedSearch}%' OR" +
                    $"Description LIKE '%{EscapedSearch}%' OR" +
                    $"Manufacturer LIKE '%{EscapedSearch}%' OR" +
                    $"Supplier LIKE '%{EscapedSearch}%')";
                Filters = string.IsNullOrEmpty(Filters) ? SearchFilter : $"{Filters} AND {SearchFilter}";
            }

            Dv.RowFilter = Filters;

            //Сортировка
            if (radioButton1.Checked)
                Dv.Sort = "Amount ASC";
            else if (radioButton2.Checked)
                Dv.Sort = "Amount DESC";

            //Перестроение панели карточек
            flowLayoutPanel1.Controls.Clear();
            string AppPath = Application.StartupPath;
            string PicturesFolder = Path.Combine(AppPath, "Pictures");

            foreach(DataRowView RowView in Dv)
            {
                var Row = (ObuvShop1DataSet.ProductsRow)RowView.Row;

                //Загрузка изображения
                Image ProductImage = null;
                if (!Row.IsPhotoNull())
                {
                    string ImageFileName = Row.Photo.Trim();
                    if (!string.IsNullOrEmpty(ImageFileName))
                    {
                        string FullPath = Path.Combine(PicturesFolder, ImageFileName);
                        if(File.Exists(FullPath))
                        {
                            ProductImage = Image.FromFile(FullPath);
                        }
                    }
                }

                //Создание карточки
                var Card = new UserControl1();
                Card.SetData(
                    Category: Row.Category,
                    Name: Row.Name,
                    Description: Row.Description,
                    Manufacturer: Row.Manufacturer,
                    Supplier: Row.Supplier,
                    Price: Row.Price,
                    Unit: Row.Unit,
                    Count: Row.Amount,
                    Discount: Row.Discount,
                    Photo: ProductImage
                );
                flowLayoutPanel1.Controls.Add( Card );
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            IsGoingBack = true;
            this.Close();
            ParentForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();

            try
            {
                using (var Adapter = new DemoShop1.ObuvShop1DataSetTableAdapters.OrdersTableAdapter())
                {
                    var OrdersTable = Adapter.GetOrders();

                    foreach (var Row in OrdersTable)
                    {
                        var Card = new UserControl2();
                        Card.SetData(
                            Code: Row.Code,
                            Status: Row.Status,
                            Address: Row["Address"].ToString(),
                            Date: Row.DateOrder.ToString(),
                            DeliveryDate: Row.DateDelivery.ToString()
                        );
                        flowLayoutPanel1.Controls.Add(Card);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения заказов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();

            ApplyFilters();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
        }
    }
}
