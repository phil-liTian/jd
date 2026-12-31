package com.jd.mallcoo.custom.pojo.mongo.custom.jibao;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "JBBrowseReceive")
public class JBBrowseReceive extends BaseMallIdEntity {
    /**
     * 用户id
     */
    @Field("UserId")
    private Long userId;
    /**
     * 会员卡号
     */
    private String cardNO;

    /**
     * 领取积分值
     */
    @Field("Bouns")
    private Double bouns;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getCardNO() {
        return cardNO;
    }

    public void setCardNO(String cardNO) {
        this.cardNO = cardNO;
    }

    public Double getBouns() {
        return bouns;
    }

    public void setBouns(Double bouns) {
        this.bouns = bouns;
    }
}
