package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotEmpty;
import java.util.List;

/**
 * 批量编辑消费小票请求
 */
@ApiModel(value = "批量编辑消费小票请求")
public class BatchEditReceiptRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "小票详情列表", required = true)
    @NotEmpty(message = "小票详情列表不能为空")
    private List<ReceiptDetailInfo> receiptDetails;

    @ApiModelProperty(value = "录入Id")
    private String enterId;

    @ApiModelProperty(value = "用户ID")
    private Long userId;

    @ApiModelProperty(value = "手机号")
    private String mobile;

    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    @ApiModelProperty(value = "小票活动ID")
    private Long receiptActivityId;

    @ApiModelProperty(value = "小票活动名称")
    private String receiptActivityName;


    @ApiModelProperty(value = "礼宾台ID")
    private Long conciergeId;

    @ApiModelProperty(value = "礼宾台名称")
    private String conciergeName;

    @ApiModelProperty(value = "活动分类ID")
    private Long classifyId;

    public Long getClassifyId() {
        return classifyId;
    }

    public void setClassifyId(Long classifyId) {
        this.classifyId = classifyId;
    }

    public Long getConciergeId() {
        return conciergeId;
    }

    public void setConciergeId(Long conciergeId) {
        this.conciergeId = conciergeId;
    }

    public String getConciergeName() {
        return conciergeName;
    }

    public void setConciergeName(String conciergeName) {
        this.conciergeName = conciergeName;
    }

    public List<ReceiptDetailInfo> getReceiptDetails() {
        return receiptDetails;
    }

    public void setReceiptDetails(List<ReceiptDetailInfo> receiptDetails) {
        this.receiptDetails = receiptDetails;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getReceiptActivityId() {
        return receiptActivityId;
    }

    public void setReceiptActivityId(Long receiptActivityId) {
        this.receiptActivityId = receiptActivityId;
    }

    public String getReceiptActivityName() {
        return receiptActivityName;
    }

    public void setReceiptActivityName(String receiptActivityName) {
        this.receiptActivityName = receiptActivityName;
    }

    public String getEnterId() {
        return enterId;
    }

    public void setEnterId(String enterId) {
        this.enterId = enterId;
    }
}