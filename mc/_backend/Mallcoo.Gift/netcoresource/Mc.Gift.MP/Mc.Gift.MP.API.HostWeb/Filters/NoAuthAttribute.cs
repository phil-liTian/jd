namespace Mc.Gift.MP.API.HostWeb.Filters
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class NoAuthAttribute : Attribute
    {

    }
}
