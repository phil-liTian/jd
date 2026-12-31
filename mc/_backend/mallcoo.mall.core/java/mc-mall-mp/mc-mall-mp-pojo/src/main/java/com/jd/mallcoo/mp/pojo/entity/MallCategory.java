package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.enums.Status;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;


import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商场业态
 */
@Data
@Document(collection = "MallCategory")
public class MallCategory implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 获取自增ID
     *
     * @return 自增ID
     */
    @Override
    public Long getId() {
        return id;
    }

    /**
     * 设置自增ID
     *
     * @param id 自增ID
     */
    @Override
    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 父业态Code (-1是all|全部的值)
     */
    @Field("ParentID")
    private Integer parentID = 0;

    /**
     * 编号
     */
    @Field("Code")
    private Integer code;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 排序
     */
    @Field("Order")
    private Integer order = 0;

    /**
     * Map颜色
     */
    @Field("Color")
    private String color;

    /**
     * 图标
     */
    @Field("Icon")
    private String icon;

    /**
     * 层级
     */
    @Field("Level")
    private Integer level = 1;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 业态类型，默认:0或者null，餐饮:1
     */
    @Field("CategoryType")
    private Integer categoryType;

    /**
     * 业态标签
     */
    @Field("CategoryTag")
    private Integer categoryTag;

    /**
     * 关联ID
     */
    @Field("RefID")
    private String refID;

    public MallCategory() {
        this.parentID = 0;
        this.level = 1;
        this.status = Status.Normal.getCode();
        this.order = 0;
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
    }
}
