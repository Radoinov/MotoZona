using MotoZona.Data.Entities;

namespace MotoZona.Web.ViewModels
{
    public class ContactsViewModel
    {
        public PageContent? Contacts { get; set; }
        public PageContent? Service { get; set; }
        public ServiceRequest Request { get; set; } = new ServiceRequest();
    }
}
