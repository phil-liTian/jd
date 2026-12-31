package com.jd.mallcoo.custom.contract.response.xingheCZK;

import io.swagger.annotations.ApiModelProperty;

public class CardNewPresentResponse {

    @ApiModelProperty(value = "赠送成功")
    private Boolean presentSuccess;

    @ApiModelProperty(value = "赠送时效（小时）")
    private Integer transferValidity;

    @ApiModelProperty(value = "转赠记录编号")
    private String recordNo;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public Boolean getPresentSuccess() {
        return presentSuccess;
    }

    public void setPresentSuccess(Boolean presentSuccess) {
        this.presentSuccess = presentSuccess;
    }

    public Integer getTransferValidity() {
        return transferValidity;
    }

    public void setTransferValidity(Integer transferValidity) {
        this.transferValidity = transferValidity;
    }
}
