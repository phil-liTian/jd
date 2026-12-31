package com.jd.paas.custom.mp.contract.request.xadyc;

import io.swagger.annotations.ApiModelProperty;


public class IdRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "业务数据id")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    protected boolean validategt0 = false;

    protected void setValidategt0() {

    }

    @Override
    public String validate() {
        setValidategt0();
        if (validategt0) {
            if (id <= 0) {
                return "Id错误";
            }
        } else {

            if (id < 0) {
                return "Id错误";
            }
        }
        return null;
    }
}
