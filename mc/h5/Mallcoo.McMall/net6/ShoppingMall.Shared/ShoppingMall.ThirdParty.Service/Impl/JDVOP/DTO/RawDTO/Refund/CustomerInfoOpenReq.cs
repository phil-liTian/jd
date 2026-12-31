
namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class CustomerInfoOpenReq
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string customerName{get;set;}

        /// <summary>
        /// 联系人电话(与手机必填其一)
        /// </summary>
        public string customerTel{get;set;}

        /// <summary>
        /// 联系人手机(与电话必填其一)
        /// </summary>
        public string customerMobilePhone{get;set;}

        /// <summary>
        /// 联系人Email
        /// </summary>
        public string customerEmail{get;set;}

        /// <summary>
        /// 邮编
        /// </summary>
        public string customerPostcode{get;set;}

        /// <summary>
        /// 联系人
        /// </summary>
        public string customerContactName{get;set;}

    }
}
