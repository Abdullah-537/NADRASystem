using NADRASystem.Repositories;

namespace NADRASystem.Services
{
    public class UpdateRequestService
    {
        private readonly IUpdateRequestRepository _requestRepository;
        private readonly ICitizenRepository _citizenRepository;

        public UpdateRequestService(IUpdateRequestRepository requestRepository, ICitizenRepository citizenRepository)
        {
            _requestRepository = requestRepository;
            _citizenRepository = citizenRepository;
        }

        public CitizenUpdateRequestModel SubmitUpdateRequest(int departmentId, UpdateRequestDto dto)
        {
            var citizen = _citizenRepository.GetById(dto.CitizenId);
            if (citizen == null)
            {
                throw new Exception("Citizen not found");
            }

            var request = new CitizenUpdateRequestModel
            {
                CitizenId = dto.CitizenId,
                RequestedByDepartmentId = departmentId,
                RequestedField = dto.RequestedField,
                OldValue = GetCurrentValue(citizen, dto.RequestedField),
                NewValue = dto.NewValue,
                Status = "Pending"
            };

            return _requestRepository.Create(request);
        }

        public CitizenUpdateRequestModel ApproveRequest(int requestId)
        {
            var request = _requestRepository.GetById(requestId);
            if (request == null)
            {
                throw new Exception("Request not found");
            }

            request.Status = "Approved";

            // Apply the change to citizen record
            var citizen = _citizenRepository.GetById(request.CitizenId);
            SetFieldValue(citizen, request.RequestedField, request.NewValue);
            _citizenRepository.Update(citizen);

            return _requestRepository.Update(request);
        }

        public CitizenUpdateRequestModel RejectRequest(int requestId)
        {
            var request = _requestRepository.GetById(requestId);
            if (request == null)
            {
                throw new Exception("Request not found");
            }

            request.Status = "Rejected";
            return _requestRepository.Update(request);
        }

        public List<CitizenUpdateRequestModel> GetAllRequests()
        {
            return _requestRepository.GetAll();
        }

        public List<CitizenUpdateRequestModel> GetDepartmentRequests(int departmentId)
        {
            return _requestRepository.GetByDepartment(departmentId);
        }

        private string GetCurrentValue(CitizenModel citizen, string field)
        {
            return field switch
            {
                "FullName" => citizen.FullName,
                "Address" => citizen.Address,
                "MaritalStatus" => citizen.MaritalStatus,
                _ => ""
            };
        }

        private void SetFieldValue(CitizenModel citizen, string field, string value)
        {
            switch (field)
            {
                case "FullName":
                    citizen.FullName = value;
                    break;
                case "Address":
                    citizen.Address = value;
                    break;
                case "MaritalStatus":
                    citizen.MaritalStatus = value;
                    break;
            }
        }
    }

}
