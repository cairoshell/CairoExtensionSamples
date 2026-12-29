using CairoDesktop.Application.Interfaces;
using System.ComponentModel.Composition;

namespace CopyPath
{
    [Export(typeof(IDependencyRegistrant))]
    public class DependencyRegistrant : IDependencyRegistrant
    {
        public void Register(IDependencyRegistrar registrar)
        {
            registrar.AddSingleton<ICairoCommand, CopyPathCommand>();
        }
    }
}
