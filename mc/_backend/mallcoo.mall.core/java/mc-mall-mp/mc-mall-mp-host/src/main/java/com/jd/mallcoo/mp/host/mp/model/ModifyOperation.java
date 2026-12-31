package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 运营管理入参
 */
@Data
@Schema(description = "修改运营信息请求")
public class ModifyOperation {

    /**
     * ID
     */
    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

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
     * 流失原因分类-选择
     */
    @JsonProperty("LossTypeID")
    @Schema(description = "流失原因分类-选择")
    private Integer lossTypeID;

    /**
     * 流失原因分类-其他
     */
    @JsonProperty("LossType")
    @Schema(description = "流失原因分类-其他")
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
}
