package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 卡等级背景图
 */
@Document(collection = "THCradBackGround")
public class THCradBackGround extends BaseMallIdEntity {

    @Field("CardTypeID")
    private Long cardTypeID;

    @Field("CradBackGround")
    private String cradBackGround;

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getCradBackGround() {
        return cradBackGround;
    }

    public void setCradBackGround(String cradBackGround) {
        this.cradBackGround = cradBackGround;
    }
}
