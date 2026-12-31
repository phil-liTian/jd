package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "HJSearckKeyBI")
public class HJSearckKeyBI extends BaseMallIdEntity {

    /**
     * 用户id
     */
    @Field(value = "UserId")
    private Long userId;
    /**
     * 关键字
     */
    @Field(value = "KeyWorlds")
    private String keyWorlds;
    @Field(value = "HasResult")
    private Boolean hasResult;

    public Boolean getHasResult() {
        return hasResult;
    }

    public void setHasResult(Boolean hasResult) {
        this.hasResult = hasResult;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getKeyWorlds() {
        return keyWorlds;
    }

    public void setKeyWorlds(String keyWorlds) {
        this.keyWorlds = keyWorlds;
    }
}
