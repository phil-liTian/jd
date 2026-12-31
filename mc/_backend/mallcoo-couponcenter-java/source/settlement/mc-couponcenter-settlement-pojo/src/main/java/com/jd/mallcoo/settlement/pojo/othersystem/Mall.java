package com.jd.mallcoo.settlement.pojo.othersystem;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商场表
 */
@Document(collection = "Mall")
public class Mall {

    /**
     * 自增主键
     */
    @Id
    private long id;

    /**
     * 主项目数据ID
     */
    @Field("MainID")
    private String mainID;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 状态（-1|删除，0|禁用，1|启用）
     */
    @Field("Status")
    private int status;

    // Getters and Setters
    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getMainID() {
        return this.mainID;
    }

    public void setMainID(String mainID) {
        this.mainID = mainID;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
