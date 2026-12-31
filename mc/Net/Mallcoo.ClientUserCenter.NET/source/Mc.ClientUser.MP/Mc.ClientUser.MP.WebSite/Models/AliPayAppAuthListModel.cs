namespace Mc.ClientUser.MP.WebSite.Models;

public class AliPayAppAuthListModel
{
    public long MallID { get; set; }
    public DateTime QueriedAt { get; set; }
    public List<AliPayAppAuthModel> Authorizations { get; set; } = new();
}

public class AliPayAppAuthModel
{
    public long ID { get; set; }
    public string BusinessType { get; set; }
    public string AuthAppID { get; set; }
    public string ISVAppID { get; set; }
    public string StatusName { get; set; }
    public bool Actived { get; set; }
}
