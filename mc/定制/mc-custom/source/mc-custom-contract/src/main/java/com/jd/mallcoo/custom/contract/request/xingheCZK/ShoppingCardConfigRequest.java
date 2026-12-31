package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class ShoppingCardConfigRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "查询类型:1-电子卡包协议说明; 2-支付顺序说明配置; 3-卡包支付说明; 4-绑卡指引; 5-卡详情 底部文案; 6-客服电话;")
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
