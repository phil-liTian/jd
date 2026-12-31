package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * 会员标签参数
 *
 * @author converted from C#
 */
@Data
public class AddMemberTagParam {
    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 标签ID列表
     */
    @JsonProperty("TagIDList")
    private List<Long> tagIDList;

    /**
     * 备注
     */
    @JsonProperty("Desc")
    private String desc;
}
