package com.jd.mallcoo.custom.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * 南京光环来宾楼 - 门票核销请求（对外接口）
 *
 * @author liuxiaoqing45
 */
public class VerifyTicketRequest extends BaseMallIDRequest {

    /**
     * 核销码内容（通常为订单号，扫码枪扫二维码得到）
     */
    @JsonProperty("QrCodeContent")
    @NotBlank(message = "核销码不能为空")
    @ApiModelProperty(value = "核销码内容（通常为订单号）", required = true)
    private String qrCodeContent;

    /**
     * 核销操作人（工作人员）账号或姓名
     */
    @JsonProperty("OperatorName")
    @ApiModelProperty(value = "核销操作人账号或姓名")
    private String operatorName;

    /**
     * 核销操作人ID（来自运营后台账号体系）
     */
    @JsonProperty("OperatorId")
    @ApiModelProperty(value = "核销操作人ID")
    private Long operatorId;

    public String getQrCodeContent() { return qrCodeContent; }
    public void setQrCodeContent(String qrCodeContent) { this.qrCodeContent = qrCodeContent; }

    public String getOperatorName() { return operatorName; }
    public void setOperatorName(String operatorName) { this.operatorName = operatorName; }

    public Long getOperatorId() { return operatorId; }
    public void setOperatorId(Long operatorId) { this.operatorId = operatorId; }
}