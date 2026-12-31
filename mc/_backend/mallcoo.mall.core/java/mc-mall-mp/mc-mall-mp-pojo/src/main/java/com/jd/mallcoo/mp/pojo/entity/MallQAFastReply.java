package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 意见反馈快捷回复
 */
@Data
@Document(collection = "MallQAFastReply")
public class MallQAFastReply {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场id
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 回复名称
     */
    @Field("Name")
    private String name;

    /**
     * 回复内容
     */
    @Field("Content")
    private String content;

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
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 状态（冻结或禁用|0，正常或启用|1）
     */
    @Field("Status")
    private Integer status;

    /**
     * 是否逻辑删除
     */
    @Field("IsDel")
    private Boolean isDel;

    public MallQAFastReply() {
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.status = 1;
        this.isDel = false;
    }
}
