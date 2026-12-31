using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetPointHistoryResponse : BaseResponse<PointHistory>
    {
    }
    public class PointHistory : BaseResponseDate
    {
        public long RecordCount { get; set; }
        public List<PointRecord> PointRecords { get; set; }
    }
    public class PointRecord
    {
        //public double ChangePoint { get; set; }
        //public double AvailblePoint { get; set; }
        //public long OperationType { get; set; }
        //public string TenantName { get; set; }
        //public string PointDate { get; set; }
        //public string ChangeTime { get; set; }
        //public string BusinessUnit { get; set; }

        public string CreateTime { get; set; }//10077：修改返回值日期展示（2021.11.08）

        /// <summary>
        /// 积分记录编号
        /// </summary>
        public string PointRecordId { get; set; }

        /// <summary>
        /// 积分方向
        /// </summary>
        public int DirectionCode { get; set; }

        /// <summary>
        /// 积分变动值
        /// </summary>
        public int ChangePoint { get; set; }

        /// <summary>
        /// 积分操作类型
        /// </summary>
        public int OperationType { get; set; }

        /// <summary>
        /// 积分生效日期
        /// </summary>
        public string PointDate { get; set; }

        /// <summary>
        /// 积分失效日期
        /// </summary>
        public string ExpireDate { get; set; }

        /// <summary>
        /// 消费商户
        /// </summary>
        public string TenantName { get; set; }

        /// <summary>
        /// 促销活动编号
        /// </summary>
        public string PromotionId { get; set; }

        /// <summary>
        /// 促销活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 积分变动时间
        /// </summary>
        public string ChangeTime { get; set; }

        /// <summary>
        /// 本笔积分可用值
        /// </summary>
        public int AvailblePoint { get; set; }

        /// <summary>
        /// 商场编号
        /// </summary>
        public int MallId { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string BusinessUnit { get; set; }


    }
}
