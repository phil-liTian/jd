package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 产品模块
 */
@Data
@Document(collection = "ProductModule")
public class ProductModule implements IAutoIncr<Long> {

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
     * 编号
     */
    @Field("ModuleCode")
    private String moduleCode;

    /**
     * 模块名称
     */
    @Field("ModuleName")
    private String moduleName;

    /**
     * 父级
     */
    @Field("ParentID")
    private Long parentID;

    /**
     * 版本名称
     */
    @Field("VersionName")
    private String versionName;

    /**
     * 模块URL
     */
    @Field("ModelUrl")
    private String modelUrl;

    /**
     * 小程序插件版本
     */
    @Field("LiteAppPluginVersion")
    private String liteAppPluginVersion;

    /**
     * 小程序插件AppID
     */
    @Field("LiteAppPluginAppID")
    private String liteAppPluginAppID;

    /**
     * 小程序插件Url
     */
    @Field("LiteAppPluginUrl")
    private String liteAppPluginUrl;
}
