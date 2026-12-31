package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-12-03
 */
public class AddCommunityLabelRequest extends BaseMallIDRequest {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID", name = "ID")
    @JsonProperty("ID")
    private Long id;
    /**
     * 标签名称
     */
    @JsonProperty(value = "Name")
    private String name;
    /**
     * 1，大标签
     * 2.小标签
     */
    @JsonProperty(value = "Type")
    private int type;
    /**
     * 有效期
     * 单位：天
     */
    @JsonProperty(value = "Validity")
    private int  validity;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public int getValidity() {
        return validity;
    }

    public void setValidity(int validity) {
        this.validity = validity;
    }
}
