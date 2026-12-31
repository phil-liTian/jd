package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商场拓展信息表
 */
@Data
@Document(collection = "MallExt")
public class MallExt implements IAutoIncr<Long> {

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
     * 城市片区ID
     */
    @Field("CityAreaID")
    private Long cityAreaID;

    /**
     * 城市片区
     */
    @Field("CityAreaName")
    private String cityAreaName;

    /**
     * 城市大区ID
     */
    @Field("AreaID")
    private Long areaID;

    /**
     * 城市大区
     */
    @Field("AreaName")
    private String areaName;

    /**
     * 城市能级ID
     */
    @Field("CityLevelID")
    private Long cityLevelID;

    /**
     * 城市能级
     */
    @Field("CityLevelName")
    private String cityLevelName;

    /**
     * 项目内部能级ID
     */
    @Field("ProjectInnerLevelID")
    private Long projectInnerLevelID;

    /**
     * 项目内部能级
     */
    @Field("ProjectInnerLevelName")
    private String projectInnerLevelName;

    /**
     * 项目能级ID
     */
    @Field("ProjectLevelID")
    private Long projectLevelID;

    /**
     * 项目能级
     */
    @Field("ProjectLevelName")
    private String projectLevelName;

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
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 1删除，0正常
     */
    @Field("IsDelete")
    private Boolean isDelete;
}
