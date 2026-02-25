using Models;

namespace ServiceLogic.Interfaces
{
    public interface IPatientService
    {
        List<Patient> GetAllPatients();

        Patient GetPatientById(int id);

        Patient AddPatient(Patient patient);
    }
}