package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商场公共设施
 * 对应 .NET: Mc.Mall.SPEntity.MapFacility
 *
 * @author mallcoo
 */
@Data
@Document(collection = "MapFacility")
public class MapFacility implements IAutoIncr<Long> {

    /**
     * 主键ID
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 分类ID
     */
    @Field("ClassID")
    private String classId;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 搜索页图标
     */
    @Field("IconForSearch")
    private String iconForSearch;

    /**
     * 地图页图标
     */
    @Field("IconForMap")
    private String iconForMap;

    /**
     * 是否是默认
     */
    @Field("IsDefault")
    private Boolean isDefault;

    /**
     * 排序
     */
    @Field("SortNum")
    private Integer sortNum;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallId;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 状态 1、启用  0、 禁用
     */
    @Field("Status")
    private Integer status;

    /**
     * 创建人ID
     */
    @Field("CreatorID")
    private Long creatorId;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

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

    /**
     * 修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    @Override
    public Long getId() {
        return this.id;
    }

    @Override
    public void setId(Long id) {
        this.id = id;
    }
}