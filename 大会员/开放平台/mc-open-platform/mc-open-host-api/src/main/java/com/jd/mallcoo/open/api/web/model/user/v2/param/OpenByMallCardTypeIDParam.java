package com.jd.mallcoo.open.api.web.model.user.v2.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * [会员卡-根据手机号码和会员的类型来开卡]参数
 *
 * @author converted from C#
 */
@Data
public class OpenByMallCardTypeIDParam {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * WXOpenID
     */
    @JsonProperty("WxOpenID")
    private String wxOpenID;

    /**
     * 猫酷会员类型
     */
    @JsonProperty("MallCardTypeID")
    private Long mallCardTypeID;

    /**
     * 用户信息
     */
    @JsonProperty("UserInfo")
    private String userInfo;

    /**
     * 数据来源
     */
    @JsonProperty("DataSource")
    private Integer dataSource;
}
