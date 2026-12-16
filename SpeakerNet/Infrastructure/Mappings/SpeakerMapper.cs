using SpeakerNet.Models;
using SpeakerNet.ViewModels;

namespace SpeakerNet.Infrastructure.Mappings
{
    public static class SpeakerMapper
    {
        public static SpeakerEditModel ToEditModel(Speaker speaker)
        {
            return new SpeakerEditModel {
                Id = speaker.Id,
                Salutation = speaker.Salutation,
                FirstName = speaker.FirstName,
                LastName = speaker.LastName,
                CompanyName = speaker.CompanyName,
                Address = ToAddressModel(speaker.Address),
                Contact = ToContactModel(speaker.Contact),
                Engagement = speaker.Engagement,
                Biography = speaker.Biography,
                Topics = speaker.Topics
            };
        }

        public static void UpdateFromEditModel(SpeakerEditModel model, Speaker speaker)
        {
            speaker.Salutation = model.Salutation;
            speaker.FirstName = model.FirstName;
            speaker.LastName = model.LastName;
            speaker.CompanyName = model.CompanyName;
            speaker.Engagement = model.Engagement;
            speaker.Biography = model.Biography;
            speaker.Topics = model.Topics;
            UpdateAddress(model.Address, speaker.Address);
            UpdateContact(model.Contact, speaker.Contact);
        }

        public static SpeakerSendMailModel ToSendMailModel(Speaker speaker)
        {
            return new SpeakerSendMailModel {
                Id = speaker.Id,
                Salutation = speaker.Salutation,
                FirstName = speaker.FirstName,
                LastName = speaker.LastName
            };
        }

        public static SpeakerSessionListModel ToSessionListModel(Speaker speaker)
        {
            return new SpeakerSessionListModel {
                Id = speaker.Id,
                Firstname = speaker.FirstName,
                Lastname = speaker.LastName
            };
        }

        static AddressModel ToAddressModel(Address address)
        {
            return new AddressModel {
                Street = address.Street,
                ZipCode = address.ZipCode,
                City = address.City,
                Country = address.Country
            };
        }

        static void UpdateAddress(AddressModel model, Address address)
        {
            address.Street = model.Street;
            address.ZipCode = model.ZipCode;
            address.City = model.City;
            address.Country = model.Country;
        }

        static ContactModel ToContactModel(Contact contact)
        {
            return new ContactModel {
                Phone = contact.Phone,
                Fax = contact.Fax,
                Homepage = contact.Homepage
            };
        }

        static void UpdateContact(ContactModel model, Contact contact)
        {
            contact.Phone = model.Phone;
            contact.Fax = model.Fax;
            contact.Homepage = model.Homepage;
        }
    }
}
