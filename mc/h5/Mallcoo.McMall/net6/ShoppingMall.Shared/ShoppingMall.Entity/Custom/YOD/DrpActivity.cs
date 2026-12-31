using ShoppingMall.Enum.Custom;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 订单变更记录信息
    /// </summary>
    [Table("drp_activity")]
    public class DrpActivity : DrpEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        ///操作人ID
        /// </summary>
        [Column("user_id")]
        public long UserID { get; set; }

        /// <summary>
        /// 操作订单ID
        /// </summary>
        [Column("ref_id")]
        public long RefID { get; set; }

        /// <summary>
        /// 类型：1-订货单 | 2-库存返点单 | 3-分销订单
        /// </summary>
        [Column("ref_type")]
        public int RefType { get; set; }

        /// <summary>
        /// 操作前状态
        /// </summary>
        [Column("on_status")]
        public int OnStatus { get; set; }

        /// <summary>
        /// 操作后状态
        /// </summary>
        [Column("to_status")]
        public int ToStatus { get; set; }

        /// <summary>
        /// 操作
        /// </summary>
        [Column("action_id")]
        public DrpOrderActionType ActionID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DrpActivity() {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="refID"></param>
        /// <param name="onStatus"></param>
        /// <param name="toStatus"></param>
        /// <param name="actionID"></param>
        public DrpActivity(long userID, long refID,  int onStatus, int toStatus, DrpOrderActionType actionID)
        {
            UserID = userID;
            RefID = refID;
            RefType = 3;
            OnStatus = onStatus;
            ToStatus = toStatus;
            ActionID = actionID;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
