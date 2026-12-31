package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
public class ExternalLinkInfo {
    /**
     * 0.第三方链接
     * 1.电商
     * 2.活动
     * 3.优惠
     * 4.团购
     */
    @Field(value = "Type")
    private int type;
    /**
     * 关联ID
     * 例如：活动ID,
     * 电商ID，
     * 优惠ID,
     * 团购ID,
     */
    @Field(value = "Id")
    private String id;
    /**
     * 第三方链接的时候有值
     * 其他猫酷内部页面，只有id,前端自行拼接链接
     */
    @Field(value = "Url")
    private String url;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
