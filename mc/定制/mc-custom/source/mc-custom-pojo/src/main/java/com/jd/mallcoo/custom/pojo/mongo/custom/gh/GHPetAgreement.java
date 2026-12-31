package com.jd.mallcoo.custom.pojo.mongo.custom.gh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 天环 宠物协议
 */
@Document(collection = "GHPetAgreement")
public class GHPetAgreement extends BaseMallIdEntity {

    /**
     * 标题
     */
    @Field(value = "Title")
    private String title;

    /**
     * 内容
     */
    @Field(value = "Content")
    private String content;

    /**
     * 状态：1启用 0禁用
     */
    @Field(value = "Status")
    private Integer status = 1;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
