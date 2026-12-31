package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * 选择多券为一组数据
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "选择多券为一组数据")
public class SelCouponParam extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 券选择表ID
     */
    @JsonProperty("CatOptID")
    @Schema(description = "券选择表ID")
    private Long catOptID;

    /**
     * 是否长时效二维码
     */
    @JsonProperty("IsLTQrCode")
    @Schema(description = "是否长时效二维码")
    private Boolean isLTQrCode = false;

    /**
     * 短时效分钟
     */
    @JsonProperty("Minutes")
    @Schema(description = "短时效分钟")
    private Integer minutes = 10;

    /**
     * 选券
     */
    @JsonProperty("OptCouponList")
    @Schema(description = "选券")
    private List<OptCouponParam> optCouponList = new ArrayList<>();

    /**
     * 是否是商场用户:默认是
     */
    @JsonProperty("IsSPMallUser")
    @Schema(description = "是否是商场用户:默认是")
    private Boolean isSPMallUser = true;

    /**
     * 如果是商家用户时传
     */
    @JsonProperty("ShopID")
    @Schema(description = "如果是商家用户时传")
    private Long shopID;

    /**
     * 商家名称(商家用户时传递)
     */
    @JsonProperty("ShopName")
    @Schema(description = "商家名称(商家用户时传递)")
    private String shopName;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 用户Name
     */
    @JsonProperty("UserName")
    @Schema(description = "用户Name")
    private String userName;
}
