package com.jd.mallcoo.pojo.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 核销商场
 */
public class JoinMall {

    /**
     * 商场ID
     */
    @Field("ID")
    private long id;

    /**
     * 商场名称
     */
    @Field("Name")
    private String name;

    /**
     * 商场Logo
     */
    @Field("Logo")
    private String logo;

    public JoinMall() {
    }

    public JoinMall(long id, String name) {
        this.id = id;
        this.name = name;
    }

    public long getID() {
        return this.id;
    }

    public void setID(long ID) {
        this.id = ID;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }
}
