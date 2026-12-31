package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场信息审核
 */
@Data
@Schema(description = "商场信息审核请求")
public class AuditInfoRequest {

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
     * 1|单项目  2|集团项目
     */
    @JsonProperty("ProjectType")
    @Schema(description = "1|单项目  2|集团项目")
    private Integer projectType;

    /**
     * 所属集团ID
     */
    @JsonProperty("GroupID")
    @Schema(description = "所属集团ID")
    private Long groupID;

    /**
     * 新增集团名称(没有所属集团时需创建集团)
     */
    @JsonProperty("AddGroupName")
    @Schema(description = "新增集团名称(没有所属集团时需创建集团)")
    private String addGroupName;

    /**
     * 集团CRM类型
     */
    @JsonProperty("GroupCRMType")
    @Schema(description = "集团CRM类型")
    private Integer groupCRMType;

    /**
     * 私有化CRM集团编号
     */
    @JsonProperty("PrivateCRMGroupID")
    @Schema(description = "私有化CRM集团编号")
    private Long privateCRMGroupID;

    /**
     * 简介(可选)
     */
    @JsonProperty("Desc")
    @Schema(description = "简介(可选)")
    private String desc;

    /**
     * 私有化CRM项目id
     */
    @JsonProperty("PrivateCRMMallID")
    @Schema(description = "私有化CRM项目id")
    private Long privateCRMMallID;

    /**
     * 主数据系统项目id
     */
    @JsonProperty("MainID")
    @Schema(description = "主数据系统项目id")
    private String mainID;

    /**
     * 会员池ID
     */
    @JsonProperty("UserBusinessMemberPoolID")
    @Schema(description = "会员池ID")
    private Long userBusinessMemberPoolID;

    /**
     * 积分池ID
     */
    @JsonProperty("UserBusinessBonusPoolID")
    @Schema(description = "积分池ID")
    private Long userBusinessBonusPoolID;

    /**
     * 会员积分池ID
     */
    @JsonProperty("UserBusinessMemberBonusPoolID")
    @Schema(description = "会员积分池ID")
    private Long userBusinessMemberBonusPoolID;

    /**
     * 会员池或会员积分池 ID
     */
    @JsonProperty("MemberBonusOrMemberPoolID")
    @Schema(description = "会员池或会员积分池 ID")
    private Long memberBonusOrMemberPoolID;

    /**
     * 会员池名称
     */
    @JsonProperty("UserBusinessMemberPoolName")
    @Schema(description = "会员池名称")
    private String userBusinessMemberPoolName;

    /**
     * 积分池名称
     */
    @JsonProperty("UserBusinessBonusPoolName")
    @Schema(description = "积分池名称")
    private String userBusinessBonusPoolName;

    /**
     * 会员积分池名称
     */
    @JsonProperty("UserBusinessMemberBonusPoolName")
    @Schema(description = "会员积分池名称")
    private String userBusinessMemberBonusPoolName;

    /**
     * 集团会员积分模式
     */
    @JsonProperty("GroupBonusType")
    @Schema(description = "集团会员积分模式")
    private Integer groupBonusType;

    /**
     * 业务池类型 1|会员、积分合并业务池  2|会员积分单独业务池
     */
    @JsonProperty("BusinessPoolType")
    @Schema(description = "业务池类型 1|会员、积分合并业务池  2|会员积分单独业务池")
    private Integer businessPoolType;
}
