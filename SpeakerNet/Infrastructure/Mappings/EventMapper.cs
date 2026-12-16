using SpeakerNet.Models;
using SpeakerNet.ViewModels;

namespace SpeakerNet.Infrastructure.Mappings
{
    public static class EventMapper
    {
        public static DetailsEventModel ToDetailsModel(Event evt)
        {
            return new DetailsEventModel {
                Id = evt.Id,
                Name = evt.Name
            };
        }

        public static EditEventModel ToEditModel(Event evt)
        {
            return new EditEventModel {
                Id = evt.Id,
                Name = evt.Name
            };
        }

        public static void UpdateFromEditModel(EditEventModel model, Event evt)
        {
            evt.Name = model.Name;
        }
    }
}
