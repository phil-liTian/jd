package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 运营管理视图模型
 */
@Data
@Schema(description = "运营管理视图模型")
public class OperationViewModel {

    /**
     * 自增主键
     */
    @JsonProperty("ID")
    @Schema(description = "自增主键")
    private Long id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    /**
     * 英文名称
     */
    @JsonProperty("ENName")
    @Schema(description = "英文名称")
    private String enName;

    /**
     * 地址
     */
    @JsonProperty("Address")
    @Schema(description = "地址")
    private String address;

    /**
     * 地图坐标
     */
    @JsonProperty("Location")
    @Schema(description = "地图坐标")
    private Object location;

    /**
     * 地图左上角坐标
     */
    @JsonProperty("MapTopLeftLoc")
    @Schema(description = "地图左上角坐标")
    private Object mapTopLeftLoc;

    /**
     * 地图右下角坐标
     */
    @JsonProperty("MapBottomRightLoc")
    @Schema(description = "地图右下角坐标")
    private Object mapBottomRightLoc;

    /**
     * 地图缩放级别
     */
    @JsonProperty("MapZoom")
    @Schema(description = "地图缩放级别")
    private int mapZoom;

    /**
     * 所在区县
     */
    @JsonProperty("District")
    @Schema(description = "所在区县")
    private String district;

    /**
     * 所在区县ID
     */
    @JsonProperty("DistrictID")
    @Schema(description = "所在区县ID")
    private Long districtID;

    /**
     * 联系电话
     */
    @JsonProperty("Telphone")
    @Schema(description = "联系电话")
    private String telphone;

    /**
     * LOGO
     */
    @JsonProperty("Logo")
    @Schema(description = "LOGO")
    private String logo;

    /**
     * 所在城市
     */
    @JsonProperty("City")
    @Schema(description = "所在城市")
    private String city;

    /**
     * 所在城市ID
     */
    @JsonProperty("CityID")
    @Schema(description = "所在城市ID")
    private Long cityID;

    /**
     * 城市等级
     */
    @JsonProperty("CityLevel")
    @Schema(description = "城市等级")
    private Integer cityLevel;

    /**
     * 所在省份
     */
    @JsonProperty("Province")
    @Schema(description = "所在省份")
    private String province;

    /**
     * 所在省份ID
     */
    @JsonProperty("ProvinceID")
    @Schema(description = "所在省份ID")
    private Long provinceID;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

    /**
     * 商城图片
     */
    @JsonProperty("Photo")
    @Schema(description = "商城图片")
    private String photo;

    /**
     * 是否上线
     */
    @JsonProperty("IsOnline")
    @Schema(description = "是否上线")
    private boolean isOnline;

    /**
     * 商场状态
     * <p>枚举类型: Status</p>
     */
    @JsonProperty("Status")
    @Schema(description = "商场状态")
    private Integer status;

    /**
     * 商场类型（1.正式，2.测试）
     */
    @JsonProperty("MallType")
    @Schema(description = "商场类型（1.正式，2.测试）")
    private int mallType;

    /**
     * 有效期（生效时间）
     */
    @JsonProperty("EffectTime")
    @Schema(description = "有效期（生效时间）")
    private LocalDateTime effectTime;

    /**
     * 有效期（失效时间）
     */
    @JsonProperty("ExpireTime")
    @Schema(description = "有效期（失效时间）")
    private LocalDateTime expireTime;

    /**
     * 楼层
     */
    @JsonProperty("FloorList")
    @Schema(description = "楼层")
    private List<Object> floorList;

    /**
     * 街区
     */
    @JsonProperty("BlockList")
    @Schema(description = "街区")
    private List<Object> blockList;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "记录创建时间")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @JsonProperty("CreatorID")
    @Schema(description = "记录创建人ID")
    private Long creatorID;

    /**
     * 创建人
     */
    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "最后一次修改时间")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long updatorID;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;

    // region 集团组织结构

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    /**
     * 集团名称
     */
    @JsonProperty("GroupName")
    @Schema(description = "集团名称")
    private String groupName;

    /**
     * 子集团ID
     */
    @JsonProperty("SubGroupID")
    @Schema(description = "子集团ID")
    private Long subGroupID;

    /**
     * 子集团名称
     */
    @JsonProperty("SubGroupName")
    @Schema(description = "子集团名称")
    private String subGroupName;

    // endregion

    /**
     * 商场状态变更备注
     */
    @JsonProperty("Remark")
    @Schema(description = "商场状态变更备注")
    private String remark;

    // region 创建商场工单字段

    /**
     * 签约区域ID
     */
    @JsonProperty("SignAreaID")
    @Schema(description = "签约区域ID")
    private Long signAreaID;

    /**
     * 签约区域
     */
    @JsonProperty("SignAreaName")
    @Schema(description = "签约区域")
    private String signAreaName;

    /**
     * 签约城市片区ID
     */
    @JsonProperty("SignCityAreaID")
    @Schema(description = "签约城市片区ID")
    private Long signCityAreaID;

    /**
     * 签约片区
     */
    @JsonProperty("SignCityAreaName")
    @Schema(description = "签约片区")
    private String signCityAreaName;

    /**
     * 运营区域ID
     */
    @JsonProperty("AreaID")
    @Schema(description = "运营区域ID")
    private Long areaID;

    /**
     * 运营区域
     */
    @JsonProperty("AreaName")
    @Schema(description = "运营区域")
    private String areaName;

    /**
     * 城市片区ID
     */
    @JsonProperty("CityAreaID")
    @Schema(description = "城市片区ID")
    private Long cityAreaID;

    /**
     * 城市片区
     */
    @JsonProperty("CityAreaName")
    @Schema(description = "城市片区")
    private String cityAreaName;

    /**
     * 项目分级ID
     */
    @JsonProperty("ProjectTypeID")
    @Schema(description = "项目分级ID")
    private Long projectTypeID;

    /**
     * 项目分级
     */
    @JsonProperty("ProjectTypeName")
    @Schema(description = "项目分级")
    private String projectTypeName;

    /**
     * 项目能级ID
     */
    @JsonProperty("ProjectLevelID")
    @Schema(description = "项目能级ID")
    private Long projectLevelID;

    /**
     * 项目能级
     */
    @JsonProperty("ProjectLevelName")
    @Schema(description = "项目能级")
    private String projectLevelName;

    /**
     * 购买产品线
     */
    @JsonProperty("Products")
    @Schema(description = "购买产品线")
    private List<Long> products;

    /**
     * 其他产品描述
     */
    @JsonProperty("ProductDesc")
    @Schema(description = "其他产品描述")
    private String productDesc;

    /**
     * 商务经理
     */
    @JsonProperty("BusinessManager")
    @Schema(description = "商务经理")
    private String businessManager;

    /**
     * 项目经理
     */
    @JsonProperty("ProjectManager")
    @Schema(description = "项目经理")
    private String projectManager;

    /**
     * 客户经理
     */
    @JsonProperty("CustomerManager")
    @Schema(description = "客户经理")
    private String customerManager;

    /**
     * 客户负责人
     */
    @JsonProperty("Manager")
    @Schema(description = "客户负责人")
    private String manager;

    /**
     * 负责人职位
     */
    @JsonProperty("ManagerPosition")
    @Schema(description = "负责人职位")
    private String managerPosition;

    /**
     * 负责人电话
     */
    @JsonProperty("ManagerMobile")
    @Schema(description = "负责人电话")
    private String managerMobile;

    /**
     * 负责人邮箱
     */
    @JsonProperty("ManagerEmail")
    @Schema(description = "负责人邮箱")
    private String managerEmail;

    /**
     * 客户对接人
     */
    @JsonProperty("Contacts")
    @Schema(description = "客户对接人")
    private String contacts;

    /**
     * 对接人职位
     */
    @JsonProperty("ContactsPosition")
    @Schema(description = "对接人职位")
    private String contactsPosition;

    /**
     * 对接人电话
     */
    @JsonProperty("ContactsMobile")
    @Schema(description = "对接人电话")
    private String contactsMobile;

    /**
     * 对接人邮箱
     */
    @JsonProperty("ContactsEmail")
    @Schema(description = "对接人邮箱")
    private String contactsEmail;

    /**
     * 流失情况
     */
    @JsonProperty("Loss")
    @Schema(description = "流失情况")
    private Long loss;

    /**
     * 流失时间
     */
    @JsonProperty("LossTime")
    @Schema(description = "流失时间")
    private LocalDateTime lossTime;

    /**
     * 流失原因
     */
    @JsonProperty("LossReason")
    @Schema(description = "流失原因")
    private String lossReason;

    /**
     * 流失原因分类ID
     */
    @JsonProperty("LossTypeID")
    @Schema(description = "流失原因分类ID")
    private Integer lossTypeID;

    /**
     * 流失原因分类
     */
    @JsonProperty("LossType")
    @Schema(description = "流失原因分类")
    private String lossType;

    /**
     * 第三方供应商
     */
    @JsonProperty("ThirdSupplier")
    @Schema(description = "第三方供应商")
    private String thirdSupplier;

    /**
     * 服务到期时间
     */
    @JsonProperty("ServiceEndTime")
    @Schema(description = "服务到期时间")
    private LocalDateTime serviceEndTime;

    /**
     * 商场面积
     */
    @JsonProperty("MallArea")
    @Schema(description = "商场面积")
    private String mallArea;

    /**
     * 开业时间
     */
    @JsonProperty("OpenTime")
    @Schema(description = "开业时间")
    private LocalDateTime openTime;

    // endregion

    // region 维保信息

    /**
     * 维保状态
     * <p>枚举类型: MaintenanceStatus</p>
     */
    @JsonProperty("MaintenanceStatus")
    @Schema(description = "维保状态")
    private Integer maintenanceStatus;

    /**
     * 维保结束时间
     */
    @JsonProperty("MaintenanceEndTime")
    @Schema(description = "维保结束时间")
    private LocalDateTime maintenanceEndTime;

    /**
     * 区域ID值
     */
    @JsonProperty("MaintenanceAreaID")
    @Schema(description = "区域ID值")
    private Long maintenanceAreaID;

    /**
     * 是否开启紧急延期
     */
    @JsonProperty("MaintenanceIsEmergencyDelay")
    @Schema(description = "是否开启紧急延期")
    private boolean maintenanceIsEmergencyDelay;

    /**
     * 维保上线时间
     */
    @JsonProperty("MaintenanceOnlineTime")
    @Schema(description = "维保上线时间")
    private LocalDateTime maintenanceOnlineTime;

    /**
     * 续费情况
     */
    @JsonProperty("MaintenanceRenewal")
    @Schema(description = "续费情况")
    private String maintenanceRenewal;

    /**
     * 是否强制停用
     */
    @JsonProperty("MaintenanceIsForcedDisuse")
    @Schema(description = "是否强制停用")
    private boolean maintenanceIsForcedDisuse;

    // endregion
}
