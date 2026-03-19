using System;

namespace Assignment_1
{
	class Program
	{
		// Creates and returns a Student struct
		static Student CreateStudent(string id, StudentType type, string firstName, string lastName)
		{
			// Check if id is null set to "0"
			if (id == null) id = "0";
			// Check if firstName is null set to "Unknown"
			if (firstName == null) firstName = "Unknown";

			// Check if lastName is null set to empty string ""
			if (lastName == null) lastName = "";

			// Create new Student struct
			Student student = new Student();

			// this convert id from string to int and assign
			student.id = int.Parse(id);

			// Assign remaining properties
			student.type = type;
			student.firstName = firstName;
			student.lastName = lastName;

			// Return the created student
			return student;
		}
		
		// Outputs student details to console
		static void OutputStudent(Student student)
		{
			// Using string interpolation to format output
			Console.WriteLine($"Student: {student.id:D3} {student.firstName} {student.lastName} ({student.type})");
		}

		static void Main(string[] args)
		{
			// Create three students using CreateStudent method
			Student student1 = CreateStudent("1", StudentType.FullTime, "John", "Anderson");
			Student student2 = CreateStudent("2", StudentType.FullTime, "Karen", "Smith");
			Student student3 = CreateStudent("3", StudentType.PartTime, "Kevin", "Peters");

			// Output header
			Console.WriteLine("Assignment One");

			// Output each student using OutputStudent method
			OutputStudent(student1);
			OutputStudent(student2);
			OutputStudent(student3);
		}
	}
}
