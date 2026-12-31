package com.jd.mallcoo.custom.contract.response.xingheCZK;

import com.jd.mallcoo.custom.contract.dto.jinguanghua.TopImageModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

public class GetOrderStatusResponse {

    @ApiModelProperty(value = "订单状态")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    @ApiModelProperty(value = "广告图")
    private List<TopImageModel> successAdImageList;

    public List<TopImageModel> getSuccessAdImageList() {
        return successAdImageList;
    }

    public void setSuccessAdImageList(List<TopImageModel> successAdImageList) {
        this.successAdImageList = successAdImageList;
    }

    @ApiModelProperty(value = "实付金额")
    private BigDecimal payAmount;

    public BigDecimal getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(BigDecimal payAmount) {
        this.payAmount = payAmount;
    }
}
