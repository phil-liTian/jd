using Mc.CardVoucher.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 后台发券模板表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MPPutInCouponRule : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 后台发券模板ID
        /// </summary>
        public const string MPPICRID = "MPPICRID";

        #endregion

        /// <summary>
        /// 后台发券模板ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发券标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 投放对象
        /// </summary>
        public MPSendCouponObject PutInObject { get; set; }

        #region 投放会员对象相关参数

        /// <summary>
        /// 会员卡类型ID集合
        /// </summary>
        public List<long> CardTypeIDList { get; set; }

        /// <summary>
        /// 性别 [-1:全部] [0:不明的] [1:男] [2:女]
        /// </summary>
        public int Sex { get; set; }

        /// <summary>
        /// 是否全部年龄段
        /// </summary>
        public bool isAllAge { get; set; }

        /// <summary>
        /// 年龄段开始
        /// </summary>
        public int AgeBeng { get; set; }

        /// <summary>
        /// 年龄段结束
        /// </summary>
        public int AgeEnd { get; set; }

        #endregion

        #region 投放消费金额对象相关参数



        #endregion

        /// <summary>
        /// 是否立刻发送
        /// </summary>
        public bool? IsRightAway { get; set; }

        /// <summary>
        /// 定时发送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RightAwayTime { get; set; }

        /// <summary>
        /// 投放ID集合
        /// </summary>
        public List<MPPutInInfo> PICMList { get; set; }

        /// <summary>
        /// 投放状态
        /// </summary>
        public MPPutInState PutInState { get; set; }

        /// <summary>
        /// 投放开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PutInTimeBegin { get; set; }

        /// <summary>
        /// 投放结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PutInTimeEnd { get; set; }

        /// <summary>
        /// 总的需要发放的券数量
        /// </summary>
        public int SumSendCount { get; set; }

        /// <summary>
        /// 投放成功的数量
        /// </summary>
        public int SuccessCount { get; set; }

        /// <summary>
        /// 投放失败的数量
        /// </summary>
        public int FailCount { get; set; }

        /// <summary>
        /// 异常数据数量
        /// </summary>
        public int ExceptionCount { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 最后修改人名称
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改人时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        //为BI后台发券功能所加的字段：一个是卡券导入类型，一个是对应导入类型对应的描述(Code)，

        /// <summary>
        /// BI的Code
        /// </summary>
        public string ThirdCode { get; set; }

        /// <summary>
        /// 卡券推送类型（后台发券的渠道分类）
        /// </summary>
        public MpPutInCouponType ThirdType { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public MPPutInCouponRule()
        {
            CardTypeIDList = new List<long>();
            PICMList = new List<MPPutInInfo>();
            SuccessCount = 0;
            FailCount = 0;
            ExceptionCount = 0;
        }
    }

    /// <summary>
    /// 投放信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MPPutInInfo
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        [BsonElement(PutInCouponManage.PICMID)]
        public long PutInCouponManageID { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long CardVoucherID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public MPPutInInfo()
        {
            State = State.Normal;
        }
    }
}
