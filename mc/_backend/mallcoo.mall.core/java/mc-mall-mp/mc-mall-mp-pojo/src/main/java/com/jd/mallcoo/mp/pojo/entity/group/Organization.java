package com.jd.mallcoo.mp.pojo.entity.group;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 组织架构
 */
@Data
@Document(collection = "Organization")
public class Organization implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 所属集团
     */
    @Field("GroupID")
    private Long groupID;

    /**
     * 组织编号
     */
    @Field("Code")
    private Long code;

    /**
     * 组织名称
     */
    @Field("Name")
    private String name;

    /**
     * 组织类别：1.集团，2.项目组,3.项目
     */
    @Field("Type")
    private Integer type;

    /**
     * 父级ID
     */
    @Field("ParentID")
    private Long parentID;

    /**
     * 排序值
     */
    @Field("SortNum")
    private Integer sortNum;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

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
     * 数据状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 删除状态 1删除，0正常
     */
    @Field("IsDel")
    private Integer isDel;
}
