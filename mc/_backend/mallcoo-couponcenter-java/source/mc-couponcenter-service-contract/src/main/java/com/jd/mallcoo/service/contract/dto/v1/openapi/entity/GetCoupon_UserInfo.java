package com.jd.mallcoo.service.contract.dto.v1.openapi.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 用户信息实体-[多券领取接口]
 */
@ApiModel("用户信息实体-[多券领取接口]")
public class GetCoupon_UserInfo {

    @ApiModelProperty(value = "事务ID【非必传】", required = false)
    private String BussinessID;

    @ApiModelProperty(value = "追踪ID【必填】【不可重复】", required = true)
    private String TraceID;

    @ApiModelProperty(value = "投放ID【必填】", required = true)
    private String PICMID;

    @ApiModelProperty(value = "用户ID【必填】", required = true)
    private String OpenUserID;

    @ApiModelProperty(value = "用户姓名【选填】", required = false)
    private String UserName;

    @ApiModelProperty(value = "昵称【选填】", required = false)
    private String NickName;

    @ApiModelProperty(value = "会员卡号【选填】", required = false)
    private String CardNo;

    @ApiModelProperty(value = "手机号码【选填】", required = false)
    private String Mobile;

    public String getBussinessID() {
        return BussinessID;
    }

    public void setBussinessID(String bussinessID) {
        BussinessID = bussinessID;
    }

    public String getTraceID() {
        return TraceID;
    }

    public void setTraceID(String traceID) {
        TraceID = traceID;
    }

    public String getPICMID() {
        return PICMID;
    }

    public void setPICMID(String PICMID) {
        this.PICMID = PICMID;
    }

    public String getOpenUserID() {
        return OpenUserID;
    }

    public void setOpenUserID(String openUserID) {
        OpenUserID = openUserID;
    }

    public String getUserName() {
        return UserName;
    }

    public void setUserName(String userName) {
        UserName = userName;
    }

    public String getNickName() {
        return NickName;
    }

    public void setNickName(String nickName) {
        NickName = nickName;
    }

    public String getCardNo() {
        return CardNo;
    }

    public void setCardNo(String cardNo) {
        CardNo = cardNo;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }
}
