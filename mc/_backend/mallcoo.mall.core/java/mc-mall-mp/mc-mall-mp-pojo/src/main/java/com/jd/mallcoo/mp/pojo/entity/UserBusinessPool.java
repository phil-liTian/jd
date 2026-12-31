package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.enums.Status;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 用户业务池
 */
@Data
@Document(collection = "UserBusinessPool")
public class UserBusinessPool implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    @Override
    public Long getId() {
        return id;
    }

    @Override
    public void setId(Long id) {
        this.id = id;
    }

    @Field("GroupID")
    private Long groupID;

    @Field("BusinessType")
    private Integer businessType;

    @Field("Name")
    private String name;

    @Field("Status")
    private Integer status;

    @Field("IDList")
    private List<Long> idList = new ArrayList<>();

    @Field("Creator")
    private String creator;

    @Field("CreatorID")
    private Long creatorID;

    @Field("CreateTime")
    private LocalDateTime createTime;

    @Field("Updator")
    private String updator;

    @Field("UpdatorID")
    private Long updatorID;

    @Field("UpdateTime")
    private LocalDateTime updateTime;

    @Field("PrivateCRMBusinessPoolID")
    public Long PrivateCRMBusinessPoolId;

    public UserBusinessPool() {
        this.idList = new ArrayList<>();
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.status = Status.Normal.getCode();
    }
}