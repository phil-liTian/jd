package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 表业务操作记录(商场状态)
 */
@Data
@Document(collection = "BzOperateLog")
public class BzOperateLog implements IAutoIncr<Long> {

    /**
     * 自增主键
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
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 操作表
     */
    @Field("TableType")
    private Integer tableType;

    /**
     * 变更前状态
     */
    @Field("BeforeStatus")
    private Integer beforeStatus;

    /**
     * 变更后状态
     */
    @Field("AfterStatus")
    private Integer afterStatus;

    /**
     * 创建时间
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
     * 操作描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 备注
     */
    @Field("Remark")
    private String remark;
}