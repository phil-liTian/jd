using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Group
{
    /// <summary>
    /// 拼团订单表Model
    /// </summary>
    public class GroupOrderSModel
    {
        /// <summary>
        /// 拼团订单ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 拼团订单编号
        /// </summary>
        public string GroupOrderNo { get; set; }

        /// <summary>
        /// 拼团活动ID
        /// </summary>
        public long GAID { get; set; }
       
        /// <summary>
        /// 拼团阶梯表ID
        /// </summary>
        public long GLadderID { get; set; }

        /// <summary>
        /// 拼团订单状态
        /// </summary>
        public GroupOrderStatus GroupOrderStatus { get; set; }

        /// <summary>
        /// 拟参团人数
        /// </summary>
        public long Size { get; set; }

        /// <summary>
        /// 剩余库存，剩余可参团人数
        /// </summary>
        public long RemainCount { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 拼团订单创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 拼团订单截止时间
        /// </summary>
        public DateTime EndTime { get; set; }
        
        /// <summary>
        /// 拼团参与列表
        /// </summary>
        public List<GroupJoinSModel> JoinList { get; set; }

        #region 团长信息，冗余字段

        /// <summary>
        /// 团长id
        /// </summary>
        public long LeaderID { get; set; }

        /// <summary>
        /// 团长用户名
        /// </summary>
        public string LeaderName { get; set; }

        /// <summary>
        /// 团长手机号
        /// </summary>
        public string LeaderMobile { get; set; }

        /// <summary>
        /// 团长头像
        /// </summary>
        public string LeaderAvatar { get; set; }

        #endregion

        #region 当前用户参团状态,冗余字段

        /// <summary>
        /// 当前用户参团类型
        /// </summary>
        public JoinType CurrentJoinType { get; set; }

        /// <summary>
        /// 当前用户参团状态
        /// </summary>
        public JoinStatus CurrentJoinStatus { get; set; }

        /// <summary>
        /// 交易单ID， 用于已参团后直接跳转到订单详情页面使用
        /// </summary>
        public long OrderTradeID { get; set; }

        #endregion
        
    }
}
