namespace NADRASystem.Repositories
{
    public interface IUpdateRequestRepository
    {
        List<CitizenUpdateRequestModel> GetAll();
        List<CitizenUpdateRequestModel> GetByDepartment(int departmentId);
        CitizenUpdateRequestModel GetById(int id);
        CitizenUpdateRequestModel Create(CitizenUpdateRequestModel request);
        CitizenUpdateRequestModel Update(CitizenUpdateRequestModel request);
    }
}
