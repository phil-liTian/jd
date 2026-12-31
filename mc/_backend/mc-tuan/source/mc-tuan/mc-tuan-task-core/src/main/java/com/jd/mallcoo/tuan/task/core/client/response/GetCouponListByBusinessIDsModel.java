package com.jd.mallcoo.tuan.task.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.task.core.client.dto.GetCouponListByBusinessIDsOut;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;
import java.util.Map;

/**
 * 根据事务ID集合获取对应的卡券集合 出参
 */
public class GetCouponListByBusinessIDsModel {

    @Schema(description = "实体集合 Key：BusinessID，Value：其对应的券信息集合")
    @JsonProperty("GetCouponListByBusinessIDsDic")
    private Map<String, List<GetCouponListByBusinessIDsOut>> getCouponListByBusinessIDsDic;

    public Map<String, List<GetCouponListByBusinessIDsOut>> getGetCouponListByBusinessIDsDic() {
        return getCouponListByBusinessIDsDic;
    }

    public void setGetCouponListByBusinessIDsDic(Map<String, List<GetCouponListByBusinessIDsOut>> getCouponListByBusinessIDsDic) {
        this.getCouponListByBusinessIDsDic = getCouponListByBusinessIDsDic;
    }
}