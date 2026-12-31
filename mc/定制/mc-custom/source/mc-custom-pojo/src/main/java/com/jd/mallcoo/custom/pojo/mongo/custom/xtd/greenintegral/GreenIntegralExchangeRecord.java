package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-08-30
 */
@Document(collection = "GreenIntegralExchangeRecord")
public class GreenIntegralExchangeRecord extends BaseIDEntity {
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;
    /**
     * I_TIAN_DI积分
     */
    @Field(value = "Integral")
    private long integral;
    /**
     *能量值
     */
    @Field(value = "GreenIntegral")
    private long greenIntegral;
    /**
     * 处理中
     */
    @Field(value = "Status")
    private int status;

    /**
     * 备注
     */
    @Field(value = "Remarks")
    private String remarks;

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public long getGreenIntegral() {
        return greenIntegral;
    }

    public void setGreenIntegral(long greenIntegral) {
        this.greenIntegral = greenIntegral;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
