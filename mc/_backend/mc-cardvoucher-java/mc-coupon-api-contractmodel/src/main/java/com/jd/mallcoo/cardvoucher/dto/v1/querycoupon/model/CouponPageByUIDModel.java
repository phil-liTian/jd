package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.CouponPageByUIDOut;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 根据UID查询该用户所有指定的券
 */
@Data
public class CouponPageByUIDModel {

    /**
     * 实体集合
     */
    @JsonProperty("CouponPageByUIDList")
    @Schema(description = "实体集合")
    private List<CouponPageByUIDOut> couponPageByUIDList;

    /**
     * 符合当前查询条件的总条数
     */
    @JsonProperty("Count")
    @Schema(description = "符合当前查询条件的总条数")
    private Long count;
}
