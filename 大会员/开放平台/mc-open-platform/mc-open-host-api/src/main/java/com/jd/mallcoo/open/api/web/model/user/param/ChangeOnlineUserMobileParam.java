package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 修改线上会员手机号参数
 */
@Data
public class ChangeOnlineUserMobileParam {
    /**
     * 新手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 旧手机号
     */
    @JsonProperty("OldMobile")
    private String oldMobile;

    /**
     * 第三方CRM关联ID
     */
    @JsonProperty("RefID")
    private String refID;

    /**
     * 备注
     */
    @JsonProperty("Remark")
    private String remark;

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
