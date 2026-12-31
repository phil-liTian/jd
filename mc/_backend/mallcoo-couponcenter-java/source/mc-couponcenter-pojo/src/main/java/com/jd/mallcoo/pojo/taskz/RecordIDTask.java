package com.jd.mallcoo.pojo.taskz;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 执行任务的当前的ID记录表
 */
@Document(collection = "RecordIDTask")
public class RecordIDTask {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 数据标识
     */
    @Field("DataID")
    private String dataID;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getDataID() {
        return this.dataID;
    }

    public void setDataID(String dataID) {
        this.dataID = dataID;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
