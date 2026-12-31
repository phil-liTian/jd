package com.jd.paas.custom.pojo.mongo.page;

import com.jd.paas.custom.pojo.mongo.base.BaseMallIdEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 页面模板配置(草稿)
 */
@Data
@Document(collection = "PageModuleDraft")
public class PageModuleDraft extends BaseMallIdEntity {
    /**
     * 模板id
     */
    @Field(value = "ConfigId")
    private Long configId;
    /**
     * 模块Id
     */
    @Field(value = "ModuleId")
    private String moduleId;
    /**
     * 模块名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 模块包含的元素
     */
    @Field(value = "ElementList")
    private List<Element> elementList;

    @Field(value = "IsShow")
    private Boolean isShow;

    @Field(value = "ShowLink")
    private Boolean showLink;

    @Field(value = "ShowDelEle")
    private Boolean showDelEle;

    @Field(value = "ShowAddEle")
    private Boolean showAddEle;

    @Field(value = "ModuleImg")
    private String moduleImg;

    @Field(value = "Index")
    private Integer index;
}
