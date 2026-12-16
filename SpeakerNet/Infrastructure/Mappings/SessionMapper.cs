using SpeakerNet.Models;
using SpeakerNet.ViewModels;
using WikiPlex;

namespace SpeakerNet.Infrastructure.Mappings
{
    public static class SessionMapper
    {
        static readonly WikiEngine Wiki = new WikiEngine();

        public static SpeakerSessionIndexModel ToIndexModel(Session session)
        {
            return new SpeakerSessionIndexModel {
                Id = session.Id,
                Name = session.Name,
                Level = session.Level
            };
        }

        public static DisplaySessionModel ToDisplayModel(Session session)
        {
            return new DisplaySessionModel {
                Id = session.Id,
                Name = session.Name,
                Abstract = session.Abstract,
                Level = session.Level,
                Duration = session.Duration,
                EventName = session.Event.Name,
                SpeakerId = session.Speaker.Id,
                SpeakerFullName = session.Speaker.FullName,
                Selected = session.Selected
            };
        }

        public static EditSessionModel ToEditModel(Session session)
        {
            return new EditSessionModel {
                Id = session.Id,
                Name = session.Name,
                Abstract = session.Abstract,
                Level = session.Level,
                Duration = session.Duration,
                EventId = session.Event.Id,
                SpeakerId = session.Speaker.Id,
                SpeakerFullName = session.Speaker.FullName
            };
        }

        public static void UpdateFromEditModel(EditSessionModel model, Session session)
        {
            session.Name = model.Name;
            session.Abstract = model.Abstract;
            session.Level = model.Level;
            session.Duration = model.Duration;
        }

        public static SessionVotingDetailModel ToVotingDetailModel(Session session)
        {
            return new SessionVotingDetailModel {
                Id = session.Id,
                Name = session.Name,
                Abstract = session.Abstract == null ? null : Wiki.Render(session.Abstract),
                Level = session.Level,
                Duration = session.Duration,
                Selected = session.Selected
            };
        }
    }
}
