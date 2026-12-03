Console.WriteLine("Name: นายณรงค์ชัย สุพร");
Console.WriteLine("Course: Advanced Computer Programming");
Console.WriteLine("Introduction: สวัสดีครับ ผมชื่อ นายณรงค์ชัย สุพร เป็นนักศึกษาที่เรียนในหลักสูตร Advanced Computer Programming ผมมีความสนใจในการพัฒนาโปรแกรมและการเขียนโค้ดด้วยภาษา C# และหวังว่าจะสามารถพัฒนาทักษะของผมให้ดียิ่งขึ้นในอนาคตครับ");
strLine("-", 30);
Console.WriteLine("โปรแกรมแนะนำตัวเอง");
Console.Write("โปรดกรอกชื่อของคุณ: ");
string name = Console.ReadLine() ?? "";
Console.WriteLine("สวัสดีครับ " + name + "!");
strLine("-", 30);
Console.WriteLine("ขอบคุณที่ใช้โปรแกรมแนะนำตัวเองครับ");

//ทดสร้าง function 
void strLine(string strInput, int n)
{
    string strOutput = "";
    for (int i = 0; i < n; i++)
    {
        strOutput += strInput;
    }
    Console.WriteLine(strOutput);
}