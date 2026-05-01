using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LUCIDO_IT201_WM_LABACT1_FINAL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Button selectedButton = null;

        private void Form1_Load(object sender, EventArgs e)
        {
            label_PlateNumber.Text = " ";
            label_VehicleInfo.Text = " ";
            label_Duration.Text = " ";
            label_Slot.Text = " ";
            label_OvertimeFee.Text = " ";

            label_StandardFee.Text = " ";
            label_ServiceCharge.Text = " ";
            label_Total.Text = " ";
        }

        private void Slot_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            textBox_AssignedSlot.Text = btn.Text;
            if (btn.Tag == null)
                btn.Tag = btn.Text;
            selectedButton = btn;
        }

        private void button_RegisterVehicle_Click(object sender, EventArgs e)
        {
            if (textBox_PlateNumber.Text != "" && comboBox_VehicleType.SelectedIndex != -1 && textBox_HoursParked.Text != "" && textBox_AssignedSlot.Text != "")
            {
                if (int.TryParse(textBox_HoursParked.Text, out int hoursParked))
                {
                    Reservation r = new Reservation(
                        textBox_PlateNumber.Text,
                        comboBox_VehicleType.Text,
                        hoursParked,
                        textBox_AssignedSlot.Text
                    );

                    r.CurrentTransaction(
                        label_PlateNumber,
                        label_VehicleInfo,
                        label_Duration,
                        label_Slot,
                        label_StandardFee,
                        label_OvertimeFee,
                        label_ServiceCharge,
                        label_Total
                    );
                    if (selectedButton != null)
                    {
                        selectedButton.FlatStyle = FlatStyle.Flat;
                        selectedButton.UseVisualStyleBackColor = false;

                        selectedButton.BackColor = Color.Red;
                        selectedButton.ForeColor = Color.White;

                        selectedButton.Text = textBox_PlateNumber.Text;

                        selectedButton.Click -= Slot_Click;
                    }
                }
                else                {
                    MessageBox.Show("Invalid hours parked. Please enter a valid number.");
                }
            }
            else
            {
                MessageBox.Show("Please fill in all required fields.");
            }
        }

        private void button_UpdateStatus_Click(object sender, EventArgs e)
        {
            if (selectedButton != null)
            {
                if (selectedButton.Tag != null)
                    selectedButton.Text = selectedButton.Tag.ToString();

                selectedButton.BackColor = Color.Lime;
                selectedButton.ForeColor = SystemColors.ControlText;

                selectedButton.Enabled = true;

                selectedButton.Click += Slot_Click;

                selectedButton = null;

                textBox_AssignedSlot.Clear();

                MessageBox.Show("Slot is now AVAILABLE.");
            }
            else
            {
                MessageBox.Show("Please select a slot to update.");
            }
        }

        private void button_ProcessPayment_Click(object sender, EventArgs e)
        {
            if (comboBox_Discount.SelectedIndex != -1 && textBox_PayAmount.Text != "")
                if (double.TryParse(textBox_PayAmount.Text, out double cash))
                {
                Reservation r = new Reservation(
                    textBox_PlateNumber.Text,
                    comboBox_VehicleType.Text,
                    int.Parse(textBox_HoursParked.Text),
                    textBox_AssignedSlot.Text
                );

                r.ApplyDiscount(comboBox_Discount.Text);

                double change = cash - r.FinalTotal;

                label_Total.Text = r.FinalTotal.ToString("F2");
                textBox_Change.Text = change.ToString("F2");
                }
                else
                {
                    MessageBox.Show("Invalid payment amount.");
                }
            else 
            {                 
                MessageBox.Show("Please fill in all required fields.");
            }
        }

        private void button_GenerateReceipt_Click(object sender, EventArgs e)
        {
            richTextBox_Receipt.Text =
        "========== PARKING RECEIPT ==========\r\n" +
        "Plate Number: " + label_PlateNumber.Text + "\r\n" +
        "Vehicle Type: " + label_VehicleInfo.Text + "\r\n" +
        "Hours Parked: " + label_Duration.Text + "\r\n" +
        "Slot: " + label_Slot.Text + "\r\n" +
        "Overtime Fee: " + label_OvertimeFee.Text + "\r\n" +
        "-------------------------------------------\r\n" +
        "Standard Fee: " + label_StandardFee.Text + "\r\n" +
        "Service Charge: " + label_ServiceCharge.Text + "\r\n" +
        "Total: " + label_Total.Text + "\r\n" +
        "-------------------------------------------\r\n" +
        "Payment: " + textBox_PayAmount.Text + "\r\n" +
        "Change: " + textBox_Change.Text + "\r\n" +
        "-------------------------------------------\r\n" +
        "Thank you!";
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            textBox_PlateNumber.Clear();
            comboBox_VehicleType.SelectedIndex = -1;
            textBox_HoursParked.Clear();
            textBox_AssignedSlot.Clear();
            comboBox_Discount.SelectedIndex = -1;
            textBox_PayAmount.Clear();
            textBox_Change.Clear();
            richTextBox_Receipt.Clear();

            label_PlateNumber.Text = "";
            label_VehicleInfo.Text = "";
            label_Duration.Text = "";
            label_Slot.Text = "";
            label_OvertimeFee.Text = "";
            label_StandardFee.Text = "";
            label_ServiceCharge.Text = "";
            label_Total.Text = "";
        }

       
    }
}



