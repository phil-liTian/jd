package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 通过OpenUserID获取会员信息参数
 */
@Data
public class GetGetMemberByOpenUserIDParam {
    /**
     * 开放平台用户ID
     */
    @JsonProperty("OpenUserID")
    private String openUserID;
}
