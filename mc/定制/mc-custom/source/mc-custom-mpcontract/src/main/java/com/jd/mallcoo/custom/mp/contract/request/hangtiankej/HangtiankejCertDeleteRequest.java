package com.jd.mallcoo.custom.mp.contract.request.hangtiankej;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;

import io.swagger.annotations.ApiModelProperty;

/**
 * 删除认证请求
 * @author JoyCode
 * @date 2025-03-11
 */
public class HangtiankejCertDeleteRequest extends BaseMallIDRequest implements ICustomValidate {

    @ApiModelProperty(value = "记录ID", required = true)
    @JsonProperty("id")
    private String id;

    @ApiModelProperty(value = "用户ID")
    @JsonProperty("userId")
    private Long userId;

    @ApiModelProperty(value = "认证类型：1-写字楼，2-酒店", required = true)
    @JsonProperty("type")
    private Integer type;

    @ApiModelProperty(value = "操作人ID", hidden = true)
    private Long operatorId;

    public Long getUserId() {
        return userId;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    @Override
    public String validate() {
        if (type == null) {
            return "认证类型不能为空";
        }
        if (type != 1 && type != 2) {
            return "认证类型只能为1（写字楼）或2（酒店）";
        }
        if (id == null || id.trim().isEmpty()) {
            return "认证记录ID不能为空";
        }
        return null;
    }
}