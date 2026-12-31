
namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class PickupWareInfoOpenReq
    {
        /// <summary>
        /// 取件方式，4上门取件7客户送货， 40客户发货
        /// </summary>
        public int pickWareType{get;set;}

        /// <summary>
        /// 取件 省
        /// </summary>
        public int pickWareProvince{get;set;}

        /// <summary>
        /// 取件 县
        /// </summary>
        public int pickWareCounty{get;set;}

        /// <summary>
        /// 取件市
        /// </summary>
        public int pickWareCity{get;set;}

        /// <summary>
        /// 取件乡镇
        /// </summary>
        public int pickWareVillage{get;set;}

        /// <summary>
        /// 取件街道地址
        /// </summary>

        public string pickWareAddress{get;set;}

        /// <summary>
        /// 预约取件开始时间
        /// </summary>
        public string reserveDateBegin{get;set;}

        /// <summary>
        /// 预约取件结束时间
        /// </summary>
        public string reserveDateEnd{get;set;}

    }
}
