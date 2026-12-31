package com.jd.mallcoo.open.api.web.model.mp;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 通过OpenUserID获取用户信息参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetMpUserByOpenUserIDParam {

    /**
     * 用户在当前应用下的唯一标识(相当于用户ID)
     */
    @JsonProperty("OpenUserID")
    private String openUserID;
}
