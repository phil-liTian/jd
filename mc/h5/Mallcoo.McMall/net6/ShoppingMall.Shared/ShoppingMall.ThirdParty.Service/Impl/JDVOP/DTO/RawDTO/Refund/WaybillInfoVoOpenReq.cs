
namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class WaybillInfoVoOpenReq
    {
        /// <summary>
        /// 发货日期，格式为yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string deliverDate{get;set;}

        /// <summary>
        /// 商品数量
        /// </summary>
        public int wareNum{get;set;}

        /// <summary>
        /// 货运单号，字段长度不超过50
        /// </summary>
        public string expressCode{get;set;}

        /// <summary>
        /// 商品编号
        /// </summary>

        public long wareId{get;set;}


        /// <summary>
        /// /商品类型。10主商品，20赠品
        /// </summary>
        public int wareType{get;set;}

        /// <summary>
        /// 发货公司
        /// </summary>

        public string expressCompany{get;set;}

        /// <summary>
        /// 运费
        /// </summary>
        public decimal freightMoney{get;set;}

    }
}
