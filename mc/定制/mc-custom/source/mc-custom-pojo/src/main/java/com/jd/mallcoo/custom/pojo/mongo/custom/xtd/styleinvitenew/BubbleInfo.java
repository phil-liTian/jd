package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew;

import com.jd.mallcoo.custom.pojo.mongo.base.ImageTextInfo;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-11-16
 */
public class BubbleInfo extends ImageTextInfo {
    /**
     * 副标题
     */
    @Field(value = "SubTitle")
    private String subTitle;

    public String getSubTitle() {
        return subTitle;
    }

    public void setSubTitle(String subTitle) {
        this.subTitle = subTitle;
    }
}
