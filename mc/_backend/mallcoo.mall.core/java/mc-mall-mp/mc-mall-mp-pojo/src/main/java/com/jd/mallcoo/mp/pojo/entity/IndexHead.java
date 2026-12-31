package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 首页头部组件设置
 */
@Data
@Document(collection = "IndexHead")
public class IndexHead implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 首页头部样式
     */
    @Field("HeadType")
    private Integer headType;

    /**
     * 功能按钮
     */
    @Field("ButtonFuncList")
    private List<ButtonFunc> buttonFuncList;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商场名字
     */
    @Field("MallName")
    private String mallName;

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