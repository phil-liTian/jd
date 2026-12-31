package com.jd.mallcoo.mp.mp.contract.dto;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 抽奖、活动、优惠弹出 V2
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "抽奖、活动、优惠弹出")
public class InterfaceDataModelV2 {

    @Schema(description = "主键")
    private Long id;

    @Schema(description = "名称")
    private String name;

    @Schema(description = "类型ID")
    private int typeId;

    @Schema(description = "链接")
    private String url;

    @Schema(description = "类型")
    private String typeName;

    @Schema(description = "活动时间")
    private String ticketTime;

    @Schema(description = "展示时间")
    private String displayTime;

    @Schema(description = "是否报名")
    private String isSignUp;

    @Schema(description = "状态")
    private int status;
}
