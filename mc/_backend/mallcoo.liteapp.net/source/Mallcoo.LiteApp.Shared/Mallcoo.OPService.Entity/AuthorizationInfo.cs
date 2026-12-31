using MongoDB.Bson.Serialization.Attributes;

namespace Mallcoo.OPService.Entity.WxMini
{
    /// <summary>
    /// 微信公众号或小程序授权信息
    /// 备注：与 Mc.WeixinExtensionLib.Entities.AuthorizationInfo 的结构一样
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AuthorizationInfo
    {
        public string authorizer_appid { get; set; }
        public string authorizer_access_token { get; set; }
        public string expires_in { get; set; }
        public string authorizer_refresh_token { get; set; }
        public List<FuncInfoItem> func_info { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class FuncInfoItem
    {
        public FuncscopeCategory funcscope_category { get; set; }
        public ConfirmInfo confirm_info { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class ConfirmInfo
    {
        public int need_confirm { get; set; }
        public int already_confirm { get; set; }
        public int can_confirm { get; set; }

    }

    [BsonIgnoreExtraElements]
    public class FuncscopeCategory
    {
        public int id { get; set; }
    }
}
