using System;

namespace HealthCare_System
{
	public class Patient
	{
		public int Id { get; }
		public string Name { get; }
		public int Age { get; }
		public string Gender { get; }

		public Patient(int id, string name, int age, string gender)
		{
			Id = id;
			Age = age;
			Name = name;
			Gender = gender;
		}
	}
}

