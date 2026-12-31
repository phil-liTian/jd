package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 提货卡 购卡/充值 登记表
 */
@Document(collection = "XHStoredNameRegistration")
public class XHStoredNameRegistration extends BaseIDEntity {

    /**
     * 登记编号 //关联值 充值表/购卡订单表
     */
    @Field(value = "RegistrationNo")
    private String registrationNo;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 充值 - 提货卡号
     */
    @Field(value = "StoreCardNo")
    private String storeCardNo;

    /**
     * 购卡，提货卡ID
     */
    @Field(value = "CardActivityID")
    private long cardActivityID;

    /**
     * 张数
     */
    @Field(value = "Num")
    private Integer num;

    /**
     * 登记姓名
     */
    @Field(value = "RegisteredName")
    private String registeredName;

    /**
     * 登记手机号
     */
    @Field(value = "RegisteredMobile")
    private String registeredMobile;

    public String getRegistrationNo() {
        return registrationNo;
    }

    public void setRegistrationNo(String registrationNo) {
        this.registrationNo = registrationNo;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getStoreCardNo() {
        return storeCardNo;
    }

    public void setStoreCardNo(String storeCardNo) {
        this.storeCardNo = storeCardNo;
    }

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

    public Integer getNum() {
        return num;
    }

    public void setNum(Integer num) {
        this.num = num;
    }

    public String getRegisteredName() {
        return registeredName;
    }

    public void setRegisteredName(String registeredName) {
        this.registeredName = registeredName;
    }

    public String getRegisteredMobile() {
        return registeredMobile;
    }

    public void setRegisteredMobile(String registeredMobile) {
        this.registeredMobile = registeredMobile;
    }
}
