package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetCouponListByBusinessIDsOut;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;
import java.util.Map;

/**
 * 根据事务ID集合获取对应的卡券集合 出参
 */
@Data
@Schema(description = "根据事务ID集合获取对应的卡券集合出参")
public class GetCouponListByBusinessIDsModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 实体集合
     * Key：BusinessID，Value：其对应的券信息集合
     */
    @Schema(description = "实体集合，Key：BusinessID，Value：其对应的券信息集合")
    @JsonProperty("GetCouponListByBusinessIDsDic")
    private Map<String, List<GetCouponListByBusinessIDsOut>> getCouponListByBusinessIDsDic;
}
