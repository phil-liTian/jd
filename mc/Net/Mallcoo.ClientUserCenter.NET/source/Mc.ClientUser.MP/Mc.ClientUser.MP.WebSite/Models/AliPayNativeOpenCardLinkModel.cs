namespace Mc.ClientUser.MP.WebSite.Models;

public class AliPayNativeOpenCardLinkModel
{
    public int CardVersion { get; set; }
    public string TemplateID { get; set; }
    public string TemplateName { get; set; }
    public string AppID { get; set; }
    public string ISVAppID { get; set; }
    public List<AliPayNativeOpenCardAddressModel> Addresses { get; set; } = new()
    {
        new() { DataSource = (int)Mc.Mall.Enum.DataSource.MiniAliPay, SourceName = "支付宝小程序" },
        new() { DataSource = (int)Mc.Mall.Enum.DataSource.AliPayNFC, SourceName = "支付宝 NFC" }
    };
    public string Error { get; set; }
    public bool CanCopy => Addresses.Count > 0 && Addresses.All(a => !string.IsNullOrWhiteSpace(a.Url));
}

public class AliPayNativeOpenCardAddressModel
{
    public int DataSource { get; set; }
    public string SourceName { get; set; }
    public string Url { get; set; }
}
