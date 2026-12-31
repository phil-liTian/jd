namespace Mc.ClientUser.MP.WebSite.Models;

public class AliPayOpenCardParametersModel
{
    public int CardVersion { get; set; }
    public List<AliPayOpenCardParameterModel> Parameters { get; set; } = new();
    public List<string> Errors { get; set; } = new();
}

public class AliPayOpenCardParameterModel
{
    public string Key { get; set; }
    public string Name { get; set; }
    public string Value { get; set; }
    public bool CanRefresh { get; set; }
}
