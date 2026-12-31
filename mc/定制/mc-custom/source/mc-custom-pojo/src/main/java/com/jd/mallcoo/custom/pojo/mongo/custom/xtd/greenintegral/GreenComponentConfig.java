package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-08-10
 */
@Document(collection = "GreenComponentConfig")
public class GreenComponentConfig extends BaseMallIdEntity {
    /**
     * code
     */
    @Field(value = "Code")
    private  String code;
    /**
     * 内容
     */
    @Field(value = "Content")
    private String content;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }
}
