package com.jd.mallcoo.custom.mp.contract.response.taikoo;


import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

public class TaikooMemberSyncRes extends BaseDto {
    /**
     *
     */
    @ApiModelProperty(value = "记录编号")
    private String recordNo;

    @ApiModelProperty("用户ID")
    private long userID;

    @ApiModelProperty("手机号")
    private String mobile;

    @ApiModelProperty("昵称")
    private String nickName;

    @ApiModelProperty("合作方")
    private String partner;

    @ApiModelProperty("卡级")
    private Long cardTypeID;

    @ApiModelProperty("运通卡级")
    private String amGrade;

    @ApiModelProperty("性别")
    private Integer gender;

    /**
     * 1 执行成功
     * 2 开卡失败
     * 3 升级失败
     * 4 保级失败
     * 5 打标签失败
     */
    @ApiModelProperty("状态")
    private Integer status;

//    /**
//     * 日志
//     */
//    @ApiModelProperty(value = "Logs")
//    private List<OperateLog> logs;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getPartner() {
        return partner;
    }

    public void setPartner(String partner) {
        this.partner = partner;
    }

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getAmGrade() {
        return amGrade;
    }

    public void setAmGrade(String amGrade) {
        this.amGrade = amGrade;
    }

    public Integer getGender() {
        return gender;
    }

    public void setGender(Integer gender) {
        this.gender = gender;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

//    public List<OperateLog> getLogs() {
//        return logs;
//    }
//
//    public void setLogs(List<OperateLog> logs) {
//        this.logs = logs;
//    }
}
