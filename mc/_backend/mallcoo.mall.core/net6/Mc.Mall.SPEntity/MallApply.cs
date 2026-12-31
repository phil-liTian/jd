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
    /// 商场申请
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallApply : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商场类型（1.正式，2.测试）
        /// </summary>
        public int MallType { get; set; }

        /// <summary>
        /// 商场英文名称
        /// </summary>
        public string MallEnName { get; set; }

        /// <summary>
        /// 商场省份
        /// </summary>
        public string MallProvince { get; set; }

        /// <summary>
        /// 商场省份
        /// </summary>
        public long MallProvinceID { get; set; }

        /// <summary>
        /// 商场所在城市
        /// </summary>
        public string MallCity { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        public long MallCityID { get; set; }

        /// <summary>
        /// 商场所在地址
        /// </summary>
        public string MallAddress { get; set; }
        /// <summary>
        /// 商场所在区县
        /// </summary>
        public string MallDistrict { get; set; }

        /// <summary>
        /// 所在区县ID
        /// </summary>
        public long MallDistrictID { get; set; }

        /// <summary>
        /// 地图坐标
        /// </summary>
        public Loc Location;

        /// <summary>
        /// 地图缩放级别
        /// </summary>
        public int MapZoom;

        /// <summary>
        ///商场LOGO
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        ///商场客服电话
        /// </summary>
        public string MallTelphone { get; set; }

        /// <summary>
        /// 商场管理员帐号
        /// </summary>
        public string MallCMSUser { get; set; }

        /// <summary>
        /// 商场管理员电话
        /// </summary>
        public string MallCMSTelphone { get; set; }

        /// <summary>
        /// 公司名称
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// 公司所在省份
        /// </summary>
        public long CompanyProvinceID { get; set; }

        /// <summary>
        /// 公司所在城市
        /// </summary>
        public string CompanyCity { get; set; }

        /// <summary>
        /// 公司所在城市
        /// </summary>
        public long CompanyCityID { get; set; }

        /// <summary>
        /// 公司所在地址
        /// </summary>
        public string CompanyAddress { get; set; }

        /// <summary>
        /// 公司所在区县
        /// </summary>
        public string CompanyDistrict { get; set; }

        /// <summary>
        /// 公司所在区县ID
        /// </summary>
        public long CompanyDistrictID { get; set; }

        /// <summary>
        /// 公司联系人电话
        /// </summary>
        public string CompanyTelphone { get; set; }

        /// <summary>
        /// 公司联系邮箱
        /// </summary>
        public string CompanyEmail { get; set; }

        /// <summary>
        /// 公司联系人
        /// </summary>
        public string CompanyContact { get; set; }

        /// <summary>
        /// 公司联系人QQ
        /// </summary>
        public string CompanyQQ { get; set; }

        /// <summary>
        /// 合同信息
        /// </summary>
        public string Contract { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplyTime { get; set; }
        /// <summary>
        /// 申请人
        /// </summary>
        public string Applyer { get; set; }
        /// <summary>
        /// 申请人ID
        /// </summary>
        public long ApplyerID { get; set; }
        /// <summary>
        /// 审核人ID
        /// </summary>
        public long AuditerID { get; set; }
        /// <summary>
        /// 审核人
        /// </summary>
        public string Auditer { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AuditTime { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public ApplyState ApplyState { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 更新人ID
        /// </summary>
        public long UpdatorID { get; set; }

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
        /// /// </summary>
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


        #endregion

        #region  项目集团信息
        /// <summary>
        /// 项目类型 1|单项目  2|集团项目
        /// </summary>
        public int ProjectType { get; set; }
        /// <summary>
        /// 所属集团ID
        /// </summary>
        public long? GroupID { get; set; }
        /// <summary>
        /// 所属集团ID对应的集团类型
        /// </summary>
        public CRMType? GroupIDType { get; set; }
        /// <summary>
        /// 所属集团ID对应的会员积分模式
        /// </summary>
        public GroupBonusType GroupIDBonusType { get; set; }
        /// <summary>
        /// 新增集团名称(没有所属集团时需创建集团)
        /// </summary>
        public string AddGroupName { get; set; }
        /// <summary>
        /// 集团CRM类型
        /// </summary>
        public CRMType? GroupCRMType { get; set; }
        /// <summary>
        /// 私有化CRM集团ID
        /// </summary>
        public long? PrivateCRMGroupID { get; set; }
        /// <summary>
        /// 简介(可选)
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 私有化CRM项目id
        /// </summary>
        public long? PrivateCRMMallID { get; set; }
        /// <summary>
        /// 主数据系统项目id
        /// </summary>
        public string MainID { get; set; }
        /// <summary>
        /// 会员池ID
        /// </summary>
        //public long? UserBusinessMemberPoolID { get; set; }
        /// <summary>
        /// 积分池ID
        /// </summary>
        public long? UserBusinessBonusPoolID { get; set; }
        /// <summary>
        /// 会员积分池ID
        /// </summary>
        public long? UserBusinessMemberBonusPoolID { get; set; }
        /// <summary>
        /// 会员池或会员积分池 ID
        /// </summary>
        public long? MemberBonusOrMemberPoolID { get; set; }
        /// <summary>
        /// 会员池名称
        /// </summary>
        public string UserBusinessMemberPoolName { get; set; }
        /// <summary>
        /// 积分池名称
        /// </summary>
        public string UserBusinessBonusPoolName { get; set; }
        /// <summary>
        /// 会员积分池名称
        /// </summary>
        public string UserBusinessMemberBonusPoolName { get; set; }
        
        /// <summary>
        /// 集团会员积分模式
        /// </summary>
        public GroupBonusType GroupBonusType { get; set; }

        /// <summary>
        /// 业务池类型;1 | 会员、积分合并业务池  2|会员、积分单独业务池
        /// </summary>
        public int? BusinessPoolType { get; set; }



        #endregion

        public MallApply()
        {
            Location = new Loc();
            MapZoom = 12;//默认缩放级别
            MallType = 1;
        }

    }

    /// <summary>
    /// 地理位置类
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Loc
    {
        /// <summary>
        ///经度
        /// </summary>
        public double longitude;

        /// <summary>
        ///纬度
        /// </summary>
        public double latitude;

        /// <summary>
        /// 
        /// </summary>
        public Loc()
        { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="longitude">经度</param>
        /// <param name="latitude">纬度</param>
        public Loc(double longitude, double latitude)
        {
            this.latitude = latitude;
            this.longitude = longitude;
        }
    }

}
