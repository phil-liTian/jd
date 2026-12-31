package com.jd.mallcoo.custom.pojo.mongo.common;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
* UI 配置表
**/
@Document(collection = "UIConfigTable")
public class ConfigTable extends BaseMallIdEntity {
    @Field(value = "Key")
    private String key;
    @Field(value = "KeyName")
    private String keyName;
    @Field(value = "KeyDescription")
    private String keyDescription;
    @Field(value = "ConfigItemsJson")
    private String configItemsJson;
    @Field(value = "ConfigValuesJson")
    private String configValuesJson;
    @Field(value = "PermissionPoint")
    private String permissionPoint;

    // Getters and Setters
    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }

    public String getKeyName() {
        return keyName;
    }

    public void setKeyName(String keyName) {
        this.keyName = keyName;
    }

    public String getKeyDescription() {
        return keyDescription;
    }

    public void setKeyDescription(String keyDescription) {
        this.keyDescription = keyDescription;
    }

    public String getConfigItemsJson() {
        return configItemsJson;
    }

    public void setConfigItemsJson(String configItemsJson) {
        this.configItemsJson = configItemsJson;
    }

    public String getConfigValuesJson() {
        return configValuesJson;
    }

    public void setConfigValuesJson(String configValuesJson) {
        this.configValuesJson = configValuesJson;
    }

    public String getPermissionPoint() {
        return permissionPoint;
    }

    public void setPermissionPoint(String permissionPoint) {
        this.permissionPoint = permissionPoint;
    }
}