using System;

namespace Assignment_1
{
	class Program
	{
		static Student CreateStudent(string id, StudentType type, string firstName, string lastName)
		{
			if (id == null) id = "0";
			if (firstName == null) firstName = "Unknown";
			if (lastName == null) lastName = "";

			Student student = new Student();
			student.id = int.Parse(id);
			student.type = type;
			student.firstName = firstName;
			student.lastName = lastName;

			return student;
		}

		static void OutputStudent(Student student)
		{
			Console.WriteLine($"Student: {student.id:D3} {student.firstName} {student.lastName} ({student.type})");
		}

		static void Main(string[] args)
		{
			Student student1 = CreateStudent("1", StudentType.FullTime, "John", "Anderson");
			Student student2 = CreateStudent("2", StudentType.FullTime, "Karen", "Smith");
			Student student3 = CreateStudent("3", StudentType.PartTime, "Kevin", "Peters");

			Console.WriteLine("Assignment One");
			OutputStudent(student1);
			OutputStudent(student2);
			OutputStudent(student3);
		}
	}
}
