using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RAMOS_BSIT201NS_LABACT1_FINALS
{
    public partial class Form1 : Form
    {
        double total = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string vehicle = cmbVehicleType.Text;
            string slot = txtAssignedSlot.Text;
            string plate = txtPlateNumber.Text;
            string discount = cbDiscount.Text;

            int.TryParse(txtHours.Text, out int hours);

            double rate = 0;
            if (vehicle == "Car") { rate = 50; }
            else if (vehicle == "Motorcycle") { rate = 30; }
            else if (vehicle == "Van") { rate = 70; }

            double standardFee = rate * hours;
            double serviceCharge = 20;
            double overtimeFee = 0;

            if (hours > 8)
            {
                overtimeFee = rate;
            }

            total = standardFee + serviceCharge + overtimeFee;

            if (discount == "Senior Citizen") { total = total * 0.80; } 
            else if (discount == "Employee") { total = total * 0.90; }

            lblPlateNumber.Text = plate;
            lblVehicleinfo.Text = vehicle;
            lblDuration.Text = hours.ToString() + " Hours";
            lblDisplaySlot.Text = slot;

            lblStandardFee.Text = "P" + standardFee.ToString();
            lblServiceCharge.Text = "P" + serviceCharge.ToString();
            lblOvertimeFee.Text = "P" + overtimeFee.ToString();
            lblTotal.Text = "P" + total.ToString();
            lblStandardFee.Text = "P" + standardFee.ToString("N2");
            lblServiceCharge.Text = "P" + serviceCharge.ToString("N2");
            lblTotal.Text = "P" + total.ToString("N2");
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            {
                lblPlateNumber.Text = txtPlateNumber.Text;
                lblVehicleinfo.Text = cmbVehicleType.Text;
                lblDuration.Text = txtHours.Text + " Hours";
                lblDisplaySlot.Text = txtAssignedSlot.Text;
            } 
                string slot = txtAssignedSlot.Text;

            if (slot == "A1")
            {
                btnA1.BackColor = Color.Red;
                btnA1.Text = txtPlateNumber.Text;
            }
            else if (slot == "A2")
            {
                btnA2.BackColor = Color.Red;
                btnA2.Text = txtPlateNumber.Text;
            }
            else if (slot == "A3")
            {
                btnA3.BackColor = Color.Red;
                btnA3.Text = txtPlateNumber.Text;
            }
            else if (slot == "A4")
            {
                btnA4.BackColor = Color.Red;
                btnA4.Text = txtPlateNumber.Text;
            }
            else if (slot == "A5")
            {
                btnA5.BackColor = Color.Red;
                btnA5.Text = txtPlateNumber.Text;
            }
            else if (slot == "B1")
            {
                btnB1.BackColor = Color.Red;
                btnB1.Text = txtPlateNumber.Text;
            }
            else if (slot == "C1")
            {
                btnC1.BackColor = Color.Red;
                btnC1.Text = txtPlateNumber.Text;
            }
            else if (slot == "C2")
            {
                btnC2.BackColor = Color.Red;
                btnC2.Text = txtPlateNumber.Text;
            }
            else if (slot == "C3")
            {
                btnC3.BackColor = Color.Red;
                btnC3.Text = txtPlateNumber.Text;
            }
            else if (slot == "C4")
            {
                btnC4.BackColor = Color.Red;
                btnC4.Text = txtPlateNumber.Text;
            }
            else if (slot == "C5")
            {
                btnC5.BackColor = Color.Red;
                btnC5.Text = txtPlateNumber.Text;
            }
            else if (slot == "D1")
            {
                btnD1.BackColor = Color.Red;
                btnD1.Text = txtPlateNumber.Text;
            }
            else if (slot == "D2")
            {
                btnD2.BackColor = Color.Red;
                btnD2.Text = txtPlateNumber.Text;
            }
            else if (slot == "D3")
            {
                btnD3.BackColor = Color.Red;
                btnD3.Text = txtPlateNumber.Text;
            }
            else if (slot == "D4")
            {
                btnD4.BackColor = Color.Red;
                btnD4.Text = txtPlateNumber.Text;
            }
            else if (slot == "D5")
            {
                btnD5.BackColor = Color.Red;
                btnD5.Text = txtPlateNumber.Text;
            }
            else if (slot == "E1")
            {
                btnE1.BackColor = Color.Red;
                btnE1.Text = txtPlateNumber.Text;
            }
            else if (slot == "E2")
            {
                btnE2.BackColor = Color.Red;
                btnE2.Text = txtPlateNumber.Text;
            }
            else if (slot == "E3")
            {
                btnE3.BackColor = Color.Red;
                btnE3.Text = txtPlateNumber.Text;
            }
            else if (slot == "E4")
            {
                btnE4.BackColor = Color.Red;
                btnE4.Text = txtPlateNumber.Text;
            }
            else if (slot == "E5")
            {
                btnE5.BackColor = Color.Red;
                btnE5.Text = txtPlateNumber.Text;
            }
            else if (slot == "F1")
            {
                btnF1.BackColor = Color.Red;
                btnF1.Text = txtPlateNumber.Text;
            }
            else if (slot == "F2")
            {
                btnF2.BackColor = Color.Red;
                btnF2.Text = txtPlateNumber.Text;
            }
            else if (slot == "F3")
            {
                btnF3.BackColor = Color.Red;
                btnF3.Text = txtPlateNumber.Text;
            }
            else if (slot == "F4")
            {
                btnF4.BackColor = Color.Red;
                btnF4.Text = txtPlateNumber.Text;
            }
            else if (slot == "F5")
            {
                btnF5.BackColor = Color.Red;
                btnF5.Text = txtPlateNumber.Text;
            }
            else if (slot == "G1")
            {
                btnG1.BackColor = Color.Red;
                btnG1.Text = txtPlateNumber.Text;
            }
            else if (slot == "G2")
            {
                btnG2.BackColor = Color.Red;
                btnG2.Text = txtPlateNumber.Text;
            }
            else if (slot == "G3")
            {
                btnG3.BackColor = Color.Red;
                btnG3.Text = txtPlateNumber.Text;
            }
            else if (slot == "G4")
            {
                btnG4.BackColor = Color.Red;
                btnG4.Text = txtPlateNumber.Text;
            }
            else if (slot == "G5")
            {
                btnG5.BackColor = Color.Red;
                btnG5.Text = txtPlateNumber.Text;
            }
            else
            {
                MessageBox.Show("Invalid Slot! Please enter a slot from A1 to G5.");
            }
        }

        private void btnGenerateReceipts_Click(object sender, EventArgs e)
        {
            rtbReceipt.Clear();
            
            rtbReceipt.AppendText("      SMART PARKING SYSTEM      \n");
            rtbReceipt.AppendText("          ENTRY TICKET          \n");
            rtbReceipt.AppendText("--------------------------------\n");

            
            rtbReceipt.AppendText($"PLATE NO: {txtPlateNumber.Text}\n");
            rtbReceipt.AppendText($"VEHICLE:  {cmbVehicleType.Text}\n");
            rtbReceipt.AppendText($"SLOT:     {txtAssignedSlot.Text}\n");
            rtbReceipt.AppendText("--------------------------------\n");

            
            rtbReceipt.AppendText($"TOTAL AMOUNT: {lblTotal.Text}\n");
            rtbReceipt.AppendText($"CASH PAID:    P{txtPayAmount.Text}\n");
            rtbReceipt.AppendText($"CHANGE:       {lblChange.Text}\n");
            rtbReceipt.AppendText("--------------------------------\n");

            
            rtbReceipt.AppendText("         DRIVE SAFELY!          \n");
        }
        private void button38_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPayAmount.Text, out double payAmount))
            {
                double change = payAmount - total;
                lblChange.Text = "P" + change.ToString("N2");
            }
        }

        private void button39_Click(object sender, EventArgs e)
        {
            txtPlateNumber.Clear();
            txtHours.Clear();
            txtAssignedSlot.Clear();
            cmbVehicleType.SelectedIndex = -1; // Deselects the item
            cbDiscount.SelectedIndex = -1;

            // --- 2. Clear Transaction Info (image_b0bd05.png) ---
            lblPlateNumber.Text = "";
            lblVehicleinfo.Text = "";
            lblDuration.Text = "";
            lblDisplaySlot.Text = "";

            // --- 3. Reset Fee Calculation (image_a648bb.png) ---
            lblStandardFee.Text = "P0.00";
            lblServiceCharge.Text = "P0.00";
            lblOvertimeFee.Text = "P0.00";
            lblTotal.Text = "P0.00";

            // --- 4. Clear Payment & Receipt (image_a5e320.png) ---
            txtPayAmount.Clear();
            lblChange.Text = "0";
             // Assuming your receipt is a RichTextBox

            // Reset your global total variable if you are using one
            total = 0;
        }
    }
}
