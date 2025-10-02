using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza____Poject_Requirments
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void UpdateSize()
        {
            UpdateTotalPrice();

            if (rdSizeSmall.Checked)
            {
                label7.Text = "samll";
                return;
            }
            if (rdSizeMed.Checked)
            {
                label7.Text = "medium";
                return;

            }
            if (rdSizeLarg.Checked)
            {
                label7.Text = "Larg";
                return;
            }

        }
        void UpdateWhereEat() 
        {
            if (rdEatIn.Checked)
            {
                rdEatIn.Text = "Eat In";
                return ;
            }
            if (rdEatOut.Checked)
            {
                rdEatOut.Text = "eat ut";
            }

        }
        void UpdateOrderSummary()
        {
        UpdateSize();
            UpdateCrust();  
            UpdateToppings();
            UpdateWhereEat();
            UpdateTotalPrice();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

       


        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("confierm Order ", "confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order  is  Succssfully ", "Success", MessageBoxButtons.OK,MessageBoxIcon.Information);
                
                btnOrderPizza.Enabled = false;
                gBx1.Enabled = false;
                Gbx2.Enabled = false;
                GBx3.Enabled = false;
                Gbx4.Enabled = false;
                gbx5.Enabled = false;

            }
            else

                MessageBox.Show("Update your order", "Update",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


        }



        private void label7_Click(object sender, EventArgs e)
        {
            rdSizeSmall.Checked = label1.Enabled;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            UpDateSize();

            //UpdateSize();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            UpDateSize();
            //UpdateSize();

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            UpDateSize();

            UpdateSize();

        }

        void UpDateSize() 
        {
            UpdateTotalPrice();
            if (rdSizeSmall.Checked)
         
                rdSizeSmall.Text = " Small";
                return;


            if (rdSizeMed.Checked)

            
                rdSizeMed.Text = " Medium";
                return;
           

                if (rdSizeLarg.Checked)
                
                    rdSizeLarg.Text = "larg";

                    return;

            


            }
        
        void UpdateToppings()
        {
            UpdateTotalPrice(); 
            string sToppings = " ";
            if (TopoingXtra.Checked)
            {
                sToppings += ", extra chees";
            }
            if (ToopGrep.Checked)
            {
                sToppings += ",Green prpeer";
            }
            if (ToppingMusr.Checked)
            {
                sToppings += ",Mushroom";
            }
            if (TopTomet.Checked)
            {
                sToppings += ",tometom";
            }
            if (ToppOLives.Checked)
            {
                sToppings += ",Olives";
            }
            if (TooOnine.Checked)
            {
                sToppings += ",Onine";
            }
            if (sToppings == "")
                sToppings += "No Toppings";

            if (sToppings =="") 
            {
                sToppings = sToppings.Substring(1, sToppings.Length - 1);
            }
            LpTopping.Text = sToppings;

        }

        void UpdateCrust()
        {
            UpdateTotalPrice();
            if (rdCrustThnk.Checked)
            {
                lbCrust.Text = " ,think Crust";
                return;

            }

            if (rdCrustTin.Checked)
            {
                lbCrust.Text = ",thin Crust";
                return;


             }
        }
            

            float GetSelectedSizePrice()
            {
                if (rdSizeSmall.Checked)

                    return Convert.ToSingle(rdSizeSmall.Tag);

                else if (rdSizeMed.Checked)

                    return Convert.ToSingle(rdSizeMed.Tag);
                else
                    return Convert.ToSingle(rdSizeLarg.Tag);

            }
            float CalculatedToopingPrice()
            {
                float ToopingPrice = 0;
                if (TopoingXtra.Checked)
                {
                    ToopingPrice += Convert.ToSingle(TopoingXtra.Tag);

                }
                if (ToppingMusr.Checked)
                {
                    ToopingPrice += Convert.ToSingle(ToppingMusr.Tag);
                }
                if (TopTomet.Checked)
                {
                    ToopingPrice += Convert.ToSingle(TopTomet.Tag);
                }
                if (ToppOLives.Checked)
                {
                    ToopingPrice += Convert.ToSingle(ToppOLives.Tag);
                }
                if (ToopGrep.Checked)
                {
                    ToopingPrice += Convert.ToSingle(ToopGrep.Tag);
                }
                if (TooOnine.Checked)
                {
                    ToopingPrice += Convert.ToSingle(TooOnine.Tag);
                }
                return ToopingPrice;

            }
            float GetCurst()
            {
                float Cuonter = 0;
                if (rdCrustTin.Checked)
                {
                    Cuonter += Convert.ToInt32(rdCrustTin.Tag);
                }
                if (rdCrustThnk.Checked)
                {
                    Cuonter += Convert.ToSingle(rdCrustThnk.Tag);
                }
                return Cuonter;
            }
            float CalculateTotalPrice()
            {


            return (GetCurst() + GetSelectedSizePrice() + CalculatedToopingPrice())
            *(float)numericUpDown1.Value;

        }
            void UpdateTotalPrice()
            {

            //LpTotalPrice.Text = "$" + CalculateTotalPrice().ToString();
            // احسب السعر
            float totalPrice = CalculateTotalPrice();

            // عيّن النص مع تنسيق العملة
   
            LpTotalPrice.Text = totalPrice.ToString("C2", CultureInfo.GetCultureInfo("en-US"));




        }



        private void checkBox14_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

      
        void ResetForm()
        {
        
            gBx1.Enabled = true;
            Gbx2.Enabled = true;
            GBx3.Enabled = true;
            gbx5.Enabled = true;
            Gbx4.Enabled = true;
            //alsize
            rdSizeMed.Checked = true;

            TopoingXtra.Checked=false;
            ToppingMusr.Checked=false;
            ToppOLives.Checked=false;
            TopTomet.Checked=false;
            TooOnine.Checked=false;
            ToopGrep.Checked=false;
            LblTotalPrice.Enabled = true;
            rdCrustTin.Checked = true;
            rdEatIn.Checked = true; 
            btnOrderPizza.Enabled = true;
            numericUpDown1.Value = 0;

        }

        private void LpTopping_Click(object sender, EventArgs e)
        {

        }

        private void TopoingXtra_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void ToppingMusr_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void TopTomet_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void ToopGrep_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void TooOnine_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void rdCrustTin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rdCrustThnk_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lbCrust_Click(object sender, EventArgs e)
        {
            UpdateCrust();

        }

        private void rdEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereEat();
        }

        private void rdEatOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereEat();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ResetForm();

        }

        private void Form1_Enter(object sender, EventArgs e)
        {

        }

        private void lbCrust_Paint(object sender, PaintEventArgs e)
        {

        }
        float CalculateOrder() 
        {
            if (numericUpDown1.Value != 0)
            
                return (float)numericUpDown1.Value;
            
            else numericUpDown1.Value = 1;
            
                return (float)numericUpDown1.Value;
            

        }
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
            label9.Text=numericUpDown1.Value.ToString();

        }

        private void label9_Click(object sender, EventArgs e)
        {
        }
    }
}
