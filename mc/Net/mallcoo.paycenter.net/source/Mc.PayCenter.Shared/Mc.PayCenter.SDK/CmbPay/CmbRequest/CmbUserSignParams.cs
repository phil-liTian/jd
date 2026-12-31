using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 签约使用的参数
    /// </summary>
    public class CmbUserSignParams : ICmbRequestData
    {
        /// <summary>
        /// 
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("merchantSerialNo")]
        public string merchantSerialNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("agrNo")]
        public string agrNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("branchNo")]
        public string branchNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("merchantNo")]
        public string merchantNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("mobile")]
        public string mobile { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("userID")]
        public string userID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("lon")]
        public string lon { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("lat")]
        public string lat { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("riskLevel")]
        public string riskLevel { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("noticePara")]
        public string noticePara { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("noticeUrl")]
        public string noticeUrl { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("returnUrl")]
        public string returnUrl { get; set; }


        public void AssembleData<TOrder>(CmbPayAccount account, TOrder order)
        {
            var now = System.DateTime.Now;
            dateTime = now.ToString("yyyyMMddHHmmss");
            merchantSerialNo = now.Ticks.ToString();
            branchNo = account.BranchNo;
            merchantNo = account.MerchantNo;
            mobile = "";
            agrNo = "";
            userID = "";
            lon = "";
            lat = "";
            riskLevel = "";
            noticePara = "";
            noticeUrl = Util.GlobalConfigContainerUtil.Instance().CmbSignNoticeUrl;
            returnUrl = "";
        }
    }
}
