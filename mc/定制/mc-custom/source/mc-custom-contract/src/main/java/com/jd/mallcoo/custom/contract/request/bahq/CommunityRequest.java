package com.jd.mallcoo.custom.contract.request.bahq;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Description 小区查询参数
 * @Author qianbingshun.1
 * @Date 2025/10/17 14:30
 **/
public class CommunityRequest extends BaseMallIDRequest {

    @ApiModelProperty("小区编码")
    private String communityCode;

    public String getCommunityCode() {
        return communityCode;
    }

    public void setCommunityCode(String communityCode) {
        this.communityCode = communityCode;
    }

}
