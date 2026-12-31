package com.jd.mallcoo.mp.mp.contract.response.ics;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 智能客服账号DTO
 * 对应 .NET IcsAccount 实体
 *
 * @author mallcoo
 */
@Data
@Schema(description = "智能客服账号信息")
public class IcsAccountDto {

    @JsonProperty("ID")
    @Schema(description = "主键ID")
    private Long id;

    @Schema(description = "机器人链接")
    private String robotUrl;

    @Schema(description = "机器人ID")
    private String robotId;

    @Schema(description = "机器人租户ID")
    private String robotTenantId;

    @Schema(description = "租户管理员账号")
    private String tenantAdmin;

    @Schema(description = "租户管理员账号密码")
    private String tenantPassword;

    @Schema(description = "同步状态 0|未同步 1|完成 2|同步中")
    private Integer syncStatus;

    @Schema(description = "同步时间")
    private LocalDateTime syncTime;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "商场名称")
    private String mallName;

    @Schema(description = "应用类型")
    private Integer appType;

    @Schema(description = "机器人类型")
    private Integer robotType;

    @JsonProperty("CreatorID")
    @Schema(description = "创建人id")
    private Long creatorID;

    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("UpdatorID")
    @Schema(description = "更新者id")
    private Long updatorID;

    @Schema(description = "更新者")
    private String updator;

    @Schema(description = "更新日期")
    private LocalDateTime updateTime;

    @Schema(description = "创建日期")
    private LocalDateTime createTime;

    @Schema(description = "账号状态")
    private Integer status;

    @Schema(description = "删除状态")
    private Boolean isDel;
}
