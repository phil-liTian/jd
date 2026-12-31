package com.jd.mallcoo.custom.mp.contract.request.zhgjt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 身份展示配置删除请求
 */
public class DeleteIdentityDisplayConfigRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "记录ID")
    private Long id;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
}
