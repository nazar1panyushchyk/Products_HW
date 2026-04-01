using Products_HW;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Products_HW
{
    public partial class Form1 : Form
    {
        List<Product> products = new List<Product>();

        public Form1()
        {
            InitializeComponent();
            rbFruit.Checked = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Product product = new Product();

            product.Name = txtName.Text;
            product.ImagePath = txtImage.Text;
            product.Price = txtPrice.Text;
            product.Calories = txtCalories.Text;
            product.ExpireDate = dateTimePicker1.Value.ToString();

            if (rbFruit.Checked)
                product.Type = "Fruit";
            else
                product.Type = "Vegetables";

            products.Add(product);

            ProductCard card = new ProductCard();
            card.SetData(product);

            card.DeleteClick += Card_DeleteClick;

            flowLayoutPanel1.Controls.Add(card);

            ClearFields();
        }

        private void Card_DeleteClick(object sender, EventArgs e)
        {
            ProductCard card = (ProductCard)sender;
            flowLayoutPanel1.Controls.Remove(card);
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtImage.Text = "";
            txtPrice.Text = "";
            txtCalories.Text = "";
            rbFruit.Checked = true;
            dateTimePicker1.Value = DateTime.Now;
        }

    }
}