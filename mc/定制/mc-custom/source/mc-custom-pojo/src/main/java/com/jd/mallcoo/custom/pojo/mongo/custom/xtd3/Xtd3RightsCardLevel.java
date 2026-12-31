package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 新天地V3 权益-卡级关联（多对多，图片随卡级）
 */
@Document(collection = "Xtd3RightsCardLevel")
public class Xtd3RightsCardLevel extends BaseMallIdEntity {

    /** 权益 ID */
    @Field(value = "RightsID")
    private Long rightsID;

    /** 卡级编码（MemberCardConfigModel.code） */
    @Field(value = "CardLevelID")
    private String cardLevelID;

    /** 该卡级下权益图片 */
    @Field(value = "Image")
    private String image;

    public Long getRightsID() { return rightsID; }
    public void setRightsID(Long rightsID) { this.rightsID = rightsID; }
    public String getCardLevelID() { return cardLevelID; }
    public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
    public String getImage() { return image; }
    public void setImage(String image) { this.image = image; }
}
