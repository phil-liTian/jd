package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-12
 */
@ApiModel(value = "根据类型和mallID获取登记配置")
public class GetServiceRegisterConfigRequest extends BaseMallIDRequest {
    /**
     * 登记类型
     * 3：广播服务
     * 4：失物/拾捡
     */
    @ApiModelProperty(value = "登记类型(3：广播服务,4：失物/拾捡)")
    @JsonProperty("Type")
    private int type;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }
}
