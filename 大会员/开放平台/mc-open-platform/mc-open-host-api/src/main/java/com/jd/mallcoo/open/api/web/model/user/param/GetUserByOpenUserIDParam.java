package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * [通过用户ID获取用户信息接口]参数
 *
 * @author converted from C#
 */
@Data
public class GetUserByOpenUserIDParam {
    /**
     * 用户在当前应用下的唯一标识(相当于用户ID)
     */
    @JsonProperty("OpenUserID")
    private String openUserID;
}
