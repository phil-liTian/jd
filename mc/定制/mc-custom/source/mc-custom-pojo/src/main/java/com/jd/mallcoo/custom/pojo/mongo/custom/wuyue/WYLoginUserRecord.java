package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 吾悦用户同步记录
 */
@Document(collection = "WYLoginUserRecord")
public class WYLoginUserRecord extends WYLoginUserSync {
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 卡号
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 卡级别ID
     */
    @Field("CardTypeId")
    private Integer cardTypeId;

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

    public Integer getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Integer cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public void LoadInitData(WYLoginUserSync wyLoginUserSync) {
        this.setUnionid(wyLoginUserSync.getUnionid());
        this.setWxMiniOpenID(wyLoginUserSync.getWxMiniOpenID());
        this.setApplyTime(wyLoginUserSync.getApplyTime());
        this.setMallName(wyLoginUserSync.getMallName());
        this.setCardTitle(wyLoginUserSync.getCardTitle());
        this.setOpenID(wyLoginUserSync.getOpenID());
        this.setMallid(wyLoginUserSync.getMallid());
        this.setCreateTime(wyLoginUserSync.getCreateTime());
        this.setUpdateTime(wyLoginUserSync.getUpdateTime());
        this.setUserId(wyLoginUserSync.getUserId());
        this.setIsDel(false);
    }
}
