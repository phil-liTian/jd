package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 系统功能选项VM
 */
@Data
@Schema(description = "系统功能选项VM")
public class SysFuncOptionVM {

    /**
     * 轻应用系统功能
     * <p>枚举类型: MSysfunctionList</p>
     */
    @JsonProperty("MSysfunction")
    @Schema(description = "轻应用系统功能")
    private Integer mSysfunction;

    /**
     * 系统功能名称
     */
    @JsonProperty("Name")
    @Schema(description = "系统功能名称")
    private String name;

    /**
     * 系统功能Code
     */
    @JsonProperty("Code")
    @Schema(description = "系统功能Code")
    private String code;

    /**
     * 系统功能类型
     * <p>枚举类型: SysfuncOptionType</p>
     */
    @JsonProperty("OptionType")
    @Schema(description = "系统功能类型")
    private Integer optionType;

    /**
     * 系统功能url
     */
    @JsonProperty("Url")
    @Schema(description = "系统功能url")
    private String url;

    /**
     * 系统功能类型(Type)为js事件时的具体事件：wxscan|微信扫一扫,scanIntegral|扫码积分，photoIntegral|拍照积分
     * <p>枚举类型: MJsEvent</p>
     */
    @JsonProperty("JsEvent")
    @Schema(description = "系统功能类型(Type)为js事件时的具体事件")
    private Integer jsEvent;

    /**
     * 系统功能所属站点
     * <p>枚举类型: LappSite</p>
     */
    @JsonProperty("Site")
    @Schema(description = "系统功能所属站点")
    private Integer site;

    /**
     * 下级系统功能列表
     */
    @JsonProperty("ChildrenList")
    @Schema(description = "下级系统功能列表")
    private List<SysFuncOptionVM> childrenList;
}
