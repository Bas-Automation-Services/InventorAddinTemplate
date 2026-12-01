using System.Runtime.InteropServices;
using BasAutomation.Inventor.Loader.Client;

namespace MyAddin.Addin;

/// <summary>
/// COM-registered entry point for the add-in. Lives in the default
/// <see cref="System.Runtime.Loader.AssemblyLoadContext"/> (where Inventor's comhost activates
/// it) and forwards every <c>ApplicationAddInServer</c> call to the real plugin in
/// <c>MyAddin.Implementation</c>, which loads into a private ALC alongside its dependencies
/// under <c>runtime/</c>. Keep this type tiny — it must drag nothing but the Loader and
/// Inventor.Interop into the default ALC.
/// </summary>
[ComVisible(true)]
[Guid("A35BF192-8E9E-4596-AEA6-54F645056AE6")]
public class Plugin : RibbonPluginShim
{
    protected override string ImplementationAssemblyName => "MyAddin.Implementation";
    protected override string ImplementationTypeName => "MyAddin.Implementation.Plugin";
}
