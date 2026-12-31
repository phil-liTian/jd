package com.jd.mallcoo.open.api.web.model.coupon.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 通过OpenUserID查询用户所有券列表 入参
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetPageByOpenUIDParam {

    /**
     * 用户id(即openUID,必填)
     */
    @JsonProperty("OpenUserID")
    private String openUserID;

    /**
     * 券类型【选填(不填则默认传全部)】
     */
    @JsonProperty("CouponType")
    private Integer couponType = 0;

    /**
     * 券使用状态【选填(不填则默认为待使用)】
     * 3:待使用,2:已过期,1:已使用,5:已作废,0:全部)(备注:筛选券状态为正常,领取状态为已领取的券)
     */
    @JsonProperty("UseState")
    private Integer useState = 3;

    /**
     * 查询小于XX券ID的数据【必填】(首页则填写0)【分页查询这里传入的是上次请求返回结果中最小的那个券ID即可】
     */
    @JsonProperty("MinID")
    private Long minID;

    /**
     * 每页查询数量【选填(不传默认10条)】
     */
    @JsonProperty("PageSize")
    private Integer pageSize = 10;
}
