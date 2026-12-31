package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 城市
 */
@Data
@Document(collection = "Region")
public class Region implements IEntity<Long> {

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 父ID
     */
    @Field("ParentID")
    private Long parentID;

    /**
     * 级|省=1，市=2，区=3
     */
    @Field("Depth")
    private Integer depth;

    /**
     * 状态 1：正常;0:冻结;-1:删除
     */
    @Field("Status")
    private Integer status;

    /**
     * 邮编
     */
    @Field("ZipCode")
    private String zipCode;

    /**
     * 子集ID
     */
    @Field("SubsetID")
    private Integer subsetID;

    /**
     * 是否已开发
     */
    @Field("HasDeveloped")
    private Boolean hasDeveloped;

    /**
     * 城市等级
     */
    @Field("CityLevel")
    private Integer cityLevel;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 版本号
     */
    @Field("Verson")
    private Integer verson;

    public Region() {
    }
}