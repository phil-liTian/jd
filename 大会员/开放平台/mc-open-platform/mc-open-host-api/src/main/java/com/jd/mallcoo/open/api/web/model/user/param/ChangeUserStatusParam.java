package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 修改用户状态参数
 */
@Data
public class ChangeUserStatusParam {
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
     * 状态
     */
    @JsonProperty("Status")
    private Integer status;

    /**
     * 修改人ID
     */
    @JsonProperty("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    private String updator;
}
