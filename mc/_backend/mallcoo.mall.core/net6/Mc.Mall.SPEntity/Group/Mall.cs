using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 商场
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Mall : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///英文名称
        /// </summary>
        public string ENName { get; set; }

        /// <summary>
        ///地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 地图坐标
        /// </summary>
        public Loc Location { get; set; }

        /// <summary>
        /// 地图左上角坐标
        /// </summary>
        public Loc MapTopLeftLoc { get; set; }

        /// <summary>
        /// 地图右下角坐标
        /// </summary>
        public Loc MapBottomRightLoc { get; set; }

        /// <summary>
        /// 地图缩放级别
        /// </summary>
        public int MapZoom;

        /// <summary>
        /// 所在区县
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 所在区县ID
        /// </summary>
        public long DistrictID { get; set; }

        /// <summary>
        ///联系电话
        /// </summary>
        public string Telphone { get; set; }

        /// <summary>
        ///LOGO
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        ///所在城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所在城市ID
        /// </summary>
        public long CityID { get; set; }

        /// <summary>
        /// 所在省份
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所在省份
        /// </summary>
        public long ProvinceID { get; set; }

        /// <summary>
        /// 简介  
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        ///商城图片
        /// </summary>        
        public string Photo { get; set; }

        /// <summary>
        /// 是否上线
        /// </summary>
        public bool IsOnline { get; set; }

        /// <summary>
        /// 商场状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 商场类型（1.正式，2.测试）
        /// </summary>
        public int MallType { get; set; }

        /// <summary>
        /// 有效期（生效时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EffectTime { get; set; }

        /// <summary>
        /// 有效期（失效时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireTime { get; set; }

        /// <summary>
        ///楼层
        /// </summary>
        public List<Floor> FloorList { get; set; }

        /// <summary>
        ///街区
        /// </summary>
        public List<Block> BlockList { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 私有化CRM商场id
        /// </summary>
        public long PrivateCRMMallID { get; set; }
        /// <summary>
        /// 主数据系统项目id
        /// </summary>
        public string MainID { get; set; }

        #region 集团组织结构
        /// <summary>
        /// 集团ID
        /// </summary>
        public long? GroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long? SubGroupID { get; set; }
        /// <summary>
        /// 子集团名称
        /// </summary>
        public string SubGroupName { get; set; }

        #endregion

        /// <summary>
        /// 商场状态变更备注
        /// </summary>
        public string Remark { get; set; }

        #region  创建商场工单 字段

        /// <summary>
        /// 签约区域ID
        /// </summary>
        public long? SignAreaID { get; set; }

        /// <summary>
        /// 签约区域
        /// </summary>
        public string SignAreaName { get; set; }

        /// <summary>
        /// 签约城市片区ID
        /// </summary>
        public long? SignCityAreaID { get; set; }

        /// <summary>
        /// 签约城市片区
        /// </summary>
        public string SignCityAreaName { get; set; }

        /// <summary>
        /// 运营区域ID
        /// </summary>
        public long? AreaID { get; set; }

        /// <summary>
        /// 运营区域
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// 运营城市片区ID
        /// </summary>
        public long? CityAreaID { get; set; }

        /// <summary>
        /// 运营城市片区
        /// </summary>
        public string CityAreaName { get; set; }

        /// <summary>
        /// 项目分级ID
        /// </summary>
        public long? ProjectTypeID { get; set; }
        /// <summary>
        /// 项目分级
        /// </summary>
        public string ProjectTypeName { get; set; }

        /// <summary>
        /// 项目能级ID       
        /// </summary>
        public long? ProjectLevelID { get; set; }

        /// <summary>
        /// 项目能级       
        /// </summary>
        public string ProjectLevelName { get; set; }

        /// <summary>
        /// 购买产品线 
        /// </summary>
        public List<long> Products { get; set; }

        /// <summary>
        /// 其他产品描述
        /// </summary>
        public string ProductDesc { get; set; }

        /// <summary>
        /// 商务经理
        /// </summary>
        public string BusinessManager { get; set; }

        /// <summary>
        /// 项目经理
        /// </summary>
        public string ProjectManager { get; set; }

        /// <summary>
        /// 客户经理
        /// </summary>
        public string CustomerManager { get; set; }

        /// <summary>
        /// 客户负责人
        /// </summary>
        public string Manager { get; set; }

        /// <summary>
        /// 负责人职位
        /// </summary>
        public string ManagerPosition { get; set; }

        /// <summary>
        /// 负责人电话
        /// </summary>
        public string ManagerMobile { get; set; }

        /// <summary>
        /// 负责人邮箱
        /// </summary>
        public string ManagerEmail { get; set; }

        /// <summary>
        /// 客户对接人
        /// </summary>
        public string Contacts { get; set; }

        /// <summary>
        /// 对接人职位
        /// </summary>
        public string ContactsPosition { get; set; }

        /// <summary>
        /// 对接人电话
        /// </summary>
        public string ContactsMobile { get; set; }

        /// <summary>
        /// 对接人邮箱
        /// </summary>
        public string ContactsEmail { get; set; }

        /// <summary>
        /// 流失情况 1|未流失 2|已流失 3|潜在流失
        /// </summary>
        public long? Loss { get; set; }

        /// <summary>
        /// 流失时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LossTime { get; set; }

        /// <summary>
        /// 流失原因
        /// </summary>
        public string LossReason { get; set; }


        /// <summary>
        /// 流失原因分类 - 选择
        /// </summary>
        public int? LossTypeID { get; set; }

        /// <summary>
        /// 流失原因分类 -其他
        /// </summary>
        public string LossType { get; set; }

        /// <summary>
        /// 第三方供应商
        /// </summary>
        public string ThirdSupplier { get; set; }

        /// <summary>
        /// 服务到期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ServiceEndTime { get; set; }

        /// <summary>
        /// 商场面积
        /// </summary>
        public string MallArea { get; set; }

        /// <summary>
        /// 开业时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OpenTime { get; set; }


        #endregion

        #region 维保信息
        /// <summary>
        /// 维保状态
        /// </summary>
        public MaintenanceStatus MaintenanceStatus { get; set; }

        /// <summary>
        /// 维保结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime MaintenanceEndTime { get; set; }

        /// <summary>
        /// 区域ID值
        /// </summary>
        public long MaintenanceAreaID { get; set; }

        /// <summary>
        /// 是否开启紧急延期
        /// </summary>
        public bool MaintenanceIsEmergencyDelay { get; set; }

        /// <summary>
        /// 维保上线时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime MaintenanceOnlineTime { get; set; }

        /// <summary>
        /// 续费情况
        /// </summary>
        public string MaintenanceRenewal { get; set; }

        /// <summary>
        /// 是否强制停用
        /// </summary>
        public bool MaintenanceIsForcedDisuse { get; set; }

        /// <summary>
        /// 会员池ID
        /// </summary>
        public long? MemberPoolID { get; set; }

        /// <summary>
        /// 积分池ID
        /// </summary>
        public long? BonusPoolID { get; set; }

        #endregion

        /// <summary>
        /// 商场构造函数
        /// </summary>
        public Mall()
        {
            Location = new Loc();
            MapZoom = 12;//默认缩放级别
            MallType = 1;
            IsOnline = false;
            CreateTime = DateTime.Now;//BI统计
        }
    }

    /// <summary>
    /// 楼层实体类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Floor
    {
        /// <summary>
        /// 楼层编号
        /// </summary>
        public int ID;

        /// <summary>
        ///楼层
        /// </summary>
        public string Name;

        /// <summary>
        ///楼层业态，多个以/分隔
        /// </summary>
        public string Tag;

        /// <summary>
        /// 是否有停车场
        /// </summary>
        public bool IsHavePark;

        /// <summary>
        /// 是否有商户
        /// </summary>
        public bool IsHaveShop;

        /// <summary>
        /// 是否是入口楼层
        /// </summary>
        public bool IsEntrance;

        /// <summary>
        /// 构造函数
        /// </summary>
        public Floor()
        {
            IsHavePark = false;
            IsHaveShop = true;
            IsEntrance = false;
        }
    }

    /// <summary>
    /// 街区
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Block
    {
        /// <summary>
        ///街区编号
        /// </summary>
        public int ID;

        /// <summary>
        /// 街区名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 街区名称
        /// </summary>
        public string Description;

        /// <summary>
        /// 街区中心点
        /// </summary>
        public InnerLoc CenterLoc;

        /// <summary>
        /// 楼层列表
        /// </summary>
        public List<Floor> FloorList;
    }


    /// <summary>
    /// 室内定位坐标
    /// </summary>
    [BsonIgnoreExtraElements]
    public class InnerLoc
    {
        /// <summary>
        /// x轴
        /// </summary>
        public double X;
        /// <summary>
        /// y轴
        /// </summary>
        public double Y;

        /// <summary>
        /// 
        /// </summary>
        public InnerLoc() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public InnerLoc(double x, double y)
        {
            X = x;
            Y = y;
        }
    }
}
