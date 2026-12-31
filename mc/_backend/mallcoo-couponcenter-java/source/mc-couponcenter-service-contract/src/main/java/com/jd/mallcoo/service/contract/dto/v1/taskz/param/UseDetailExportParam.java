package com.jd.mallcoo.service.contract.dto.v1.taskz.param;

import java.time.LocalDateTime;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 猫管家券核销列表导出参数
 */
@ApiModel("猫管家券核销列表导出参数")
public class UseDetailExportParam {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商户ID", required = false)
    private long ShopID;

    @ApiModelProperty(value = "核销时间开始", required = false)
    private LocalDateTime OperatorTimeBegin;

    @ApiModelProperty(value = "核销时间结束", required = false)
    private LocalDateTime OperatorTimeEnd;

    @ApiModelProperty(value = "使用状态（单券状态）", required = false)
    private int UseState; // Enum类型转换为int

    @ApiModelProperty(value = "核销方", required = false)
    private int Verification; // Enum类型转换为int

    @ApiModelProperty(value = "发送邮件", required = false)
    private String Email;

    // Getters and Setters
    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long ShopID) {
        this.ShopID = ShopID;
    }

    public LocalDateTime getOperatorTimeBegin() {
        return OperatorTimeBegin;
    }

    public void setOperatorTimeBegin(LocalDateTime OperatorTimeBegin) {
        this.OperatorTimeBegin = OperatorTimeBegin;
    }

    public LocalDateTime getOperatorTimeEnd() {
        return OperatorTimeEnd;
    }

    public void setOperatorTimeEnd(LocalDateTime OperatorTimeEnd) {
        this.OperatorTimeEnd = OperatorTimeEnd;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int UseState) {
        this.UseState = UseState;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int Verification) {
        this.Verification = Verification;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String Email) {
        this.Email = Email;
    }
}
