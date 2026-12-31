package com.jd.mallcoo.custom.mp.contract.request.shangjia;

import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class UnbindingPlateNoRequest extends BaseIdRequest {

    @ApiModelProperty("照片URL")
    private String photo;

    @ApiModelProperty("备注")
    private String remark;

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
