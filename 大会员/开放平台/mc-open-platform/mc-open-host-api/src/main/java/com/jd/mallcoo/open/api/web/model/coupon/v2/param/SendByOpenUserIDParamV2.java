package com.jd.mallcoo.open.api.web.model.coupon.v2.param;

import com.jd.mallcoo.open.api.web.model.coupon.entity.GetCouponUserInfo;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.ArrayList;
import java.util.List;

/**
 * [通过用户ID发券接口]参数 V2
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SendByOpenUserIDParamV2 {

    /**
     * 用户信息集合
     */
    @JsonProperty("UserList")
    private List<GetCouponUserInfo> userList = new ArrayList<>();
}
