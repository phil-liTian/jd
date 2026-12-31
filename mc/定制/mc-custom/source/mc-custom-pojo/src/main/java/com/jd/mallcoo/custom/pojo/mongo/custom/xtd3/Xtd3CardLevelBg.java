package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 新天地V3 卡级背景图全局配置
 */
@Document(collection = "Xtd3CardLevelBg")
public class Xtd3CardLevelBg extends BaseMallIdEntity {

    /** 卡级ID（MemberCardConfigModel.id） */
    @Field(value = "CardLevelID")
    private String cardLevelID;

    /** 卡级背景图 */
    @Field(value = "BackgroundImage")
    private String backgroundImage;

    public String getCardLevelID() { return cardLevelID; }
    public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
    public String getBackgroundImage() { return backgroundImage; }
    public void setBackgroundImage(String backgroundImage) { this.backgroundImage = backgroundImage; }
}
