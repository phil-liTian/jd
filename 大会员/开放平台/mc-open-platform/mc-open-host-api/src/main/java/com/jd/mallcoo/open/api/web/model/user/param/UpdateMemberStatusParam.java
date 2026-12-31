package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 更新会员状态接口参数
 */
@Data
public class UpdateMemberStatusParam {
    /**
     * 第三方会员ID（crm会员ID）
     */
    @JsonProperty("ThirdPartyCardID")
    private String thirdPartyCardID;

    /**
     * 会员状态，默认-1（ -1|删除 ）
     */
    @JsonProperty("MallCardStatus")
    private Integer mallCardStatus;
}
