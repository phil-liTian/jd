package com.jd.mallcoo.mp.pojo.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 基础公用实体（商场）
 */
@Data
@Document(collection = "BaseCommonEntity")
public class BaseCommonEntity implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    @JsonProperty("ID")
    private Long id;

    /**
     * 所在商场ID
     */
    @Field("MallID")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 状态
     */
    @Field("Status")
    @JsonProperty("Status")
    private Integer status;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    @JsonProperty("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    @JsonProperty("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    @JsonProperty("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    @JsonProperty("Updator")
    private String updator;
}