using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.User.Model
{
    /// <summary>
    /// 用户开卡事件 实体
    /// </summary>
    public class UserMallCardModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        ///// 商场id
        ///// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户UID[为0表示未绑定猫酷用户]
        /// </summary>
        public long UID { get; set; }
        ///// <summary>
        ///// 会员卡类型ID
        ///// </summary>
        public long? CardTypeID { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public int CardLevel { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 缓存积分
        /// </summary>
        public double CacheBonus { get; set; }

        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 积分(累计的)
        /// </summary>
        public double TotalBonus { get; set; }
        /// <summary>
        /// 消费总额
        /// </summary>
        public double TotalConsume { get; set; }

        /// <summary>
        /// 开卡时间
        /// </summary>
        public DateTime ApplyTime { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 是否来自第三方
        /// </summary>
        public bool IsFromThird { get; set; }
        /// <summary>
        /// 是否绑卡
        /// </summary>
        public bool IsBindCard { get; set; }
        /// <summary>
        /// 手机认证状态(词字段在2.0 版本中以迁至user表中，2.0发布后该字段废弃删除)
        /// </summary>
        public int AuthStatus { get; set; }
        /// <summary>
        /// 是否绑定到用户
        /// </summary>
        public bool IsBindUser { get; set; }
        /// <summary>
        /// 同步时间（第三方会员卡同步）
        /// </summary>
        public DateTime SyncTime { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1,电商：3}  28887|yos 平台开盒有礼  28888 | 酉无忌YOS用户邀请  28889|酉无忌YOD用户邀请  28899|酉无忌落地页用户注册开卡
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// BI同步数据时间
        /// </summary>
        public DateTime BISyncTime { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary> 
        public int Status { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public int? DataSource { get; set; }
        /// <summary>
        /// 是否集团商场激活方式开卡
        /// </summary>
        public bool IsActive { get; set; }
        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }
        /// <summary>
        /// 是否首次开卡
        /// </summary>
        public bool IsFirstCard { get; set; }
        /// <summary>
        /// 开卡来源商场ID
        /// </summary>
        public long SourceMallID { get; set; }
        /// <summary>
        /// 开卡来源商场名称
        /// </summary>
        public string SourceMallName { get; set; }


    }

    /// <summary>
    /// 酒鬼酒邀请开卡 事件 BusinessSourceData对象
    /// </summary>
    public class BusinessSourceData_MallCard
    {
        /// <summary>
        /// 邀请人ID 对应的Code 
        /// </summary>
        public string InviterCode { get; set; }
    }
}
