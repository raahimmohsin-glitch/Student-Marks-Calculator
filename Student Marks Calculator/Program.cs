List<string> studentnames = new List<string>();
List<int> studentmarks = new List<int>();
Console.Write("Enter the number of students: ");
int numberofstudents = Convert.ToInt32(Console.ReadLine());
for (int i = 0; i < numberofstudents; i++)
{
    Console.WriteLine("Student " + (i + 1));
    Console.Write("Enter Student Name: ");
    studentnames.Add(Console.ReadLine());
    Console.Write("Enter Student Mark: ");
    studentmarks.Add(Convert.ToInt32(Console.ReadLine()));
}
Console.WriteLine("========= STUDENT REPORT =========");
int totalmarks = 0;
int highestmarks = studentmarks[0];
int lowestmark = studentmarks[0];
for  (int i = 0;i < studentmarks.Count ; i++)
{
    Console.WriteLine(studentnames[i] + " : " + studentmarks[i]);
    totalmarks += studentmarks[i]; 
    if (studentmarks[i] > highestmarks)
    {
        highestmarks = studentmarks[i];
    }
    if (studentmarks[i] < lowestmark)
    {
        lowestmark = studentmarks[i];
    }
}
double avg = totalmarks / studentmarks.Count;
Console.WriteLine("Average Mark: " + avg);
Console.WriteLine("Highest Mark: " + highestmarks);
Console.WriteLine("Lowest Mark: " + lowestmark);
Console.WriteLine("========= PASS / FAIL =========");
for (int i = 0; i < studentmarks.Count;  i++)
{
   if (studentmarks[i] >= 50)
    {
        Console.WriteLine(studentnames[i] + " : Passed");
    }
    else
    {
        Console.WriteLine(studentnames[i] + " : Failed");
    }
}