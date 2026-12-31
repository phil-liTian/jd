package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 分享内容
 * @author mallcoo
 */
public class ShareContent {
    
    /**
     * 标题
     */
    @Field("Title")
    private String title;
    
    /**
     * 描述
     */
    @Field("Desc")
    private String desc;
    
    /**
     * 海报
     */
    @Field("Poster")
    private String poster;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getPoster() {
        return poster;
    }

    public void setPoster(String poster) {
        this.poster = poster;
    }
}