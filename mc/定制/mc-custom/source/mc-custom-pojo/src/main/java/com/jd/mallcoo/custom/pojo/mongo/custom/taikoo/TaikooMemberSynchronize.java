package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import cn.hutool.core.date.DateTime;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

@Document(collection = "TaikooMemberSynchronize")
public class TaikooMemberSynchronize extends BaseIDEntity {
    /**
     * 记录编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    @Field("UserID")
    private long userID;

    @Field("Mobile")
    private String mobile;

    @Field("NickName")
    private String nickName;

    @Field("Partner")
    private String partner;

    @Field("CardTypeID")
    private Long cardTypeID;

    @Field("AmGrade")
    private String amGrade;

    @Field("Gender")
    private Integer gender;

//    @JsonFormat(pattern = "yyyy-MM-dd")
    @Field("Birthday")
    private DateTime birthday;

    @Field("Province")
    private String province;

    @Field("City")
    private String city;

    @Field("Districts")
    private String districts;


    /**
     * 1 执行成功
     * 2 开卡失败
     * 3 升级失败
     * 4 保级失败
     * 5 打标签失败
     * 6 有效期到期降级失败
     * 7 更新会员信息失败
     */
    @Field("Status")
    private Integer status;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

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

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }


    public DateTime getBirthday() {
        return birthday;
    }

    public void setBirthday(DateTime birthday) {
        this.birthday = birthday;
    }

    public String getProvince() {
        return province;
    }

    public void setProvince(String province) {
        this.province = province;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getDistricts() {
        return districts;
    }

    public void setDistricts(String districts) {
        this.districts = districts;
    }
}
