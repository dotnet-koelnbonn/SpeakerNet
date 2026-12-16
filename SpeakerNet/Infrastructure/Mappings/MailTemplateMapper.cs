using SpeakerNet.Models;
using SpeakerNet.ViewModels;

namespace SpeakerNet.Infrastructure.Mappings
{
    public static class MailTemplateMapper
    {
        public static DetailsMailTemplateModel ToDetailsModel(MailTemplate template)
        {
            if (template == null)
                return null;
            return new DetailsMailTemplateModel {
                Id = template.Id,
                Description = template.Description,
                Subject = template.Subject,
                Body = template.Body
            };
        }

        public static EditMailTemplateModel ToEditModel(MailTemplate template)
        {
            if (template == null)
                return null;
            return new EditMailTemplateModel {
                Id = template.Id,
                Description = template.Description,
                Subject = template.Subject,
                Body = template.Body
            };
        }

        public static MailTemplate ToEntity(CreateMailTemplateModel model)
        {
            return new MailTemplate {
                Description = model.Description,
                Subject = model.Subject,
                Body = model.Body
            };
        }

        public static void UpdateFromEditModel(EditMailTemplateModel model, MailTemplate template)
        {
            template.Description = model.Description;
            template.Subject = model.Subject;
            template.Body = model.Body;
        }
    }
}
