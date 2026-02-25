using Microsoft.AspNetCore.Mvc;
using Models;
using ServiceLogic.Interfaces;

namespace HMS.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _patientService.GetAllPatients();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var patient = _patientService.GetPatientById(id);

            if (patient == null)
                return NotFound();

            return Ok(patient);
        }

        [HttpPost]
        public IActionResult AddPatient(Patient patient)
        {
            var created = _patientService.AddPatient(patient);
            return Ok(created);
        }
    }
}