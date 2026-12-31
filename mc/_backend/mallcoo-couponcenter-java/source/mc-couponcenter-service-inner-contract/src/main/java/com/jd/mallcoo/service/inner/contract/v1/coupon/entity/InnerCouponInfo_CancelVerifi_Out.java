package com.jd.mallcoo.service.inner.contract.v1.coupon.entity;

import java.time.LocalDateTime;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券核销撤销（进行核销撤销的券的结果） 内部返回
 */
@ApiModel("券核销撤销（进行核销撤销的券的结果） 内部返回")
public class InnerCouponInfo_CancelVerifi_Out {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "用户ID", required = false)
    private long UserID;

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "券ID", required = false)
    private long CVIID;

    @ApiModelProperty(value = "券模板ID", required = false)
    private long CVRID;

    @ApiModelProperty(value = "操作是否成功", required = false)
    private boolean IsSuccess;

    @ApiModelProperty(value = "撤销核销次数", required = false)
    private long CancelCount;

    @ApiModelProperty(value = "使用状态（单券状态）", required = false)
    private int UseState;

    @ApiModelProperty(value = "类型", required = false)
    private int Code;

    @ApiModelProperty(value = "操作描述", required = false)
    private String Msg;

    @ApiModelProperty(value = "卡券类型", required = false)
    private int Type;

    @ApiModelProperty(value = "卡券名称", required = false)
    private String Name;

    @ApiModelProperty(value = "手机号码", required = false)
    private String Mobile;

    @ApiModelProperty(value = "卡券副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "核销时间（如果已核销的话，则有核销时间）", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "券平台类别", required = false)
    private int PlatformType;

    public InnerCouponInfo_CancelVerifi_Out() {
        this.Code = 1; // Assuming APIClientCode.Success is 0
        this.Msg = "success";
    }

    // Getters and Setters

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public long getCVIID() {
        return CVIID;
    }

    public void setCVIID(long cVIID) {
        CVIID = cVIID;
    }

    public long getCVRID() {
        return CVRID;
    }

    public void setCVRID(long cVRID) {
        CVRID = cVRID;
    }

    public boolean getIsSuccess() {
        return IsSuccess;
    }

    public void setIsSuccess(boolean isSuccess) {
        IsSuccess = isSuccess;
    }

    public long getCancelCount() {
        return CancelCount;
    }

    public void setCancelCount(long cancelCount) {
        CancelCount = cancelCount;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int useState) {
        UseState = useState;
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int code) {
        Code = code;
    }

    public String getMsg() {
        return Msg;
    }

    public void setMsg(String msg) {
        Msg = msg;
    }

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public String getSubtitle() {
        return Subtitle;
    }

    public void setSubtitle(String subtitle) {
        Subtitle = subtitle;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        OperatorTime = operatorTime;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int platformType) {
        PlatformType = platformType;
    }
}
