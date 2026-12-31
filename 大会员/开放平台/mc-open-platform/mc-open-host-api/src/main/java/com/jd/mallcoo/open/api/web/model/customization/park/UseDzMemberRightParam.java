package com.jd.mallcoo.open.api.web.model.customization.park;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 核销会员权益参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UseDzMemberRightParam {
    /**
     * 权益ID
     */
    @JsonProperty("RightID")
    private String rightID;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 车场编号
     */
    @JsonProperty("ParkCode")
    private String parkCode;
}
