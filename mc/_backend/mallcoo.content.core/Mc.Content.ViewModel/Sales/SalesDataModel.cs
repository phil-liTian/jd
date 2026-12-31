using Mc.Content.Enum;
using Mc.Content.Enum.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ViewModel.Sales
{
    public class SalesDataModel
    {

        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }


        /// <summary>
        /// （收入）上报日期,唯一索引控制
        /// </summary>
        public DateTime IncomeDate { get; set; }

        /// <summary>
        /// （收入）上报总金额
        /// </summary>
        public double IncomeAmount { get; set; }

        /// <summary>
        /// （收入）上报总笔数
        /// </summary>
        public int IncomeCount { get; set; }


        /// <summary>
        /// 收银类型ID
        /// </summary>
        public long CashTypeID { get; set; }

        /// <summary>
        /// 收银类型
        /// </summary>
        public string CashType { get; set; }


        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 自定义编号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 楼层系统id
        /// </summary>
        public int FloorID;

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName;

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo;

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        public int CommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 单据
        /// </summary>
        public List<string> Photos { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public ApproveStatus ApproveStatus { get; set; }

        /// <summary>
        /// 自动审核 1|否  2|是
        /// </summary>
        public int AutoApproved { get; set; }



        /// <summary>
        /// 创建人ID（上传者）
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人（上传者）
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///审核时间
        /// </summary>
        public DateTime? ApproveTime { get; set; }

        /// <summary>
        ///审核人ID
        /// </summary>
        public long? ApproverID { get; set; }

        /// <summary>
        ///审核人
        /// </summary>
        public string Approver { get; set; }

        /// <summary>
        ///驳回原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        ///  修改人ID 
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 营业开始时间
        /// </summary>
        public TimeSpan? BusinessStartTime { get; set; }

        /// <summary>
        /// 营业结束时间
        /// </summary>
        public TimeSpan? BusinessEndTime { get; set; }
    }
}
