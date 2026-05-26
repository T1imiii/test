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
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }

        public void SetData(string Category, string Name, string Description,
                            string Manufacturer, string Supplier, decimal Price,
                            string Unit, decimal Count, decimal Discount, Image Photo = null)
        {
            label1.Text = Category + " | " + Name;
            label2.Text = "Описание товара: \n" + Description;
            label3.Text = "Производитель: " + Manufacturer;
            label4.Text = "Поставщик: " + Supplier;
            label5.Text = "Единица измерения: " + Unit;
            label6.Text = "Количество на складе: " + Count;
            label8.Text = "Скидка: " + Discount + "%";

            if(Discount > 0)
            {
                label7.Visible = true;
                label7.Text = $"{Price:F2} P";
                label7.Font = new Font(label7.Font, FontStyle.Strikeout);
                label7.ForeColor = Color.Red;

                decimal FinalPrice = Price * (100 - Discount) / 100;
                label9.Text = $"{FinalPrice:F2} P";
                label9.ForeColor = Color.Black;
            }
            else
            {
                label7.Visible = false;
                label9.Text = $"{Price:F2} P";
                label9.ForeColor = Color.Black;
            }

            if(Photo != null)
            {
                pictureBox1.Image = Photo;
            }

            if(Count == 0)
            {
                this.BackColor = Color.LightBlue;
            }
            else if (Discount > 15)
            {
                this.BackColor = Color.MediumSpringGreen;
            }
            else
            {
                this.BackColor = SystemColors.Control;
            }
        }
    }
}
