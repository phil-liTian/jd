using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.CmbPay
{
    public class CmbUserNoSecSignParams : ICmbRequestData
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
        /// 商户分行号，4位数字
        /// </summary>
        [HttpParam("branchNo")]
        public string branchNo { get; set; }

        /// <summary>
        /// 商户号，6位数字
        /// </summary>
        [HttpParam("merchantNo")]
        public string merchantNo { get; set; }

        /// <summary>
        /// 商户用户的手机号
        /// </summary>
        [HttpParam("mobile")]
        public string mobile { get; set; }

        /// <summary>
        /// 用于标识商户用户的唯一ID(商户系统内用户唯一标识，不超过20位)
        /// </summary>
        [HttpParam("userID")]
        public string userID { get; set; }

        /// <summary>
        /// 经度，商户app获取的手机定位数据
        /// </summary>
        [HttpParam("lon")]
        public string lon { get; set; }

        /// <summary>
        /// 纬度，商户app获取的手机定位数据
        /// </summary>
        [HttpParam("lat")]
        public string lat { get; set; }

        /// <summary>
        /// 用户在商户系统内风险等级标识
        /// </summary>
        [HttpParam("riskLevel")]
        public string riskLevel { get; set; }

        /// <summary>
        /// 成功签约结果通知附加参数
        /// </summary>
        [HttpParam("noticePara")]
        public string noticePara { get; set; }

        /// <summary>
        /// 商户接收成功签约结果通知的地址
        /// </summary>
        [HttpParam("noticeUrl")]
        public string noticeUrl { get; set; }

        /// <summary>
        /// 返回商户地址
        /// </summary>
        [HttpParam("returnUrl")]
        public string returnUrl { get; set; }

        /// <summary>
        /// 商户上送用户的证件类型(01 身份证 02 护照 03 其他)
        /// </summary>
        [HttpParam("merchantUserIdType")]
        public string merchantUserIdType { get; set; }

        /// <summary>
        /// 商户上送用户的证件编号,需要使用商户秘钥进行AES-256加密
        /// </summary>
        [HttpParam("merchantUserIdNo")]
        public string merchantUserIdNo { get; set; }

        /// <summary>
        /// 商户上送用户的姓名
        /// </summary>
        [HttpParam("merchantUserName")]
        public string merchantUserName { get; set; }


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
            merchantUserIdType = "";
            merchantUserIdNo = "";
            merchantUserName = "";
        }
    }
}
