using System;
using System.Reflection;

namespace Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb.Areas.HelpPage.ModelDescriptions
{
    public interface IModelDocumentationProvider
    {
        string GetDocumentation(MemberInfo member);

        string GetDocumentation(Type type);
    }
}