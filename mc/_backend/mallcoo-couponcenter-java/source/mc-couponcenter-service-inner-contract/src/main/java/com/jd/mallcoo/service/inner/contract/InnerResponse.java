package com.jd.mallcoo.service.inner.contract;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 内部接口返回
 */
@ApiModel("内部接口返回")
public class InnerResponse<T> {
    @ApiModelProperty(value = "API客户端代码", required = false)
    private int Code;

    @ApiModelProperty(value = "数据", required = false)
    private T Data;

    @ApiModelProperty(value = "消息", required = false)
    private String Message;

    public InnerResponse() {
        this.Code = 1;
        this.Message = "success";
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int Code) {
        this.Code = Code;
    }

    public T getData() {
        return Data;
    }

    public void setData(T Data) {
        this.Data = Data;
    }

    public String getMessage() {
        return Message;
    }

    public void setMessage(String Message) {
        this.Message = Message;
    }
}
