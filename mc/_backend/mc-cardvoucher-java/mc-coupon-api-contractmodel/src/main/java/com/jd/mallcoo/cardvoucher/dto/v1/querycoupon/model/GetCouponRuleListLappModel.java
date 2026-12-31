package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetCouponRuleList_Lapp_Out;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 获取可以显示在前台的卡券模板集合【C端接口】出参
 */
@Data
@Schema(description = "获取可以显示在前台的卡券模板集合【C端接口】出参")
public class GetCouponRuleListLappModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 实体集合
     */
    @JsonProperty("GetCouponRuleList_LappOutList")
    @Schema(description = "实体集合")
    private List<GetCouponRuleList_Lapp_Out> getCouponRuleListLappOutList;
}
