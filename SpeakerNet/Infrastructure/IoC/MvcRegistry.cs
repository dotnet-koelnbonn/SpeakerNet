using System;
using System.Web;
using System.Web.Mvc;
using Aperea.Infrastructure.IoC;
using StructureMap;
using StructureMap.Configuration.DSL;
using StructureMap.Graph;
using StructureMap.Pipeline;

namespace SpeakerNet.Infrastructure.IoC
{
    public class MvcRegistry : Registry
    {
        public MvcRegistry()
        {
            Scan(x =>
            {
                x.AssembliesFromApplicationBaseDirectory(StructureMapAssemblyFilter.Filter);
                x.TheCallingAssembly();
                x.With(new ControllerRegistryConvention());
            });
            For<HttpContextBase>().LifecycleIs(Lifecycles.GetLifecycle(InstanceScope.PerRequest))
                .Add((Func<IContext, HttpContextBase>)(context => new HttpContextWrapper(HttpContext.Current)));
            For<HttpRequestBase>().LifecycleIs(Lifecycles.GetLifecycle(InstanceScope.PerRequest))
                .Add((Func<IContext, HttpRequestBase>)(context => context.GetInstance<HttpContextBase>().Request));
            For<HttpResponseBase>().LifecycleIs(Lifecycles.GetLifecycle(InstanceScope.PerRequest))
                .Add((Func<IContext, HttpResponseBase>)(context => context.GetInstance<HttpContextBase>().Response));
            For<HttpSessionStateBase>().LifecycleIs(Lifecycles.GetLifecycle(InstanceScope.PerRequest))
                .Add((Func<IContext, HttpSessionStateBase>)(context => context.GetInstance<HttpContextBase>().Session));
            For<HttpServerUtilityBase>().LifecycleIs(Lifecycles.GetLifecycle(InstanceScope.PerRequest))
                .Add((Func<IContext, HttpServerUtilityBase>)(context => context.GetInstance<HttpContextBase>().Server));
            DependencyResolver.SetResolver(new StructureMapDependencyResolver(RegisterStructureMap.Container));
        }

        class ControllerRegistryConvention : IRegistrationConvention
        {
            public void Process(Type type, Registry registry)
            {
                if (!type.IsAbstract && typeof(IController).IsAssignableFrom(type))
                {
                    registry.AddType(type, type);
                }
            }
        }
    }
}
