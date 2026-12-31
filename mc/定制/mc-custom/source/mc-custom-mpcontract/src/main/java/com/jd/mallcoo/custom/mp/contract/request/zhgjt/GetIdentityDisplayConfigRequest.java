package com.jd.mallcoo.custom.mp.contract.request.zhgjt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 身份展示配置查询请求
 */
public class GetIdentityDisplayConfigRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "商场ID")
    public Long getMallID() {
        return super.getMallID();
    }
}
