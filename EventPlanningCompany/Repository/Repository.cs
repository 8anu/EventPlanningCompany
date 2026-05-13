using EventPlanningCompany.Data;
using EventPlanningCompany.Models;

namespace EventPlanningCompany.Repository
{
    public class Repository : IRepository
    {
        private readonly EventDbContext db;

        public Repository()
        {
            db = new EventDbContext();
        }

        public List<Event> ViewAllEvents()
        {
            return db.Events.ToList();
        }
        public Event ViewEventById(int id)
        {
            return db.Events.Find(id);
        }

        public bool CreateEvent(Event events)
        {
            try
            {
                db.Events.Add(events);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateEvent(Event events)
        {
            try
            {
                db.Events.Update(events);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
