package com.jd.mallcoo.custom.pojo.mongo.common;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2023-10-26
 * 定制组件内容配置
 */
@Document(collection = "CustomComponent")
public class CustomComponent extends BaseMallIdEntity {
    /**
     * 组件code
     */
    @Field(value = "ComponentCode")
    private String componentCode;
    /**
     * 组件内容
     */
    @Field(value = "ComponentContent")
    private String componentContent;

    public String getComponentCode() {
        return componentCode;
    }

    public void setComponentCode(String componentCode) {
        this.componentCode = componentCode;
    }

    public String getComponentContent() {
        return componentContent;
    }

    public void setComponentContent(String componentContent) {
        this.componentContent = componentContent;
    }
}
