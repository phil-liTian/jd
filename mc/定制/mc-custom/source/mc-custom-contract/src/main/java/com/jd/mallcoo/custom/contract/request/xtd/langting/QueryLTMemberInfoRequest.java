package com.jd.mallcoo.custom.contract.request.xtd.langting;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * @author liuxiaoqing45
 * @date 2023-04-12
 */
public class QueryLTMemberInfoRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "朗廷用户")
    private String ltToken;

    public String getLtToken() {
        return ltToken;
    }

    public void setLtToken(String ltToken) {
        this.ltToken = ltToken;
    }
}
