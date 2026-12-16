using System.Web.Mvc;
using StructureMap;

namespace SpeakerNet.Infrastructure.Mvc
{
    public class ReleaseAndDisposeAllHttpScopedObjectsFilter : IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext filterContext)
        {
        }

        public void OnResultExecuted(ResultExecutedContext filterContext)
        {
            ObjectFactory.ReleaseAndDisposeAllHttpScopedObjects();
        }
    }
}
