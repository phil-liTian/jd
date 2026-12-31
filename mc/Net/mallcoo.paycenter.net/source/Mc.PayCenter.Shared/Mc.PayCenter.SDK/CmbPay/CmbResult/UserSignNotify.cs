using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 用户签约通知
    /// </summary>
    public class UserSignNotify
    {

        /// <summary>
        /// 接口版本号,固定为”1.0”
        /// </summary>
        [HttpParam("version")]
        public string version { get; set; }

        /// <summary>
        /// 	参数编码,固定为UTF-8
        /// </summary>
        [HttpParam("charset")]
        public string charset { get; set; }

        /// <summary>
        /// 	报文签名,使用商户支付密钥对rspData内的数据进行验签
        /// </summary>
        [HttpParam("sign")]
        public string sign { get; set; }

        /// <summary>
        /// 签名算法,固定为”SHA-256”
        /// </summary>
        [HttpParam("signType")]
        public string signType { get; set; }

        /// <summary>
        /// 应答数据
        /// </summary>
        [HttpParam("rspData")]
        public UserSignNotifyEntity noticeData { get; set; }

        public string GetAccountId()
        {
            return noticeData.noticePara.Split('|')[1];
        }

        public int GetAccountVersion()
        {
            return Convert.ToInt32(noticeData.noticePara.Split('|')[2]);
        }

        public long GetMallId()
        {
            return Convert.ToInt64(noticeData.noticePara.Split('|')[0]);
        }
    }

    public class UserSignNotifyEntity
    {

        /// <summary>
        /// 请求时间,银行返回该数据的时间格式：yyyyMMddHHmmss
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }

        /// <summary>
        /// 处理结果,SUC0000：签约成功 其他：签约失败
        /// </summary>
        [HttpParam("rspCode")]
        public string rspCode { get; set; }

        /// <summary>
        /// 详细信息,失败时返回的失败原因
        /// </summary>
        [HttpParam("rspMsg")]
        public string rspMsg { get; set; }

        /// <summary>
        /// 通知类型,本接口，固定为BKQY
        /// </summary>
        [HttpParam("noticeType")]
        public string noticeType { get; set; }

        /// <summary>
        /// 银行通知序号
        /// </summary>
        [HttpParam("noticeSerialNo")]
        public string noticeSerialNo { get; set; }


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
        /// 签约请求时填写的签约结果通知地址
        /// </summary>
        [HttpParam("noticeUrl")]
        public string noticeUrl { get; set; }

        /// <summary>
        /// 回调HTTP地址,固定为“POST”
        /// </summary>
        [HttpParam("httpMethod")]
        public string httpMethod { get; set; }

        /// <summary>
        /// 签约请求时填写的客户协议号
        /// </summary>
        [HttpParam("agrNo")]
        public string agrNo { get; set; }

        /// <summary>
        /// 原样返回商户在签约或一网通支付请求报文中传送的成功签约通知附加参数
        /// </summary>
        [HttpParam("noticePara")]
        public string noticePara { get; set; }

        /// <summary>
        /// 签约请求时填写的用于标识商户用户的唯一ID
        /// </summary>
        [HttpParam("userID")]
        public string userID { get; set; }

        /// <summary>
        /// 用户证件类型，1：身份证
        /// </summary>
        [HttpParam("userPidType")]
        public string userPidType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("userPidHash")]
        public string userPidHash { get; set; }

        /// <summary>
        /// 免密标识，固定为“N”，表示不开通免密。
        /// </summary>
        [HttpParam("noPwdPay")]
        public string noPwdPay { get; set; }
    }
}
