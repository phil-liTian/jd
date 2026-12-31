package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 渝北吾悦小程序抽签商品 全局配置
 */
@Document(collection = "WYDrawLotsConfig")
public class WYDrawLotsConfig extends BaseMallIdEntity {

    /**
     * 头图
     */
    @Field(value = "Image")
    private String image;

    /**
     * 抽签说明
     */
    @Field(value = "Explain")
    private String explain;

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getExplain() {
        return explain;
    }

    public void setExplain(String explain) {
        this.explain = explain;
    }
}
