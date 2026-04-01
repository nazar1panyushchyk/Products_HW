using Products_HW;
using System;
using System.Data;
using System.Windows.Forms;

namespace Products_HW
{
    public partial class ProductCard : UserControl
    {
        public event EventHandler DeleteClick;

        public ProductCard()
        {
            InitializeComponent();
        }

        public void SetData(Product product)
        {
            lblName.Text = product.Name;
            lblPrice.Text = product.Price;
            lblType.Text = product.Type;
            lblCalories.Text = product.Calories;
            lblExpire.Text = product.ExpireDate;

            try
            {
                if (product.ImagePath != "")
                {
                    pictureBox1.Load(product.ImagePath);
                }
                else
                {
                    pictureBox1.Image = null;
                }
            }
            catch
            {
                pictureBox1.Image = null;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (DeleteClick != null)
                DeleteClick(this, EventArgs.Empty);
        }
    }
}