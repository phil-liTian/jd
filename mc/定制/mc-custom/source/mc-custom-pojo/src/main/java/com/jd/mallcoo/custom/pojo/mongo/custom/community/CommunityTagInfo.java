package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-09-08
 */
public class CommunityTagInfo {
    /**
     * 标签ID
     */
    @Field(value = "Id")
    private long id;
    /**
     * 标签名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 标签ID
     */
    @Field("TagNo")
    private String tagNo;

    public String getTagNo() {
        return tagNo;
    }

    public void setTagNo(String tagNo) {
        this.tagNo = tagNo;
    }

    public CommunityTagInfo() {
    }

    public CommunityTagInfo(long id, String name,String tagNo) {
        this.id = id;
        this.name = name;
        this.tagNo=tagNo;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
