using System.Security.Cryptography;
using Mc.Mall.Enum;

namespace Mc.ClientUser.API.Business.Model
{
    public class WechatLoginRequest
    {
        /// <summary>
        /// 校验签名
        /// </summary>
        /// <returns></returns>
        public bool IsCheckSign() => Sign == MD5.Create($"{MallID}_{AuthCode}_{Timestamp}").ToString();

        /// <summary>
        /// 参数校验
        /// </summary>
        /// <returns>true：校验失败，false：校验成功</returns>
        public bool IsInvalid() => MallID <= 0 || string.IsNullOrWhiteSpace(AuthCode) || string.IsNullOrWhiteSpace(Sign);
        
        /// <summary>
        /// 参数校验
        /// </summary>
        /// <returns>true：校验成功，false：校验失败</returns>
        public bool IsValid() => !IsInvalid();
        
        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 授权码
        /// </summary>
        public string AuthCode { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        public long Timestamp { get; set; }

        /// <summary>
        /// 验签（MD5("{MallID}_{AuthCode}_{Timestamp}")）
        /// </summary>
        public string Sign { get; set; }
        
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }

        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// 猫酷轻用户ID
        /// </summary>
        public string LightUID { get; set; }
    }
}