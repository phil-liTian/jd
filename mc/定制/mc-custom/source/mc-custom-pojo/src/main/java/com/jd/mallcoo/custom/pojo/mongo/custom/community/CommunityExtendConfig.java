package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "CommunityExtendConfig")
public class CommunityExtendConfig extends BaseMallIdEntity {
    /**
     * 是否检测文本
     */
    @Field(value = "HasScanText")
    private boolean hasScanText;
    /**
     * 是否检测图片
     */
    @Field(value = "HasScanImage")
    private boolean hasScanImage;

    public boolean isHasScanText() {
        return hasScanText;
    }

    public void setHasScanText(boolean hasScanText) {
        this.hasScanText = hasScanText;
    }

    public boolean isHasScanImage() {
        return hasScanImage;
    }

    public void setHasScanImage(boolean hasScanImage) {
        this.hasScanImage = hasScanImage;
    }
}
