package com.jd.mallcoo.custom.pojo.mongo.custom.xgll;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.CardTypeEntity;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.CardCategoryModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "XGLLUserBindData")
public class XGLLUserBindData extends BaseMallIdEntity {
    /**
     * 用户id
     */
    @Field(value = "UserId")
    private Long userId;

    /**
     * 用户名
     */
    @Field(value = "UserName")
    private String userName;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;

    /**
     * 会员卡ID
     */
    @Field(value = "CardID")
    private String cardID;

    /**
     * 会员卡级别
     */
    @Field(value = "CardType")
    private CardTypeEntity cardType;

    /**
     * 绑定状态
     * 0：未绑定
     * 1：已绑定
     * 2：已解绑
     */
    @Field(value = "Status")
    private Integer status;


    /**
     * 是否授权注册SLC会员
     */
    @Field(value = "RegisterSLC")
    private Boolean registerSLC;

    /**
     * 香格里拉会员卡号
     */
    @Field(value = "XgllmemberNo")
    private String xgllMemberNo;

    /**
     * 香格里拉会员等级
     */
    @Field(value = "XgllMemberTier")
    private String xgllMemberTier;

    /**
     * 卡级别是否变更(只能发生一次升级或保级)
     */
    @Field(value = "IsGradeChange")
    private Boolean isGradeChange;

    /**
     * 姓
     */
    @Field(value = "FirstName")
    private String firstName;

    /**
     * 名
     */
    @Field(value = "LastName")
    private String lastName;

    /**
     * 激活状态 0：未激活 1:已激活 2:已失效
     */
    @Field(value = "ActivateStatus")
    private Integer activateStatus;

    public Integer getActivateStatus() {
        return activateStatus;
    }

    public void setActivateStatus(Integer activateStatus) {
        this.activateStatus = activateStatus;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getXgllMemberNo() {
        return xgllMemberNo;
    }

    public void setXgllMemberNo(String xgllMemberNo) {
        this.xgllMemberNo = xgllMemberNo;
    }

    public String getXgllMemberTier() {
        return xgllMemberTier;
    }

    public void setXgllMemberTier(String xgllMemberTier) {
        this.xgllMemberTier = xgllMemberTier;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Boolean getRegisterSLC() {
        return registerSLC;
    }

    public void setRegisterSLC(Boolean registerSLC) {
        this.registerSLC = registerSLC;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public Boolean getGradeChange() {
        return isGradeChange;
    }

    public void setGradeChange(Boolean gradeChange) {
        isGradeChange = gradeChange;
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

    public String getCardID() {
        return cardID;
    }

    public void setCardID(String cardID) {
        this.cardID = cardID;
    }

    public CardTypeEntity getCardType() {
        return cardType;
    }

    public void setCardType(CardTypeEntity cardType) {
        this.cardType = cardType;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }
}
