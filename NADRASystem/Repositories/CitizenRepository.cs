namespace NADRASystem.Repositories
{
    public class CitizenRepository : ICitizenRepository
    {
        private readonly ApplicationDbContext _context;

        public CitizenRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public CitizenModel GetByCNIC(string cnic)
        {
            return _context.Citizens.FirstOrDefault(c => c.CNIC == cnic);
        }

        public CitizenModel GetById(int id)
        {
            return _context.Citizens.Find(id);
        }

        public List<CitizenModel> GetAll()
        {
            return _context.Citizens.ToList();
        }

        public CitizenModel Create(CitizenModel citizen)
        {
            _context.Citizens.Add(citizen);
            _context.SaveChanges();
            return citizen;
        }

        public CitizenModel Update(CitizenModel citizen)
        {
            _context.Citizens.Update(citizen);
            _context.SaveChanges();
            return citizen;
        }

        public void Delete(int id)
        {
            var citizen = _context.Citizens.Find(id);
            if (citizen != null)
            {
                _context.Citizens.Remove(citizen);
                _context.SaveChanges();
            }
        }
    }

}
