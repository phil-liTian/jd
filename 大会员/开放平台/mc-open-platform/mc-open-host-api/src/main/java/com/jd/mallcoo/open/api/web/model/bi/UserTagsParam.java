package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 用户标签参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UserTagsParam {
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
     * 开放用户ID
     */
    @JsonProperty("OpenUserID")
    private String openUserID;

    /**
     * 是否分组
     */
    @JsonProperty("IsGroup")
    private Boolean isGroup;
}
