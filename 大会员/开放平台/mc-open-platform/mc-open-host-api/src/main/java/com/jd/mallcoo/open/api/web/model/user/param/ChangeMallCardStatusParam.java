package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 修改会员状态事件
 */
@Data
public class ChangeMallCardStatusParam {
    /**
     * 线下CRM会员关联ID
     */
    @JsonProperty("RefID")
    private String refID;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer status;

    /**
     * 备注
     */
    @JsonProperty("Remark")
    private String remark;
}
