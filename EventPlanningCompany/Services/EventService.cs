using EventPlanningCompany.Models;
using EventPlanningCompany.Repository;

namespace EventPlanningCompany.Services
{
    public class EventService
    {
        private readonly IRepository repository;

        public EventService()
        {
            repository = new Repository.Repository();
        }

        public List<Event> ViewAllEvents()
        {
            return repository.ViewAllEvents();
        }

        public Event ViewEventById(int id)
        {
            return repository.ViewEventById(id);
        }

        public bool CreateEvent(Event events)
        {
            return repository.CreateEvent(events);
        }

        public bool UpdateEvent(Event events)
        {
            return repository.UpdateEvent(events);
        }
    }
}
