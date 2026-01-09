namespace NADRASystem.Repositories
{
    public class UpdateRequestRepository : IUpdateRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public UpdateRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<CitizenUpdateRequestModel> GetAll()
        {
            return _context.CitizenUpdateRequests.ToList();
        }

        public List<CitizenUpdateRequestModel> GetByDepartment(int departmentId)
        {
            return _context.CitizenUpdateRequests
                .Where(r => r.RequestedByDepartmentId == departmentId)
                .ToList();
        }

        public CitizenUpdateRequestModel GetById(int id)
        {
            return _context.CitizenUpdateRequests.Find(id);
        }

        public CitizenUpdateRequestModel Create(CitizenUpdateRequestModel request)
        {
            _context.CitizenUpdateRequests.Add(request);
            _context.SaveChanges();
            return request;
        }

        public CitizenUpdateRequestModel Update(CitizenUpdateRequestModel request)
        {
            _context.CitizenUpdateRequests.Update(request);
            _context.SaveChanges();
            return request;
        }
    }
}
