package com.jd.mallcoo.mp.pojo.entity.app;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mp.common.enums.Status;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 集团商场（商场集团关系表）信息
 * 对应C#: Mc.Mall.Entity.ProjectConfig
 */
@Data
@Document(collection = "ProjectConfig")
public class ProjectConfig implements IAutoIncr<Long> {

    /**
     * 唯一标示ID 与ProjectType值相等
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 集团名称
     */
    @Field("Name")
    private String name;

    /**
     * App名称拼音
     */
    @Field("PinYin")
    private String pinYin;

    /**
     * App Logo
     */
    @Field("Logo")
    private String logo;

    /**
     * 关联商场/商家ID列表
     */
    @Field("IDList")
    private List<Long> idList = new ArrayList<>();

    /**
     * 是否集团会员（会员集团通用）
     */
    @Field("IsGroupMember")
    private Boolean isGroupMember = false;

    /**
     * 是否集团积分（积分集团通用）
     */
    @Field("IsGroupBonus")
    private Boolean isGroupBonus = false;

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
    private Long creatorId;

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
    private Long updatorId;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    public ProjectConfig() {
        this.idList = new ArrayList<>();
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.status = Status.Normal.getCode();
        this.isGroupMember = false;
        this.isGroupBonus = false;
    }
}
