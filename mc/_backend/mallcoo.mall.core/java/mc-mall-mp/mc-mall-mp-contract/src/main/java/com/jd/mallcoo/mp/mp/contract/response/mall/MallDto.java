package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商场信息DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场信息")
public class MallDto {

    // 基础信息
    @JsonProperty("ID")
    @Schema(description = "商场ID")
    private Long id;

    @JsonProperty("Name")
    @Schema(description = "商场名称")
    private String name;

    @JsonProperty("ENName")
    @Schema(description = "英文名称")
    private String enName;

    @JsonProperty("Address")
    @Schema(description = "地址")
    private String address;

    @JsonProperty("Telphone")
    @Schema(description = "联系电话")
    private String telphone;

    @JsonProperty("Logo")
    @Schema(description = "Logo")
    private String logo;

    @JsonProperty("Photo")
    @Schema(description = "商城图片")
    private String photo;

    @JsonProperty("Province")
    @Schema(description = "所在省份")
    private String province;

    @JsonProperty("ProvinceID")
    @Schema(description = "所在省份ID")
    private Long provinceID;

    @JsonProperty("City")
    @Schema(description = "所在城市")
    private String city;

    @JsonProperty("CityID")
    @Schema(description = "所在城市ID")
    private Long cityID;

    @JsonProperty("District")
    @Schema(description = "所在区县")
    private String district;

    @JsonProperty("DistrictID")
    @Schema(description = "所在区县ID")
    private Long districtID;

    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

    // 状态信息
    @JsonProperty("IsOnline")
    @Schema(description = "是否上线")
    private Boolean isOnline;

    @JsonProperty("Status")
    @Schema(description = "商场状态")
    private Integer status;

    @JsonProperty("MallType")
    @Schema(description = "商场类型（1.正式，2.测试）")
    private Integer mallType;

    // 有效期
    @JsonProperty("EffectTime")
    @Schema(description = "有效期（生效时间）")
    private LocalDateTime effectTime;

    @JsonProperty("ExpireTime")
    @Schema(description = "有效期（失效时间）")
    private LocalDateTime expireTime;

    // 地图信息
    @JsonProperty("MapZoom")
    @Schema(description = "地图缩放级别")
    private Integer mapZoom;

    @JsonProperty("Location")
    @Schema(description = "地图坐标")
    private LocationDto location;

    // 楼层和街区
    @JsonProperty("FloorList")
    @Schema(description = "楼层列表")
    private List<FloorDto> floorList;

    @JsonProperty("BlockList")
    @Schema(description = "街区列表")
    private List<BlockDto> blockList;

    // 审计字段
    @JsonProperty("CreateTime")
    @Schema(description = "记录创建时间")
    private LocalDateTime createTime;

    @JsonProperty("CreatorID")
    @Schema(description = "记录创建人ID")
    private Long creatorID;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("UpdateTime")
    @Schema(description = "最后一次修改时间")
    private LocalDateTime updateTime;

    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long updatorID;

    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;

    // CRM相关
    @JsonProperty("PrivateCRMMallID")
    @Schema(description = "私有化CRM商场id")
    private Long privateCRMMallID;

    @JsonProperty("MainID")
    @Schema(description = "主数据系统项目id")
    private String mainID;

    // 集团信息
    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    @JsonProperty("GroupName")
    @Schema(description = "集团名称")
    private String groupName;

    @JsonProperty("SubGroupID")
    @Schema(description = "子集团ID")
    private Long subGroupID;

    @JsonProperty("SubGroupName")
    @Schema(description = "子集团名称")
    private String subGroupName;

    @JsonProperty("Remark")
    @Schema(description = "商场状态变更备注")
    private String remark;

    // 签约信息
    @JsonProperty("SignAreaID")
    @Schema(description = "签约区域ID")
    private Long signAreaID;

    @JsonProperty("SignAreaName")
    @Schema(description = "签约区域")
    private String signAreaName;

    @JsonProperty("SignCityAreaID")
    @Schema(description = "签约城市片区ID")
    private Long signCityAreaID;

    @JsonProperty("SignCityAreaName")
    @Schema(description = "签约城市片区")
    private String signCityAreaName;

    // 运营信息
    @JsonProperty("AreaID")
    @Schema(description = "运营区域ID")
    private Long areaID;

    @JsonProperty("AreaName")
    @Schema(description = "运营区域")
    private String areaName;

    @JsonProperty("CityAreaID")
    @Schema(description = "运营城市片区ID")
    private Long cityAreaID;

    @JsonProperty("CityAreaName")
    @Schema(description = "运营城市片区")
    private String cityAreaName;

    // 项目信息
    @JsonProperty("ProjectTypeID")
    @Schema(description = "项目分级ID")
    private Long projectTypeID;

    @JsonProperty("ProjectTypeName")
    @Schema(description = "项目分级")
    private String projectTypeName;

    @JsonProperty("ProjectLevelID")
    @Schema(description = "项目能级ID")
    private Long projectLevelID;

    @JsonProperty("ProjectLevelName")
    @Schema(description = "项目能级")
    private String projectLevelName;

    @JsonProperty("Products")
    @Schema(description = "购买产品线")
    private List<Long> products;

    @JsonProperty("ProductDesc")
    @Schema(description = "其他产品描述")
    private String productDesc;

    // 人员信息
    @JsonProperty("BusinessManager")
    @Schema(description = "商务经理")
    private String businessManager;

    @JsonProperty("ProjectManager")
    @Schema(description = "项目经理")
    private String projectManager;

    @JsonProperty("CustomerManager")
    @Schema(description = "客户经理")
    private String customerManager;

    @JsonProperty("Manager")
    @Schema(description = "客户负责人")
    private String manager;

    @JsonProperty("ManagerPosition")
    @Schema(description = "负责人职位")
    private String managerPosition;

    @JsonProperty("ManagerMobile")
    @Schema(description = "负责人电话")
    private String managerMobile;

    @JsonProperty("ManagerEmail")
    @Schema(description = "负责人邮箱")
    private String managerEmail;

    @JsonProperty("Contacts")
    @Schema(description = "客户对接人")
    private String contacts;

    @JsonProperty("ContactsPosition")
    @Schema(description = "对接人职位")
    private String contactsPosition;

    @JsonProperty("ContactsMobile")
    @Schema(description = "对接人电话")
    private String contactsMobile;

    @JsonProperty("ContactsEmail")
    @Schema(description = "对接人邮箱")
    private String contactsEmail;

    // 流失信息
    @JsonProperty("Loss")
    @Schema(description = "流失情况")
    private Long loss;

    @JsonProperty("LossTime")
    @Schema(description = "流失时间")
    private LocalDateTime lossTime;

    @JsonProperty("LossReason")
    @Schema(description = "流失原因")
    private String lossReason;

    @JsonProperty("LossTypeID")
    @Schema(description = "流失原因分类ID")
    private Integer lossTypeID;

    @JsonProperty("LossType")
    @Schema(description = "流失原因分类")
    private String lossType;

    // 第三方
    @JsonProperty("ThirdSupplier")
    @Schema(description = "第三方供应商")
    private String thirdSupplier;

    // 商场信息
    @JsonProperty("MallArea")
    @Schema(description = "商场面积")
    private String mallArea;

    @JsonProperty("OpenTime")
    @Schema(description = "开业时间")
    private LocalDateTime openTime;

    @JsonProperty("ServiceEndTime")
    @Schema(description = "服务到期时间")
    private LocalDateTime serviceEndTime;

    // 维保
    @JsonProperty("MaintenanceStatus")
    @Schema(description = "维保状态")
    private Integer maintenanceStatus;

    @JsonProperty("MaintenanceEndTime")
    @Schema(description = "维保结束时间")
    private LocalDateTime maintenanceEndTime;
}