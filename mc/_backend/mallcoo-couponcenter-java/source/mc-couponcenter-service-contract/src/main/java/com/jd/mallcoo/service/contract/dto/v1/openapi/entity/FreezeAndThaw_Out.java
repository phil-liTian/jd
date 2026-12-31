package com.jd.mallcoo.service.contract.dto.v1.openapi.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券冻结/解冻接口返回Entity
 */
@ApiModel("券冻结/解冻接口返回Entity")
public class FreezeAndThaw_Out {

    @ApiModelProperty(value = "券名称", required = false)
    private String Name;

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "使用状态（单券状态）（UseCouponState）", required = false)
    private int UseState;

    @ApiModelProperty(value = "当前券操作结果（ClientCode.APIClientCode）", required = false)
    private int Code;

    @ApiModelProperty(value = "当前券操作结果描述", required = false)
    private String Message;

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int useState) {
        UseState = useState;
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int code) {
        Code = code;
    }

    public String getMessage() {
        return Message;
    }

    public void setMessage(String message) {
        Message = message;
    }
}
