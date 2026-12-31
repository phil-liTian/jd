using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    /// <summary>
    /// 预出场通知入参
    /// </summary>
    public class PreExitNotifyRequest
    {
        /// <summary>
        /// 密钥
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        public string Timestamp { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string Sign { get; set; }

        /// <summary>
        /// 请求体
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// 请求地址
        /// </summary>
        public string Url { get; set; }
    }

    /// <summary>
    /// 预出场通知请求体
    /// </summary>
    public class PreExitNotifyBody
    {
        /// <summary>
        /// 车场ID
        /// </summary>
        public string parkId { get; set; }

        /// <summary>
        /// 流水id（用于关联识别图片上报）
        /// </summary>
        public string orderid { get; set; }

        /// <summary>
        /// 通道id
        /// </summary>
        public string entranceid { get; set; }

        /// <summary>
        /// 车道方向 0=入口 1=出口
        /// </summary>
        public int inouttype { get; set; }

        /// <summary>
        /// 车牌号码
        /// </summary>
        public string carNo { get; set; }

        /// <summary>
        /// 车牌类型：1蓝牌 2绿牌 3黄牌 4白牌 5黑牌 6其他
        /// </summary>
        public string cartype { get; set; }

        /// <summary>
        /// 凭证号
        /// </summary>
        public string voucherno { get; set; }

        /// <summary>
        /// 凭证类别 1=车牌 2=卡 默认1
        /// </summary>
        public int vouchertype { get; set; }

        /// <summary>
        /// 识别时间(yyyy-MM-dd HH:mm:ss)
        /// </summary>
        public string eventtime { get; set; }
    }
}
