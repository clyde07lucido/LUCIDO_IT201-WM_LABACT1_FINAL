using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace LUCIDO_IT201_WM_LABACT1_FINAL
{
    public class Reservation
    {
        public string PlateNumber;
        public string VehicleType;
        public int HoursParked;
        public string AssignedSlot;
        public double OvertimeFee;

        public double StandardFee;
        public double ServiceCharge = 20;
        public double Total;

        public double DiscountAmount;
        public double FinalTotal;

        public Reservation(string plateNumber, string vehicleType, int hoursParked, string assignedSlot)
        {
            PlateNumber = plateNumber;
            VehicleType = vehicleType;
            HoursParked = hoursParked;
            AssignedSlot = assignedSlot;

            CalculateFees();
        }

        private void CalculateFees()
        {
            double rate = 0;

            switch (VehicleType)
            {
                case "Car":
                    rate = 50;
                    break;
                case "Motorcycle":
                    rate = 30;
                    break;
                case "Van":
                    rate = 70;
                    break;
            }

            if (HoursParked <= 8)
            {
                StandardFee = HoursParked * rate;
                OvertimeFee = 0;
            }
            else
            {
                StandardFee = 8 * rate;
                int overtimeHours = HoursParked - 8;
                OvertimeFee = overtimeHours * (rate * 1.25);
            }

            Total = StandardFee + OvertimeFee + ServiceCharge;
        }

        public void ApplyDiscount(string discountType)
        {
            double discountRate = 0;

            switch (discountType)
            {
                case "Senior Citizen":
                    discountRate = 0.20;
                    break;
                case "Employee":
                    discountRate = 0.10;
                    break;
                default:
                    discountRate = 0;
                    break;
            }

            DiscountAmount = Total * discountRate;
            FinalTotal = Total - DiscountAmount;
        }

        public void CurrentTransaction(
            System.Windows.Forms.Label plateNumber,
            System.Windows.Forms.Label vehicleType,
            System.Windows.Forms.Label hoursParked,
            System.Windows.Forms.Label assignedSlot,
            System.Windows.Forms.Label  standardFee,
            System.Windows.Forms.Label overtimeFee,
            System.Windows.Forms.Label serviceCharge,
            System.Windows.Forms.Label total)
        {
            plateNumber.Text = PlateNumber;
            vehicleType.Text = VehicleType;
            hoursParked.Text = HoursParked.ToString();
            assignedSlot.Text = AssignedSlot;

            standardFee.Text = StandardFee.ToString("F2");
            overtimeFee.Text = OvertimeFee.ToString("F2");
            serviceCharge.Text = ServiceCharge.ToString("F2");
            total.Text = Total.ToString("F2");
        }
    }
}
