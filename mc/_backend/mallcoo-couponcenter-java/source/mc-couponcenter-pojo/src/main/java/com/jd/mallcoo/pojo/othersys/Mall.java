package com.jd.mallcoo.pojo.othersys;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商场
 */
@Document(collection = "Mall")
public class Mall {

    /**
     * 自增主键
     */
    //@AutoIncKey
    @Id
    private long id;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * LOGO
     */
    @Field("Logo")
    private String logo;

    /**
     * 集团ID
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 集团名称
     */
    @Field("GroupName")
    private String groupName;

    // Getters and Setters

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

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public long getGroupID() {
        return this.groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }
}
