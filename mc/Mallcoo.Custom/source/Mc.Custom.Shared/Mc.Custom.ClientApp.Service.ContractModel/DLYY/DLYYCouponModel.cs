using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.DLYY
{
    public class DLYYCouponModel
    {
        public int errCode { get; set; }
        public string errMsg { get; set; }
        /// <summary>
        /// 总电子券条数
        /// </summary>
        public int count { get; set; }
        public List<DLYYCouponModelData> data { get; set; }
    }
    public class DLYYCouponModelData
    {
        /// <summary>
        /// 电子券号
        /// </summary>
        public string cardCode { get; set; }
        /// <summary>
        /// 电子券余额
        /// </summary>
        public double balance { get; set; }
        /// <summary>
        /// 电子券面额
        /// </summary>
        public double amount { get; set; }
        /// <summary>
        /// 电子券启用时间
        /// </summary>
        public string startTime { get; set; }
        /// <summary>
        /// 电子券截止时间
        /// </summary>
        public string endTime { get; set; }
        /// <summary>
        /// 电子券类型(A、B、C、D等)
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 电子券是否允许多次使用
        /// </summary>
        public string useType { get; set; }
        /// <summary>
        /// 0无效，1有效
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string name { get; set; }

        public string c_status { get; set; }
    }
}
