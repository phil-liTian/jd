using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.XGCoupon
{
    /// <summary>
    /// 西瓜券投放信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XGCouponPutIn : Repository.IEntity.IAutoIncr<long>
    {
        public XGCouponPutIn()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            PutInStatus = 1;
        }



        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        public string Channel { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 券模板名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 投放批次号
        /// </summary>
        public string PutInCode { get; set; }


        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }

        /// <summary>
        /// 品牌
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// 上架位置
        /// </summary>
        public string Localtion { get; set; }

        /// <summary>
        /// 售卖金额-为0则表示为免费券
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 是否全部商场
        /// </summary>
        public bool IsAllMall { get; set; }

        /// <summary>
        /// 核销商场
        /// </summary>
        public List<string> VerifyMallList { get; set; }

        /// <summary>
        /// 面值
        /// </summary>
        public decimal FaceValue { get; set; }

        /// <summary>
        /// 使用门槛
        /// </summary>
        public decimal UseThreshold { get; set; }

        /// <summary>
        /// 单人领取上线
        /// </summary>
        public int ReceiveOfSolo { get; set; }

        /// <summary>
        /// 单日领取上线
        /// </summary>
        public int ReceiveOfDaily { get; set; }

        /// <summary>
        /// 参与身份限制，参考“卡级代码表”sheet，只传代码不传中文，多个英文逗号隔开。
        /// </summary>
        public string CardLevel { get; set; }

        /// <summary>
        /// 可上架开始时间
        /// </summary>
        public DateTime SaleStartTime { get; set; }

        /// <summary>
        /// 可上架结束时间
        /// </summary>
        public DateTime SaleEndTime { get; set; }

        /// <summary>
        /// 可领取开始时间
        /// </summary>
        public DateTime ReceiveStartTime { get; set; }

        /// <summary>
        /// 可领取结束时间
        /// </summary>
        public DateTime ReceiveEndTime { get; set; }

        /// <summary>
        /// 到期时间计算：1.固定有效,2.自领取之日起有效
        /// </summary>
        public int UsePeriod { get; set; }

        /// <summary>
        /// 自领取多少小时内有效(单位:小时) , 只能传24的整数倍
        /// </summary>
        public int ExpiredAfterHours { get; set; }


        /// <summary>
        /// 可核销开始时间
        /// </summary>
        public DateTime? UseStartTime { get; set; }

        /// <summary>
        /// 可领取结束时间
        /// </summary>
        public DateTime? UseEndTime { get; set; }

        /// <summary>
        /// 温馨提示
        /// </summary>
        public string Tips { get; set; }

        /// <summary>
        /// 券详情说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 券是否自动回退
        /// </summary>
        public bool AutoRollBack { get; set; }

        /// <summary>
        /// 投放状态 1 待投放 2 已投放
        /// </summary>
        public int PutInStatus { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdateID { get; set; }
    }
}
