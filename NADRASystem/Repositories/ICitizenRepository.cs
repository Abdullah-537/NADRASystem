namespace NADRASystem.Repositories
{
    public interface ICitizenRepository
    {
        CitizenModel GetByCNIC(string cnic);
        CitizenModel GetById(int id);
        List<CitizenModel> GetAll();
        CitizenModel Create(CitizenModel citizen);
        CitizenModel Update(CitizenModel citizen);
        void Delete(int id);
    }
}
