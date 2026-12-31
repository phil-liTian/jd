package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-21
 */
public class ServiceRegisterCategoryListRequest extends BasePageRequest {
    /**
     * 分类名称
     */
    @JsonProperty("Name")
    private String name;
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

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
