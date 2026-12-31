using Mc.Tuan.Code;
using Mc.Tuan.Enum;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 猫酷团购异常
    /// </summary>
    public class McTuanException : Exception
    {
        public McTuanException(APIResponseCode response, string reson = "")
        {
            Code = (int)response;
            if (!string.IsNullOrEmpty(reson))
            {
                Msg = string.Format(response.GetDescription(), reson);
            }
            else
            {
                Msg = response.GetDescription();
            }
        }
        /// <summary>
        /// 错误码
        /// </summary>
        public int Code { get; set; }
        /// <summary>
        /// 错误内容
        /// </summary>
        public string Msg { get; set; }
    }
}
