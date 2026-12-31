package com.jd.mallcoo.cardvoucher.dto.v1.openapi.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.openapi.entity.GetCouponByUserAndShop_CouponInfo;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * 获取当前用户在特点商户下可以核销的券列表接口[返回结果]
 */
@Data
@Schema(description = "获取当前用户在特点商户下可以核销的券列表接口[返回结果]")
public class GetCouponByUserAndShopModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券详情集合
     */
    @JsonProperty("CouponInfoList")
    @Schema(description = "券详情集合")
    private List<GetCouponByUserAndShop_CouponInfo> couponInfoList;

    /**
     * 当前查询条件下的数据总数量
     */
    @JsonProperty("Count")
    @Schema(description = "当前查询条件下的数据总数量")
    private Integer count;

    public GetCouponByUserAndShopModel() {
        couponInfoList = new ArrayList<>();
    }
}
