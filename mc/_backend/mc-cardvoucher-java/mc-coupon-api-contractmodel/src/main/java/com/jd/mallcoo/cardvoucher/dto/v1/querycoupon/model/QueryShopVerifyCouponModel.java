package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.QueryShopVerifyCouponEntity;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * 查询当前商场可以使用的券列表 出参
 */
@Data
@Schema(description = "查询当前商场可以使用的券列表出参")
public class QueryShopVerifyCouponModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券列表
     */
    @JsonProperty("CouponList")
    @Schema(description = "卡券列表")
    private List<QueryShopVerifyCouponEntity> couponList;

    /**
     * 查询总数量
     */
    @JsonProperty("TotalCount")
    @Schema(description = "查询总数量")
    private Integer totalCount;

    /**
     * 默认构造函数
     */
    public QueryShopVerifyCouponModel() {
        couponList = new ArrayList<>();
    }
}
