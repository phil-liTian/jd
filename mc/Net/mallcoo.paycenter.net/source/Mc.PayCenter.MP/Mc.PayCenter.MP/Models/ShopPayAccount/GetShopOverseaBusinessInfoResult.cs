using Mc.PayCenter.Enum;

namespace Mc.PayCenter.MP.Models
{

    /// <summary>
    /// 查询境外主体信息返回参数
    /// </summary>
    public class GetShopOverseaBusinessInfoResult : ResponseModelOld<ShopOverseaBusinessInfoModel>
    {


    }


    /// <summary>
    /// 查询境外主体信息返回实体
    /// </summary>
    public class ShopOverseaBusinessInfoModel
    {
        /// <summary>
        /// 境外卖家经营主体名称
        /// </summary>
        public string OverseaBusinessName { get; set; }

        /// <summary>
        /// 境外卖家店铺名称
        /// </summary>
        public string OverseaShopName { get; set; }

        /// <summary>
        /// 收款人识别号，1-128长度
        /// </summary>
        public string PayeeId { get; set; }

        /// <summary>
        /// 商户账号Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 店铺Id，冗余，禁止参与业务使用
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        public CurrencyType Currency { get; set; }
    }
}