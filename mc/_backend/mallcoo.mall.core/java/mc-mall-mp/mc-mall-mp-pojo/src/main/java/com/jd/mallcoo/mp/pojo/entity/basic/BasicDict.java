package com.jd.mallcoo.mp.pojo.entity.basic;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 基础数据字典
 */
@Data
@Document(collection = "BasicDict")
public class BasicDict implements IAutoIncr<Long> {

    /**
     * ID
     */
    @Id
    @AutoIncKey
    private Long id;

    @Field("MallID")
    private Long mallID;

    /**
     * 编号
     */
    @Field("Code")
    private String code;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 图标
     */
    @Field("Icon")
    private String icon;

    /**
     * 父节点ID
     */
    @Field("ParentID")
    private Long parentID;

    /**
     * 关联ID
     */
    @Field("RefID")
    private Long refID;

    /**
     * 排序编号
     */
    @Field("SortNum")
    private Long sortNum;

    /**
     * 状态 (1|正常，-1|删除)
     */
    @Field("Status")
    private Integer status;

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
}