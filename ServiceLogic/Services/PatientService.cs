using System.Linq;
using Models;
using ServiceLogic.Interfaces;

namespace ServiceLogic.Services
{
    public class PatientService : IPatientService
    {
        private readonly List<Patient> _patients;

        public PatientService()
        {
            _patients = new List<Patient>
            {
                new Patient { Id = 1, Name = "Rahul", Age = 25 },
                new Patient { Id = 2, Name = "Aisha", Age = 30 }
            };
        }

        public List<Patient> GetAllPatients()
        {
            return _patients;
        }

        public Patient GetPatientById(int id)
        {
            return _patients.FirstOrDefault(x => x.Id == id);
        }

        public Patient AddPatient(Patient patient)
        {
            patient.Id = _patients.Count + 1;
            _patients.Add(patient);
            return patient;
        }
    }
}