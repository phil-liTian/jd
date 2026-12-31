using System;
using System.Reflection;

namespace Mc.MPUserIdentity.OAuthService.OApi.Areas.HelpPage.ModelDescriptions
{
    public interface IModelDocumentationProvider
    {
        string GetDocumentation(MemberInfo member);

        string GetDocumentation(Type type);
    }
}