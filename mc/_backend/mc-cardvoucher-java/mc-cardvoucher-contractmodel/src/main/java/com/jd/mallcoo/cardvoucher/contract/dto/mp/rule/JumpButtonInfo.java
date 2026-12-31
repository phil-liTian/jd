package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.sysfunction.SysfunctionResModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 跳转按钮 DTO（API 入参）
 * <p>
 * 对应实体: JumpButton，但额外包含 sysResInfo（系统资源创建信息）
 */
@Data
@Schema(description = "跳转按钮信息")
public class JumpButtonInfo {

    /** 显示按钮（true：显示，false：不显示） */
    @JsonProperty("Show")
    @Schema(description = "是否显示跳转按钮")
    private boolean show;

    /** 按钮名字 */
    @JsonProperty("Name")
    @Schema(description = "跳转按钮名称")
    private String name;

    /** 系统资源创建信息（用于创建跳转链接） */
    @JsonProperty("SysResInfo")
    @Schema(description = "系统资源创建信息")
    private SysfunctionResModel sysResInfo;
}