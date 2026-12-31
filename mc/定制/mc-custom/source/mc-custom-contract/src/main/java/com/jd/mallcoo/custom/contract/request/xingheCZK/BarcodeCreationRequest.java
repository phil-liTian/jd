package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class BarcodeCreationRequest extends BaseUserIdRequest {
    /**
     * 支付卡号列表
     */
    @ApiModelProperty(value = "CardNos")
    private List<String> cardNos;

    /**
     * 交易后是否通知标志位
     */
    @ApiModelProperty(value = "IsNotify")
    private String isNotify;

    /**
     * 生成条码的渠道
     */
    @ApiModelProperty(value = "PayChannel")
    private String payChannel;

    /**
     * 操作来源
     */
    @ApiModelProperty(value = "Source")
    private String source;

    public List<String> getCardNos() {
        return cardNos;
    }

    public void setCardNos(List<String> cardNos) {
        this.cardNos = cardNos;
    }

    public String getIsNotify() {
        return isNotify;
    }

    public void setIsNotify(String isNotify) {
        this.isNotify = isNotify;
    }

    public String getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(String payChannel) {
        this.payChannel = payChannel;
    }

    public String getSource() {
        return source;
    }

    public void setSource(String source) {
        this.source = source;
    }
}
