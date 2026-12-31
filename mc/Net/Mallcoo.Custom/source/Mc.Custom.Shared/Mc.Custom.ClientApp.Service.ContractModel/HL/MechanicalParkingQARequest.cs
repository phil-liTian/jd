using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    /// <summary>
    /// 恒隆地锁会话
    /// </summary>
    public class MechanicalParkingQARequest: BaseMallIdRequest
    {
        /// <summary>
        /// 用户ID / 管理员用户ID / 操作员用户ID
        /// </summary>
        public string UserID { get; set; }
    }


    /// <summary>
    /// 获取订单关联会话内容
    /// </summary>
    public class GetMessageListRequest: BaseMallIdRequest
    {
        /// <summary>
        /// 机械车位订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string UserID { get; set; }


        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 一页返回的数量
        /// </summary>
        public int PageSize { get; set; }

    }

    /// <summary>
    /// 获取未完结订单，工单会话列表
    /// </summary>
    public class GetQAListRequest: MechanicalParkingQARequest
    {
        /// <summary>
        /// 发消息人类型 管理员获取，所有未完结订单 ; 操作员获取，自己名下未完结订单
        /// 0：用户
        /// 1：管理员
        /// 2：操作员
        /// </summary>
        public int ProduceType { get; set; }

    }
    /// <summary>
    /// 工单会话列表
    /// </summary>
    public class GetQAModel
    {
        /// <summary>
        /// 会话消息 ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 机械车位订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID 或 操作员工号 （猫管家 账号）
        /// </summary>
        public string UserID { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 已读列表，储存已读用户ID
        /// </summary>
        public List<string> ReadList { get; set; }

        /// <summary>
        /// 已读 未读（为空 则非本人发送消息）
        /// </summary>
        public string txtRead { get; set; }

        /// <summary>
        /// 发消息人类型
        /// 0：用户
        /// 1：管理员
        /// 2：操作员
        /// </summary>
        public int ProduceType { get; set; }

        /// <summary>
        /// 消息时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 消息时间
        /// </summary>
        public string CreateTimeStr
        {
            get
            {
                return CreateTime.ToString("yyyy年MM月dd日 HH:mm");
            }
        }
    }


    /// <summary>
    /// 发消息
    /// </summary>
    public class ParkingSendMessageRequest : BaseMallIdRequest
    {
        /// <summary>
        /// 机械车位订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID 或 操作员工号 （猫管家 账号）
        /// </summary>
        public string UserID { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 发消息人类型
        /// 0：用户
        /// 1：管理员
        /// 2：操作员
        /// </summary>
        public int ProduceType { get; set; }

    }




}
