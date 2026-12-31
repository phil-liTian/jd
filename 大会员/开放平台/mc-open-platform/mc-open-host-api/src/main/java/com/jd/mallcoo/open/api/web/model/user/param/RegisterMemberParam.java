package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.Date;

/**
 * 会员注册接口参数
 */
@Data
public class RegisterMemberParam {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 会员卡级id
     */
    @JsonProperty("CardTypeID")
    private String cardTypeId;

    /**
     * 会员卡级名称
     */
    @JsonProperty("CardTypeTitle")
    private String cardTypeTitle;

    /**
     * 注册时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date createTime;
}
