using System;
using System.Globalization;

namespace ParkingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            const decimal MotorcycleRate = 10m;
            const decimal CarRate = 20m;
            const decimal MediumDiscount = 0.10m;
            const decimal HighDiscount = 0.20m;

            int menuChoice;

            // TODO 1: สร้างเมนูและวนซ้ำ
            do
            {
                Console.WriteLine();
                Console.WriteLine("=== คำนวณค่าจอดรถ ===");
                Console.WriteLine("1. คำนวณค่าจอดรถ");
                Console.WriteLine("0. ออกจากโปรแกรม");
                Console.Write("เลือกเมนู: ");
                string menuInput = Console.ReadLine();

                // TODO 2: ตรวจสอบตัวเลือกและจำนวนรถ
                if (!int.TryParse(menuInput, out menuChoice)
                    || (menuChoice != 0 && menuChoice != 1))
                {
                    Console.WriteLine("ข้อมูลไม่ถูกต้อง กรุณาเลือก 1 หรือ 0");
                    menuChoice = -1;
                }
                else
                {
                    switch (menuChoice)
                    {
                        case 1:
                            int vehicleCount;
                            Console.Write("จำนวนรถ (1-20): ");
                            string vehicleCountInput = Console.ReadLine();
                            bool isVehicleCountValid = int.TryParse(vehicleCountInput, out vehicleCount);

                            while (!isVehicleCountValid || vehicleCount < 1 || vehicleCount > 20)
                            {
                                Console.WriteLine("ข้อมูลไม่ถูกต้อง กรุณาระบุจำนวนรถตั้งแต่ 1 ถึง 20 คัน");
                                Console.Write("จำนวนรถ (1-20): ");
                                vehicleCountInput = Console.ReadLine();
                                isVehicleCountValid = int.TryParse(vehicleCountInput, out vehicleCount);
                            }

                            // TODO 3: วนรับประเภทรถและชั่วโมง
                            decimal totalRevenue = 0m;
                            int motorcycleCount = 0;
                            int carCount = 0;

                            for (int vehicleNumber = 1; vehicleNumber <= vehicleCount; vehicleNumber++)
                            {
                                int vehicleType;
                                Console.Write($"รถคันที่ {vehicleNumber} ประเภท (1=จักรยานยนต์, 2=รถยนต์): ");
                                string vehicleTypeInput = Console.ReadLine();
                                bool isVehicleTypeValid = int.TryParse(vehicleTypeInput, out vehicleType);

                                while (!isVehicleTypeValid || (vehicleType != 1 && vehicleType != 2))
                                {
                                    Console.WriteLine("ข้อมูลไม่ถูกต้อง กรุณาเลือกประเภทรถ 1 หรือ 2");
                                    Console.Write($"รถคันที่ {vehicleNumber} ประเภท (1=จักรยานยนต์, 2=รถยนต์): ");
                                    vehicleTypeInput = Console.ReadLine();
                                    isVehicleTypeValid = int.TryParse(vehicleTypeInput, out vehicleType);
                                }

                                int parkingHours;
                                Console.Write("จำนวนชั่วโมงที่จอด (1-24): ");
                                string parkingHoursInput = Console.ReadLine();
                                bool areParkingHoursValid = int.TryParse(parkingHoursInput, out parkingHours);

                                while (!areParkingHoursValid || parkingHours < 1 || parkingHours > 24)
                                {
                                    Console.WriteLine("ข้อมูลไม่ถูกต้อง กรุณาระบุชั่วโมงตั้งแต่ 1 ถึง 24");
                                    Console.Write("จำนวนชั่วโมงที่จอด (1-24): ");
                                    parkingHoursInput = Console.ReadLine();
                                    areParkingHoursValid = int.TryParse(parkingHoursInput, out parkingHours);
                                }

                                // TODO 4: เลือกอัตราและส่วนลด
                                decimal hourlyRate;
                                switch (vehicleType)
                                {
                                    case 1:
                                        hourlyRate = MotorcycleRate;
                                        break;
                                    case 2:
                                        hourlyRate = CarRate;
                                        break;
                                    default:
                                        hourlyRate = 0m;
                                        break;
                                }

                                decimal discountRate;
                                if (parkingHours >= 10)
                                {
                                    discountRate = HighDiscount;
                                }
                                else if (parkingHours >= 5)
                                {
                                    discountRate = MediumDiscount;
                                }
                                else
                                {
                                    discountRate = 0m;
                                }

                                // TODO 5: คำนวณและสะสมผลรายคัน
                                decimal feeBeforeDiscount = parkingHours * hourlyRate;
                                decimal discount = feeBeforeDiscount * discountRate;
                                decimal parkingFee = feeBeforeDiscount - discount;
                                totalRevenue += parkingFee;

                                if (vehicleType == 1)
                                {
                                    motorcycleCount++;
                                }
                                else if (vehicleType == 2)
                                {
                                    carCount++;
                                }
                                else
                                {
                                    Console.WriteLine("ไม่สามารถระบุประเภทรถได้");
                                }

                                Console.WriteLine($"ค่าจอดรถ: {parkingFee:N2} บาท");
                            }

                            // TODO 6: แสดงรายงานและกลับสู่เมนู
                            Console.WriteLine();
                            Console.WriteLine("=== สรุปค่าจอดรถรอบนี้ ===");
                            Console.WriteLine($"จำนวนรถทั้งหมด: {vehicleCount}");
                            Console.WriteLine($"รถจักรยานยนต์: {motorcycleCount}");
                            Console.WriteLine($"รถยนต์: {carCount}");
                            Console.WriteLine($"รายได้รวม: {totalRevenue:N2} บาท");
                            break;

                        case 0:
                            Console.WriteLine("ลาก่อน");
                            break;
                    }
                }
            }
            while (menuChoice != 0);
        }
    }
}
