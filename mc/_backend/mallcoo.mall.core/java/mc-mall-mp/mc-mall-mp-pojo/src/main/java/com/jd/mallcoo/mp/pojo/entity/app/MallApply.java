package com.jd.mallcoo.mp.pojo.entity.app;

import com.jd.mallcoo.mp.pojo.entity.Loc;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商场申请
 */
@Data
@Document(collection = "MallApply")
public class MallApply implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 商场类型（1.正式，2.测试）
     */
    @Field("MallType")
    private Integer mallType = 1;

    /**
     * 商场英文名称
     */
    @Field("MallEnName")
    private String mallEnName;

    /**
     * 商场省份
     */
    @Field("MallProvince")
    private String mallProvince;

    /**
     * 商场省份ID
     */
    @Field("MallProvinceID")
    private Long mallProvinceID;

    /**
     * 商场所在城市
     */
    @Field("MallCity")
    private String mallCity;

    /**
     * 城市ID
     */
    @Field("MallCityID")
    private Long mallCityID;

    /**
     * 商场所在地址
     */
    @Field("MallAddress")
    private String mallAddress;

    /**
     * 商场所在区县
     */
    @Field("MallDistrict")
    private String mallDistrict;

    /**
     * 所在区县ID
     */
    @Field("MallDistrictID")
    private Long mallDistrictID;

    /**
     * 地图坐标
     */
    @Field("Location")
    private Loc location;

    /**
     * 地图缩放级别
     */
    @Field("MapZoom")
    private Integer mapZoom = 12;

    /**
     * 商场LOGO
     */
    @Field("Logo")
    private String logo;

    /**
     * 商场客服电话
     */
    @Field("MallTelphone")
    private String mallTelphone;

    /**
     * 商场管理员帐号
     */
    @Field("MallCMSUser")
    private String mallCMSUser;

    /**
     * 商场管理员电话
     */
    @Field("MallCMSTelphone")
    private String mallCMSTelphone;

    /**
     * 公司名称
     */
    @Field("CompanyName")
    private String companyName;

    /**
     * 公司所在省份ID
     */
    @Field("CompanyProvinceID")
    private Long companyProvinceID;

    /**
     * 公司所在城市
     */
    @Field("CompanyCity")
    private String companyCity;

    /**
     * 公司所在城市ID
     */
    @Field("CompanyCityID")
    private Long companyCityID;

    /**
     * 公司所在地址
     */
    @Field("CompanyAddress")
    private String companyAddress;

    /**
     * 公司所在区县
     */
    @Field("CompanyDistrict")
    private String companyDistrict;

    /**
     * 公司所在区县ID
     */
    @Field("CompanyDistrictID")
    private Long companyDistrictID;

    /**
     * 公司联系人电话
     */
    @Field("CompanyTelphone")
    private String companyTelphone;

    /**
     * 公司联系邮箱
     */
    @Field("CompanyEmail")
    private String companyEmail;

    /**
     * 公司联系人
     */
    @Field("CompanyContact")
    private String companyContact;

    /**
     * 公司联系人QQ
     */
    @Field("CompanyQQ")
    private String companyQQ;

    /**
     * 合同信息
     */
    @Field("Contract")
    private String contract;

    /**
     * 备注
     */
    @Field("Remark")
    private String remark;

    /**
     * 申请时间
     */
    @Field("ApplyTime")
    private LocalDateTime applyTime;

    /**
     * 申请人
     */
    @Field("Applyer")
    private String applyer;

    /**
     * 申请人ID
     */
    @Field("ApplyerID")
    private Long applyerID;

    /**
     * 审核人ID
     */
    @Field("AuditerID")
    private Long auditerID;

    /**
     * 审核人
     */
    @Field("Auditer")
    private String auditer;

    /**
     * 审核时间
     */
    @Field("AuditTime")
    private LocalDateTime auditTime;

    /**
     * 审核状态
     */
    @Field("ApplyState")
    private Integer applyState;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 更新人
     */
    @Field("Updator")
    private String updator;

    /**
     * 更新人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 签约区域ID
     */
    @Field("SignAreaID")
    private Long signAreaID;

    /**
     * 签约区域
     */
    @Field("SignAreaName")
    private String signAreaName;

    /**
     * 签约城市片区ID
     */
    @Field("SignCityAreaID")
    private Long signCityAreaID;

    /**
     * 签约城市片区
     */
    @Field("SignCityAreaName")
    private String signCityAreaName;

    /**
     * 运营区域ID
     */
    @Field("AreaID")
    private Long areaID;

    /**
     * 运营区域
     */
    @Field("AreaName")
    private String areaName;

    /**
     * 运营城市片区ID
     */
    @Field("CityAreaID")
    private Long cityAreaID;

    /**
     * 运营城市片区
     */
    @Field("CityAreaName")
    private String cityAreaName;

    /**
     * 项目分级ID
     */
    @Field("ProjectTypeID")
    private Long projectTypeID;

    /**
     * 项目分级
     */
    @Field("ProjectTypeName")
    private String projectTypeName;

    /**
     * 项目能级ID
     */
    @Field("ProjectLevelID")
    private Long projectLevelID;

    /**
     * 项目能级
     */
    @Field("ProjectLevelName")
    private String projectLevelName;

    /**
     * 购买产品线
     */
    @Field("Products")
    private List<Long> products;

    /**
     * 其他产品描述
     */
    @Field("ProductDesc")
    private String productDesc;

    /**
     * 商务经理
     */
    @Field("BusinessManager")
    private String businessManager;

    /**
     * 项目经理
     */
    @Field("ProjectManager")
    private String projectManager;

    /**
     * 客户经理
     */
    @Field("CustomerManager")
    private String customerManager;

    /**
     * 客户负责人
     */
    @Field("Manager")
    private String manager;

    /**
     * 负责人职位
     */
    @Field("ManagerPosition")
    private String managerPosition;

    /**
     * 负责人电话
     */
    @Field("ManagerMobile")
    private String managerMobile;

    /**
     * 负责人邮箱
     */
    @Field("ManagerEmail")
    private String managerEmail;

    /**
     * 客户对接人
     */
    @Field("Contacts")
    private String contacts;

    /**
     * 对接人职位
     */
    @Field("ContactsPosition")
    private String contactsPosition;

    /**
     * 对接人电话
     */
    @Field("ContactsMobile")
    private String contactsMobile;

    /**
     * 对接人邮箱
     */
    @Field("ContactsEmail")
    private String contactsEmail;

    /**
     * 项目类型 1|单项目 2|集团项目
     */
    @Field("ProjectType")
    private Integer projectType;

    /**
     * 所属集团ID
     */
    @Field("GroupID")
    private Long groupID;

    /**
     * 所属集团ID对应的集团类型
     */
    @Field("GroupIDType")
    private Integer groupIDType;

    /**
     * 所属集团ID对应的会员积分模式
     */
    @Field("GroupIDBonusType")
    private Integer groupIDBonusType;

    /**
     * 新增集团名称(没有所属集团时需创建集团)
     */
    @Field("AddGroupName")
    private String addGroupName;

    /**
     * 集团CRM类型
     */
    @Field("GroupCRMType")
    private Integer groupCRMType;

    /**
     * 私有化CRM集团ID
     */
    @Field("PrivateCRMGroupID")
    private Long privateCRMGroupID;

    /**
     * 简介(可选)
     */
    @Field("Desc")
    private String desc;

    /**
     * 私有化CRM项目id
     */
    @Field("PrivateCRMMallID")
    private Long privateCRMMallID;

    /**
     * 主数据系统项目id
     */
    @Field("MainID")
    private String mainID;

    /**
     * 积分池ID
     */
    @Field("UserBusinessBonusPoolID")
    private Long userBusinessBonusPoolID;

    /**
     * 会员积分池ID
     */
    @Field("UserBusinessMemberBonusPoolID")
    private Long userBusinessMemberBonusPoolID;

    /**
     * 会员池或会员积分池 ID
     */
    @Field("MemberBonusOrMemberPoolID")
    private Long memberBonusOrMemberPoolID;

    /**
     * 会员池名称
     */
    @Field("UserBusinessMemberPoolName")
    private String userBusinessMemberPoolName;

    /**
     * 积分池名称
     */
    @Field("UserBusinessBonusPoolName")
    private String userBusinessBonusPoolName;

    /**
     * 会员积分池名称
     */
    @Field("UserBusinessMemberBonusPoolName")
    private String userBusinessMemberBonusPoolName;

    /**
     * 集团会员积分模式
     */
    @Field("GroupBonusType")
    private Integer groupBonusType;

    /**
     * 业务池类型;1 | 会员、积分合并业务池 2|会员、积分单独业务池
     */
    @Field("BusinessPoolType")
    private Integer businessPoolType;

    public MallApply() {
        this.location = new Loc();
        this.mapZoom = 12;
        this.mallType = 1;
    }
}
