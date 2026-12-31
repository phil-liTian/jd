package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商场标签
 */
@Data
@Document(collection = "MallTag")
public class MallTag implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 获取ID
     *
     * @return ID
     */
    @Override
    public Long getId() {
        return id;
    }

    /**
     * 设置ID
     *
     * @param id ID
     */
    @Override
    public void setId(Long id) {
        this.id = id;
    }


    /**
     * 集团ID
     */
    @Field("GroupID")
    private Long groupID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 标签名称
     */
    @Field("TagName")
    private String tagName;

    /**
     * 标签类型 1：通用，2集团，3：商场
     */
    @Field("TagType")
    private Integer tagType;

    /**
     * 业务类型 1：商户标签
     */
    @Field("BusinessType")
    private Integer businessType;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 更新人
     */
    @Field("Updator")
    private String updator;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;
}
