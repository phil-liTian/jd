using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.AppStore.Code;
using Mc.Mall.Enum;
using Mc.AppStore.Enum;

namespace Mc.AppStore.Entity
{
    /// <summary>
    /// 插件基础信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PluginOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        #region 插件基础信息
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 插件ID
        /// </summary>
        public long PID { get; set; }

        /// <summary>
        /// 插件名称
        /// </summary>
        public string PName { get; set; }

        /// <summary>
        /// 插件编号
        /// </summary>
        public string PSerialNo { get; set; }
        #endregion

        /// <summary>
        /// 是否试用
        /// </summary>
        public bool IsFree { get; set; }

        /// <summary>
        /// 是否系统应用
        /// </summary>
        public bool IsSys { get; set; }

        /// <summary>
        ///开始日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        ///结束日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 服务金额
        /// </summary>
        public double Price { get; set; }


        /// <summary>
        /// 金额备注
        /// </summary>
        public string PriceRemark { get; set; }


        /// <summary>
        /// 订单备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }


        #region 2017年5月31日 18:01:46新增
        /// <summary>
        /// 基础信息ID
        /// </summary>
        public long MallPluginID { get; set; }

        /// <summary>
        /// 合同编号
        /// </summary>
        public string ContractNo { get; set; }

        /// <summary>
        /// 合同备注
        /// </summary>
        public string ContractNoRemark { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus Status { get; set; }

        /// <summary>
        /// 订单状态变更备注
        /// </summary>
        public string OrderStatusRemark { get; set; }

        /// <summary>
        /// 付款流水
        /// </summary>
        public List<SettlementStruct> PaymentList { get; set; }

        /// <summary>
        /// 结算状态
        /// </summary>
        public SettlementStatus SettlementStatus { get; set; }

        /// <summary>
        /// 结算流水
        /// </summary>
        public List<SettlementStruct> SettlementList { get; set; }
        #endregion

        #region 辅助字段
        /// <summary>
        /// 是否续订
        /// </summary>
        [BsonIgnore]
        public bool IsReNew { get; set; }

        /// <summary>
        /// 是否连续续订
        /// </summary>
        [BsonIgnore]
        public bool IsContinue { get; set; }
        #endregion

        /// <summary>
        /// 插件类型ID
        /// </summary>
        public string PPlugInTypeID { get; set; }

        /// <summary>
        /// 插件类型名称
        /// </summary>
        public string PPlugInTypeName { get; set; }

        public PluginOrder()
        {
            IsFree = false;
            Status = OrderStatus.NoPayed;
            SettlementStatus = SettlementStatus.UnSettled;
        }
    }

    #region 流水明细
    /// <summary>
    /// 流水明细
    /// </summary>
    public class SettlementStruct
    {
        /// <summary>
        /// 标识
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 流水号
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人姓名
        /// </summary>
        public string Creator { get; set; }
    }
    #endregion

    #region 服务周期
    public class OrderServiceCycle : ServiceCycle
    {
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
    #endregion
}
