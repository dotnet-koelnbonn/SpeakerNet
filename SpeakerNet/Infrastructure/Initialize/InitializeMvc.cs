using System.Web.Mvc;
using Aperea.Infrastructure.Bootstrap;
using SpeakerNet.Infrastructure.Mvc;

namespace SpeakerNet.Infrastructure.Initialize
{
    public class InitializeMvc : BootstrapItem
    {
        public override void Execute()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalFilters.Filters.Add(new ValidateAntiForgeryTokenFilter());
            GlobalFilters.Filters.Add(new ReleaseAndDisposeAllHttpScopedObjectsFilter());
        }
    }
}
