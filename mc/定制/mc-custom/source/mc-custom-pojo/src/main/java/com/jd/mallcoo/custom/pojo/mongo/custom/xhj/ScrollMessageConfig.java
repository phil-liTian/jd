package com.jd.mallcoo.custom.pojo.mongo.custom.xhj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 捐赠证书
 * @author liuxiaoqing45
 * @date 2022-08-12
 */
@Document(collection = "XHJScrollMessageConfig")
public class ScrollMessageConfig extends BaseMallIdEntity {
    /**
     * 是否展示
     */
    @Field(value = "HasShow")
    private boolean hasShow;
    /**
     * 消息内容
     */
    @Field(value = "Message")
    private  String message;

    /**
     * url
     */
    @Field(value = "Url")
    private String url;
    /**
     * 选择链接组件的ID
     */
    @Field(value = "SystemId")
    private String systemId;

    public boolean isHasShow() {
        return hasShow;
    }

    public void setHasShow(boolean hasShow) {
        this.hasShow = hasShow;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSystemId() {
        return systemId;
    }

    public void setSystemId(String systemId) {
        this.systemId = systemId;
    }
}
