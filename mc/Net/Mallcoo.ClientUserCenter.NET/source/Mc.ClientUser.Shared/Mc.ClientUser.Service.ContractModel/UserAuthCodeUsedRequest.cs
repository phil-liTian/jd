using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 使用用户授权码请求
    /// </summary>
    public class UserAuthCodeUsedRequest
    {
        public bool IsInvalid() => MallID < 1 || string.IsNullOrWhiteSpace(AuthCode) || Timestamp < 1 || string.IsNullOrWhiteSpace(Sign);

        public bool IsCheckSign()
        {
            var content = Encoding.UTF8.GetBytes($"{MallID}_{AuthCode}_{Timestamp}");
            var bytes = MD5.Create().ComputeHash(content);
            // 将得到的字符串使用十六进制类型格式。格式后的字符是小写的字母，如果使用大写（X）则格式后的字符是大写字符
            var sign = bytes.Aggregate(string.Empty, (current, t) => current + t.ToString("X"));
            return Sign == sign;
        }
        
        /// <summary>
        /// 商场ID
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
        /// 验签（MD5("{MallID}_{Mobile}_{Mobile}")）
        /// </summary>
        public string Sign { get; set; }
    }
}