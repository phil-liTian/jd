package com.jd.mallcoo.custom.mp.contract.request.xinghePoint;


import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class SaveMonthRecordRemarkRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "Id")
    private String id;

    @ApiModelProperty(value = "备注信息")
    private String remark;


    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
