package com.jd.paas.custom.pojo.mongo.page;

import org.springframework.data.mongodb.core.mapping.Field;

public class TemplateDevConfig {
    @Field(value = "UpdatePushUrl")
    private String updatePushUrl;

    public String getUpdatePushUrl() {
        return updatePushUrl;
    }

    public void setUpdatePushUrl(String updatePushUrl) {
        this.updatePushUrl = updatePushUrl;
    }
}
