using System;

namespace HealthCare_System
{
	public class Prescription
	{
		public int Id { get; }
		public int PatientId { get; }
		public string MedicineName { get; }
		public DateTime DateIssued { get; }

		public Prescription(int id, int patientId, string medicinename, DateTime dateIssued)
		{
			Id = id;
			PatientId = patientId;
			MedicineName = medicinename;
			DateIssued = dateIssued;
		}
	}
}

