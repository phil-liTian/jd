package com.jd.mallcoo.open.api.web.model.coupon.v2.param;

import com.jd.mallcoo.open.api.web.model.coupon.entity.GetCouponUserInfo;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.ArrayList;
import java.util.List;

/**
 * [通过猫酷会员卡号发券]参数 V2
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SendByMallCardNoParamV2 {

    /**
     * 用户信息集合
     */
    @JsonProperty("UserList")
    private List<GetCouponUserInfo> userList = new ArrayList<>();
}
