package com.jd.mallcoo.open.api.web.model.customization.user;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 通过OpenUserID获取用户信息参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetUserByOpenUserIDParam {

    /**
     * 开放用户ID
     */
    @JsonProperty("OpenUserID")
    private String openUserID;
}
