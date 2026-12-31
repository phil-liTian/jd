package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.client.mall.dto.request.SysResObj;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 系统功能请求
 */
@Data
@Schema(description = "系统功能请求")
public class SysfunctionRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 系统功能枚举
     *
     * <p>枚举类型: MSysfunctionList</p>
     */
    @JsonProperty("MSysfunction")
    @Schema(description = "系统功能枚举")
    private Integer mSysfunction;

    /**
     * 系统功能ID
     */
    @JsonProperty("ResID")
    @Schema(description = "系统功能ID")
    private Long resID;

    /**
     * 系统功能ID集合
     */
    @JsonProperty("ResIDList")
    @Schema(description = "系统功能ID集合")
    private List<Long> resIDList;

    /**
     * 要更新的集合
     *
     * <p>注: 原C#类型为 Service.ContractModel.SysfunctionResModel，暂用Object替代</p>
     */
    @JsonProperty("UpdateList")
    @Schema(description = "要更新的集合")
    private List<Object> updateList;

    /**
     * 资源对象
     */
    @JsonProperty("ResObj")
    @Schema(description = "资源对象")
    private SysResObj resObj;

    /**
     * 关键字
     */
    @JsonProperty("Keyword")
    @Schema(description = "关键字")
    private String keyword;

    /**
     * JS函数
     */
    @JsonProperty("JsFunc")
    @Schema(description = "JS函数")
    private String jsFunc;

    /**
     * 分类ID
     */
    @JsonProperty("CategoryId")
    @Schema(description = "分类ID")
    private Long categoryId;

    /**
     * 数据类型
     */
    @JsonProperty("DataType")
    @Schema(description = "数据类型")
    private Integer dataType;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    @Schema(description = "页码")
    private Integer pageIndex = 1;

    /**
     * 页大小
     */
    @JsonProperty("PageSize")
    @Schema(description = "页大小")
    private Integer pageSize = 10;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private Long shopID;

    /**
     * 商品库ID
     */
    @JsonProperty("ChannelID")
    @Schema(description = "商品库ID")
    private Long channelID;

    /**
     * 显示隐藏数据
     */
    @JsonProperty("ShowHide")
    @Schema(description = "显示隐藏数据")
    private Boolean showHide = true;
}
