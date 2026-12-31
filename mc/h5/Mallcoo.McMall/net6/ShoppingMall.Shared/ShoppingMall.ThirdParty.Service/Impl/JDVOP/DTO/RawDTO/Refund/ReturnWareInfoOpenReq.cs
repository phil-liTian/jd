
namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class ReturnWareInfoOpenReq
    {
        /// <summary>
        /// 返件方式。10自营配送，20第三方配送
        /// 当‘客户发货‘售后方式时    returnWareType  20 
        /// </summary>
        public int returnWareType{get;set;}

        /// <summary>
        /// 返件省
        /// </summary>
        public int returnWareProvince{get;set;}

        /// <summary>
        /// 返件市
        /// </summary>
        public int returnWareCity{get;set;}

        /// <summary>
        /// 返件县
        /// </summary>
        public int returnWareCountry{get;set;}

        /// <summary>
        /// 返件乡镇
        /// </summary>
        public int returnWareVillage{get;set;}

        /// <summary>
        /// 返件街道地址
        /// </summary>
        public string returnWareAddress{get;set;}


    }
}
