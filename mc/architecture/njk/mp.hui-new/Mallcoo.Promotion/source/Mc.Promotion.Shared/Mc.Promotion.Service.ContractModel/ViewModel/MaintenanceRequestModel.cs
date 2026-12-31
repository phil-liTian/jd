using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel.ViewModel
{
    /// <summary>
    /// 批量导入数据
    /// </summary>
    public class MaintenanceRequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 区域名称
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 维保开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 维保结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 上线时间
        /// </summary>
        public DateTime? OnlineTime { get; set; }

        /// <summary>
        /// 维保周期
        /// </summary>
        public long Period { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string LinkMan { get; set; }

        /// <summary>
        /// 联系人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 联系人邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 项目等级
        /// </summary>
        public string Grade { get; set; }

        /// <summary>
        /// 运维人员
        /// </summary>
        public string Maintenancer { get; set; }

        /// <summary>
        /// 运营人员
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 维保金额
        /// </summary>
        public long Amount { get; set; }
    }
}
