package com.jd.mallcoo.mp.pojo.entity.index;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 商场站点实体
 * 对应 .NET: MallSite
 *
 * @author mallcoo
 */
@Data
@Document(collection = "MallSite")
public class MallSite implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * ID
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * URL
     */
    @Field("Url")
    private String url;

    /**
     * 图片
     */
    @Field("Photo")
    private String photo;

    /**
     * 排序
     */
    @Field("Rank")
    private Integer rank;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 创建人ID
     */
    @Field("CreaterID")
    private Long createrID;

    /**
     * 创建人
     */
    @Field("Creater")
    private String creater;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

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

    public Long getID() {
        return id;
    }
}
