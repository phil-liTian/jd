package com.jd.paas.custom.pojo.mongo.page;

import com.jd.paas.custom.pojo.mongo.base.BaseMallIdEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.Date;
import java.util.List;

/**
 * 模板配置
 */
@Data
@Document(collection = "PageTemplateConfig")
public class PageTemplateConfig extends BaseMallIdEntity {
    public PageTemplateConfig(){
        this.status=0;
    }

    /**
     * 模板编号
     */
    @Field(value = "ConfigNo")
    private String configNo;
    /**
     * 配置名称
     */
    @Field(value = "Name")
    private String name;

    /**
     * 模板图片
     */
    @Field(value = "TemplateImg")
    private String templateImg;
    /**
     * 是否启用默认模板图
     */
    @Field(value = "DefaultTemplateImg")
    private Boolean defaultTemplateImg;

    /**
     * 模块数量
     */
    @Field(value = "ModuleNum")
    private Integer moduleNum;

    /**
     * 模板状态
     * 0：初始
     * 1：草稿-上线
     * 2：上线
     * 3: 下线
     * 4: 草稿-下线
     */
    @Field(value = "Status")
    private Integer status;

    /**
     * 上线时间
     */
    @Field(value = "OnlineDate")
    private Date onlineDate;

    /**
     * 页面描述
     */
    @Field(value = "Description")
    private String description;

    @Field(value = "Logs")
    private List<OperateLogExtend<PageTemplateConfigLog>> logs;


    /**
     * 开发配置
     */
    @Field(value = "DevConfig")
    private TemplateDevConfig devConfig;

    /**
     * 预览地址
     */
    @Field(value = "PreviewLink")
    private String previewLink;

    /**
     * 是否保存了草稿
     */
    @Field(value = "Draft")
    private Boolean draft;

    /**
     * 是否下线
     */
    @Field(value = "Offline")
    private Boolean offline;
}
