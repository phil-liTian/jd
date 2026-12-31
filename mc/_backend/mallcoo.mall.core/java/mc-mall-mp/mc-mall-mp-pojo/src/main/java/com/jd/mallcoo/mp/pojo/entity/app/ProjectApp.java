package com.jd.mallcoo.mp.pojo.entity.app;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 项目APP信息配置
 */
@Data
@Document(collection = "ProjectApp")
public class ProjectApp implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * ProjectConfig(集团商场)ID
     */
    @Field("ProjectConfigID")
    private Long projectConfigID;

    @Field("MallIDs")
    private List<Long> mallIDs;

    /**
     * App 下载标题
     */
    @Field("Title")
    private String title;

    /**
     * App下载描述
     */
    @Field("Desc")
    private String desc;

    /**
     * App下载图标
     */
    @Field("Icon")
    private String icon;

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
}