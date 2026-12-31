package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.Date;

/**
 * 消费扣减积分参数
 */
@Data
public class SubtractConsumeScoreParam {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 事务ID
     */
    @JsonProperty("TransID")
    private String transID;

    /**
     * 扣减积分数量
     */
    @JsonProperty("Score")
    private Double score;

    /**
     * 扣减时间
     */
    @JsonProperty("SubtractTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date subtractTime;

    /**
     * 扣减方 1:商场 2:商户
     */
    @JsonProperty("Deduction")
    private Integer deduction;

    /**
     * 猫酷商户ID
     */
    @JsonProperty("McShopID")
    private Long mcShopID;

    /**
     * CRM商户ID
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 开发者商户ID
     */
    @JsonProperty("DevShopID")
    private String devShopID;

    /**
     * 原因
     */
    @JsonProperty("Reason")
    private String reason;
}
