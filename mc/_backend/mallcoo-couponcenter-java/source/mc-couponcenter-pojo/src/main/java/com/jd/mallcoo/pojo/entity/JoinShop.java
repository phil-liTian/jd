package com.jd.mallcoo.pojo.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;

/**
 * 核销商家
 */
public class JoinShop {

    /**
     * 商场ID（商家对应的商场ID）
     */
    @Field("MallID")
    private long mallID;

    /**
     * 商家ID
     */
    @Field("ID")
    private long id;

    /**
     * 商家名称
     */
    @Field("Name")
    private String name;

    /**
     * 商家Logo
     */
    @Field("Logo")
    private String logo;

    /**
     * 补差比例（例：75%在此处值为 75.0）
     */
    @Field("CompenScale")
    private double compenScale;

    // Getters and Setters


    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getID() {
        return this.id;
    }

    public void setID(long id) {
        this.id = id;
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

    public double getCompenScale() {
        return compenScale;
    }

    public void setCompenScale(double compenScale) {
        this.compenScale = compenScale;
    }
}
