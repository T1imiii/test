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
    public partial class UserControl2 : UserControl
    {
        public UserControl2()
        {
            InitializeComponent();
        }

        private void UserControl2_Load(object sender, EventArgs e)
        {

        }

        public void SetData(string Code, string Status, string Address, string Date, string DeliveryDate)
        {
            label1.Text = Code;
            label2.Text = Status;
            label3.Text = Address;
            label4.Text = Date;
            label5.Text = DeliveryDate;
        }
    }
}
