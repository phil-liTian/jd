package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetCouponRuleList_Out;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 获取券模板集合 出参
 */
@Data
@Schema(description = "获取券模板集合出参")
public class GetCouponRuleListModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 实体集合
     */
    @JsonProperty("GetCouponRuleOutList")
    @Schema(description = "实体集合")
    private List<GetCouponRuleList_Out> getCouponRuleOutList;
}
