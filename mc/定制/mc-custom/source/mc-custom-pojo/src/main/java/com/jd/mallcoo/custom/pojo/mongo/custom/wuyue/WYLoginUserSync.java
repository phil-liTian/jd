package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.ReceiveOrderCouponInfoModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 吾悦用户同步记录(记录失败用户)
 */
@Document(collection = "WYLoginUserSync")
public class WYLoginUserSync extends BaseIDEntity {

    /**
     * 用户ID
     */
    @Field("UserId")
    private Long userId;

    /**
     * unionid
     */
    @Field(value = "Unionid")
    private String unionid;

    /**
     * 小程序openid
     */
    @Field(value = "WxMiniOpenID")
    private String wxMiniOpenID;

    /**
     * 申请时间
     */
    @Field(value = "ApplyTime")
    private String applyTime;

    /**
     * 商场名称
     */
    @Field(value = "MallName")
    private String mallName;

    /**
     * 卡级别名称
     */
    @Field(value = "CardTitle")
    private String cardTitle;

    /**
     * openid
     */
    @Field(value = "OpenID")
    private String openID;

    public String getUnionid() {
        return unionid;
    }

    public void setUnionid(String unionid) {
        this.unionid = unionid;
    }

    public String getWxMiniOpenID() {
        return wxMiniOpenID;
    }

    public void setWxMiniOpenID(String wxMiniOpenID) {
        this.wxMiniOpenID = wxMiniOpenID;
    }

    public String getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(String applyTime) {
        this.applyTime = applyTime;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public String getOpenID() {
        return openID;
    }

    public void setOpenID(String openID) {
        this.openID = openID;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
