using EventPlanningCompany.Models;

namespace EventPlanningCompany.Repository
{
    public interface IRepository
    {
        List<Event> ViewAllEvents();

        Event ViewEventById(int id);

        bool CreateEvent(Event events);

        bool UpdateEvent(Event events);
    }
}
