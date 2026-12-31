package com.jd.mallcoo.mp.mp.contract.response.mallgroup;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 集团DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "集团")
public class MallGroupDTO {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("Name")
    @Schema(description = "组织名称")
    private String name;

    @JsonProperty("ENName")
    @Schema(description = "英文名称")
    private String enName;

    @JsonProperty("Address")
    @Schema(description = "地址")
    private String address;

    @JsonProperty("City")
    @Schema(description = "所在城市")
    private String city;

    @JsonProperty("District")
    @Schema(description = "所在区县")
    private String district;

    @JsonProperty("Telphone")
    @Schema(description = "联系电话")
    private String telphone;

    @JsonProperty("Logo")
    @Schema(description = "LOGO")
    private String logo;

    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

    @JsonProperty("ProjectType")
    @Schema(description = "项目类型 1|单项目 2|集团项目")
    private Integer projectType;

    @JsonProperty("CRMType")
    @Schema(description = "集团CRM类型")
    private Integer crmType;

    @JsonProperty("PrivateCRMGroupID")
    @Schema(description = "私有化CRM集团id")
    private Long privateCRMGroupID;

    @JsonProperty("GroupBonusType")
    @Schema(description = "集团会员积分模式")
    private Integer groupBonusType;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("StatusDesc")
    @Schema(description = "状态描述")
    private String statusDesc;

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

    @JsonProperty("ProjectConfigID")
    @Schema(description = "集团商场（商场集团关系表）信息ID")
    private Long projectConfigID;
}