package com.jd.mallcoo.mp.pojo.entity.group;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mp.pojo.entity.Loc;
import com.jd.mallcoo.mp.pojo.entity.Floor;
import com.jd.mallcoo.mp.pojo.entity.Block;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商场
 */
@Data
@Document(collection = "Mall")
public class Mall implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    @Field("_id")
    private Long id;



    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 英文名称
     */
    @Field("ENName")
    private String enName;

    /**
     * 地址
     */
    @Field("Address")
    private String address;

    /**
     * 地图坐标
     */
    @Field("Location")
    private Loc location;

    /**
     * 地图左上角坐标
     */
    @Field("MapTopLeftLoc")
    private Loc mapTopLeftLoc;

    /**
     * 地图右下角坐标
     */
    @Field("MapBottomRightLoc")
    private Loc mapBottomRightLoc;

    /**
     * 地图缩放级别
     */
    @Field("MapZoom")
    private Integer mapZoom = 12;

    /**
     * 所在区县
     */
    @Field("District")
    private String district;

    /**
     * 所在区县ID
     */
    @Field("DistrictID")
    private Long districtID;

    /**
     * 联系电话
     */
    @Field("Telphone")
    private String telphone;

    /**
     * LOGO
     */
    @Field("Logo")
    private String logo;

    /**
     * 所在城市
     */
    @Field("City")
    private String city;

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    /**
     * 所在城市ID
     */
    @Field("CityID")
    private Long cityID;

    /**
     * 所在省份
     */
    @Field("Province")
    private String province;

    /**
     * 所在省份ID
     */
    @Field("ProvinceID")
    private Long provinceID;

    /**
     * 简介
     */
    @Field("Desc")
    private String desc;

    /**
     * 商城图片
     */
    @Field("Photo")
    private String photo;

    /**
     * 是否上线
     */
    @Field("IsOnline")
    private Boolean isOnline = false;

    /**
     * 商场状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 商场类型（1.正式，2.测试）
     */
    @Field("MallType")
    private Integer mallType = 1;

    /**
     * 有效期（生效时间）
     */
    @Field("EffectTime")
    private LocalDateTime effectTime;

    /**
     * 有效期（失效时间）
     */
    @Field("ExpireTime")
    private LocalDateTime expireTime;

    /**
     * 楼层
     */
    @Field("FloorList")
    private List<Floor> floorList;

    /**
     * 街区
     */
    @Field("BlockList")
    private List<Block> blockList;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 私有化CRM商场id
     */
    @Field("PrivateCRMMallID")
    private Long privateCRMMallID;

    /**
     * 主数据系统项目id
     */
    @Field("MainID")
    private String mainID;

    /**
     * 集团ID
     */
    @Field("GroupID")
    private Long groupID;

    /**
     * 集团名称
     */
    @Field("GroupName")
    private String groupName;

    /**
     * 子集团ID
     */
    @Field("SubGroupID")
    private Long subGroupID;

    /**
     * 子集团名称
     */
    @Field("SubGroupName")
    private String subGroupName;

    /**
     * 商场状态变更备注
     */
    @Field("Remark")
    private String remark;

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
     * 流失情况 1|未流失 2|已流失 3|潜在流失
     */
    @Field("Loss")
    private Long loss;

    /**
     * 流失时间
     */
    @Field("LossTime")
    private LocalDateTime lossTime;

    /**
     * 流失原因
     */
    @Field("LossReason")
    private String lossReason;

    /**
     * 流失原因分类 - 选择
     */
    @Field("LossTypeID")
    private Integer lossTypeID;

    /**
     * 流失原因分类 - 其他
     */
    @Field("LossType")
    private String lossType;

    /**
     * 第三方供应商
     */
    @Field("ThirdSupplier")
    private String thirdSupplier;

    /**
     * 服务到期时间
     */
    @Field("ServiceEndTime")
    private LocalDateTime serviceEndTime;

    /**
     * 商场面积
     */
    @Field("MallArea")
    private String mallArea;

    /**
     * 开业时间
     */
    @Field("OpenTime")
    private LocalDateTime openTime;

    /**
     * 维保状态
     */
    @Field("MaintenanceStatus")
    private Integer maintenanceStatus;

    /**
     * 维保结束时间
     */
    @Field("MaintenanceEndTime")
    private LocalDateTime maintenanceEndTime;

    /**
     * 区域ID值
     */
    @Field("MaintenanceAreaID")
    private Long maintenanceAreaID;

    /**
     * 是否开启紧急延期
     */
    @Field("MaintenanceIsEmergencyDelay")
    private Boolean maintenanceIsEmergencyDelay;

    /**
     * 维保上线时间
     */
    @Field("MaintenanceOnlineTime")
    private LocalDateTime maintenanceOnlineTime;

    /**
     * 续费情况
     */
    @Field("MaintenanceRenewal")
    private String maintenanceRenewal;

    /**
     * 是否强制停用
     */
    @Field("MaintenanceIsForcedDisuse")
    private Boolean maintenanceIsForcedDisuse;

    /**
     * 会员池ID
     */
    @Field("MemberPoolID")
    private Long memberPoolID;

    /**
     * 积分池ID
     */
    @Field("BonusPoolID")
    private Long bonusPoolID;

    public Mall() {
        this.location = new Loc();
        this.mapZoom = 12;
        this.mallType = 1;
        this.isOnline = false;
        this.createTime = LocalDateTime.now();
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
