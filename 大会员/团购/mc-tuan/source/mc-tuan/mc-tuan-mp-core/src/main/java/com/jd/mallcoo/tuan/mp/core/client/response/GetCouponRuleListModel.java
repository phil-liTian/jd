package com.jd.mallcoo.tuan.mp.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * 获取券模板集合 出参
 */
@Data
public class GetCouponRuleListModel {

    /**
     * 实体集合
     */
    @JsonProperty("GetCouponRuleOutList")
    private List<GetCouponRuleListOut> getCouponRuleOutList;
}
