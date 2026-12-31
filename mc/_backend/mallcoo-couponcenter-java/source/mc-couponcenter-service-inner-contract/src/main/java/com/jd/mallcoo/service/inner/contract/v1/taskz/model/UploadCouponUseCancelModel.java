package com.jd.mallcoo.service.inner.contract.v1.taskz.model;

import java.util.List;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("核销回滚通知Model")
public class UploadCouponUseCancelModel extends UploadCardVoucherUseStatuModel {

    @ApiModelProperty(value = "核销回滚原因描述", required = false)
    private String CancelDesc;

    @ApiModelProperty(value = "撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）", required = false)
    private List<Integer> CancelTypeList;

    public String getCancelDesc() {
        return CancelDesc;
    }

    public void setCancelDesc(String CancelDesc) {
        this.CancelDesc = CancelDesc;
    }

    public List<Integer> getCancelTypeList() {
        return CancelTypeList;
    }

    public void setCancelTypeList(List<Integer> CancelTypeList) {
        this.CancelTypeList = CancelTypeList;
    }
}
