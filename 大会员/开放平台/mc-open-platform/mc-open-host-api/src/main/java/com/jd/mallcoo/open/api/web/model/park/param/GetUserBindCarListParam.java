package com.jd.mallcoo.open.api.web.model.park.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 获取用户绑定车辆列表参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetUserBindCarListParam {

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 商场会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;
}
