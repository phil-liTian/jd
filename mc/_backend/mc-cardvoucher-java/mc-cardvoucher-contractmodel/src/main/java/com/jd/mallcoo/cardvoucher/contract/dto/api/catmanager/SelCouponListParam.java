package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 查询券列表所需参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class SelCouponListParam extends BaseParam {

    /**
     * 商户ID【选传】
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID【选传】")
    private Long shopID;

    /**
     * 用户ID 【与商场对应】
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID 【与商场对应】")
    private Long userID;

    /**
     * 第几页
     */
    @JsonProperty("pageIndex")
    @Schema(description = "第几页")
    private Integer pageIndex;

    /**
     * 每页数据
     */
    @JsonProperty("pageSize")
    @Schema(description = "每页数据")
    private Integer pageSize;

    public SelCouponListParam() {
        this.pageIndex = 1;
        this.pageSize = 10;
    }
}
