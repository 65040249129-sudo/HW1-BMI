using System;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ประกาศตัวแปร: weight (น้ำหนัก), height_cm (ส่วนสูงหน่วยซม.), height_m (ส่วนสูงหน่วยเมตร), bmi, และตัวแปรสำหรับรับค่า input
            double weight = 0, height_cm = 0, height_m, bmi;
            string interpretation = "", input;

            // --- ใช้ Console.WriteLine เพื่อแสดงข้อความเริ่มต้น ---
            Console.WriteLine("--- Body Mass Index (BMI) Calculator ---");

            // --- 1. รับค่าน้ำหนัก (กิโลกรัม) พร้อมตรวจสอบความถูกต้อง ---
            // ใช้คำสั่ง while loop เพื่อวนซ้ำจนกว่าจะได้ค่าที่ถูกต้อง (มากกว่า 0)
            while (weight <= 0)
            {
                // ใช้ Console.Write เพื่อแสดงคำถาม
                Console.Write("Enter your weight in kilograms (e.g., 70.5): ");
                // ใช้ Console.ReadLine() เพื่อรับค่า input จากผู้ใช้
                input = Console.ReadLine();

                // ใช้ double.TryParse เพื่อพยายามแปลงค่า input เป็นตัวเลขทศนิยม
                // out weight คือ ถ้าสำเร็จ ให้เก็บค่าไว้ในตัวแปร weight
                if (!double.TryParse(input, out weight) || weight <= 0)
                {
                    Console.Write("Invalid input! ");
                    weight = 0; // ถ้าผิด ให้ตั้งค่าเป็น 0 เพื่อวนลูปซ้ำ
                }
            }

            // --- 2. รับค่าส่วนสูง (เซนติเมตร) พร้อมตรวจสอบความถูกต้อง ---
            // ใช้คำสั่ง while loop เพื่อวนซ้ำจนกว่าจะได้ค่าที่ถูกต้อง (มากกว่า 0)
            while (height_cm <= 0)
            {
                Console.Write("Enter your height in centimeters (e.g., 170): ");
                input = Console.ReadLine();

                // ใช้ double.TryParse เพื่อตรวจสอบและรับค่าส่วนสูง
                if (!double.TryParse(input, out height_cm) || height_cm <= 0)
                {
                    Console.Write("Invalid input! ");
                    height_cm = 0; // ถ้าผิด ให้ตั้งค่าเป็น 0 เพื่อวนลูปซ้ำ
                }
            }

            // --- 3. คำนวณ BMI และกำหนดคำแปล (Interpretation) ---

            // แปลงส่วนสูงจากเซนติเมตรเป็นเมตร (สำคัญ: ต้องหาร 100 เพื่อให้ BMI ถูกต้องตามสูตร)
            height_m = height_cm / 100.0;

            // สูตร BMI: น้ำหนัก (kg) / (ส่วนสูง (m) * ส่วนสูง (m))
            bmi = weight / (height_m * height_m);

            // ใช้คำสั่ง if, else if, else เพื่อตรวจสอบค่า BMI และกำหนดคำแปลตามเกณฑ์
            if (bmi < 18.5)
            {
                interpretation = "Underweight"; // ผอม/น้ำหนักต่ำกว่าเกณฑ์
            }
            else if (bmi < 25.0)
            {
                interpretation = "Normal weight"; // น้ำหนักปกติ
            }
            else if (bmi < 30.0)
            {
                interpretation = "Overweight"; // น้ำหนักเกิน
            }
            else // กรณีที่ BMI >= 30.0
            {
                interpretation = "Obesity"; // อ้วน
            }

            // --- 4. แสดงผลลัพธ์ ---
            Console.WriteLine("\n--- BMI Calculation Result ---");
            // แสดงค่า BMI โดยใช้ String Interpolation ($"...") และ :F2 เพื่อจัดรูปแบบเป็นทศนิยม 2 ตำแหน่ง
            Console.WriteLine($"Your BMI is: {bmi:F2}");
            Console.WriteLine($"Interpretation: {interpretation}");
            Console.WriteLine("------------------------------");

            // ใช้ Console.ReadKey() เพื่อหยุดโปรแกรมชั่วคราวและรอให้ผู้ใช้กดปุ่มใดๆ ก่อนปิด
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}