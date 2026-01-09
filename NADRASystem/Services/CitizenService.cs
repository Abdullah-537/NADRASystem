using NADRASystem.Repositories;

namespace NADRASystem.Services
{
    public class CitizenService
    {
        private readonly ICitizenRepository _repository;

        public CitizenService(ICitizenRepository repository)
        {
            _repository = repository;
        }
        public CitizenModel VerifyCitizen(string cnic)
        {
            return _repository.GetByCNIC(cnic);
        }

        public CitizenModel RegisterCitizen(CreateCitizenDto dto)
        {
            // Check if CNIC already exists
            var existing = _repository.GetByCNIC(dto.CNIC);
            if (existing != null)
            {
                throw new Exception("CNIC already exists");
            }

            var citizen = new CitizenModel
            {
                FullName = dto.FullName,
                CNIC = dto.CNIC,
                FatherName = dto.FatherName,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                Address = dto.Address,
                MaritalStatus = dto.MaritalStatus
            };

            return _repository.Create(citizen);
        }

        public List<CitizenModel> GetAllCitizens()
        {
            return _repository.GetAll();
        }

        public CitizenModel UpdateCitizen(int id, CitizenModel citizen)
        {
            var existing = _repository.GetById(id);
            if (existing == null)
            {
                throw new Exception("Citizen not found");
            }

            // CNIC cannot be changed
            citizen.CNIC = existing.CNIC;
            citizen.CitizenId = id;

            return _repository.Update(citizen);
        }
    }

}
