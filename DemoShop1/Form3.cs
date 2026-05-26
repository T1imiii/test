using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoShop1
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "obuvShop1DataSet.Products". При необходимости она может быть перемещена или удалена.
            this.productsTableAdapter.Fill(this.obuvShop1DataSet.Products);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "obuvShop1DataSet.Orders". При необходимости она может быть перемещена или удалена.
            this.ordersTableAdapter.Fill(this.obuvShop1DataSet.Orders);

        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            productsBindingSource.EndEdit();

            DataRowView rowView = productsBindingSource.Current as DataRowView;
            if (rowView == null)
            {
                MessageBox.Show("Нет доступной записи для добавления.", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(rowView["Name"].ToString()))
            {
                MessageBox.Show("Введите наименование товара.", "Ошибка");
                return;
            }

            try
            {
                using (var productAdapter = new DemoShop1.ObuvShop1DataSetTableAdapters.ProductsTableAdapter())
                {
                    var InsertedTable = productAdapter.InsertProducts(
                        Name: nameTextBox.Text.Trim(),
                        Art: artTextBox.Text.Trim(),
                        Unit: unitTextBox.Text.Trim(),
                        Price: numericUpDown1.Value,
                        Supplier: supplierTextBox.Text.Trim(),
                        Manufacturer: manufacturerTextBox.Text.Trim(),
                        Category: categoryTextBox.Text.Trim(),
                        Discount: numericUpDown2.Value,
                        Amount: numericUpDown3.Value,
                        Description: descriptionTextBox.Text.Trim(),
                        Photo: photoTextBox.Text.Trim()
                    );

                    if (InsertedTable != null)
                    {
                        productsBindingSource.RemoveCurrent();

                        MessageBox.Show("Товар успешно добавлен.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                ;
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении товара: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            productsBindingSource.AddNew();
        }
    }
}
