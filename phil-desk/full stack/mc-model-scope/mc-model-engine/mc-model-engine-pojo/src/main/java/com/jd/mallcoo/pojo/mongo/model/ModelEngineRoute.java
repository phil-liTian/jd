package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 模型引擎路由模板实体
 *
 * @author mallcoo
 */
@Document(collection = "model_engine_route")
public class ModelEngineRoute extends BaseEntity {
    /** 能力域ID */
    @Field("capability_id")
    private Long capabilityId;

    /** 路由模板名称 */
    @Field("name")
    private String name;

    /** 版本号 */
    @Field("version")
    private String version;

    /** 描述 */
    @Field("description")
    private String description;

    /** 路由模板字段配置列表（嵌入式子文档） */
    @Field("fields")
    private List<RouteField> fields;

    /** 状态，RouteStatusEnum.code */
    @Field("status")
    private Integer status;

    public Long getCapabilityId() {
        return capabilityId;
    }

    public void setCapabilityId(Long capabilityId) {
        this.capabilityId = capabilityId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getVersion() {
        return version;
    }

    public void setVersion(String version) {
        this.version = version;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public List<RouteField> getFields() {
        return fields;
    }

    public void setFields(List<RouteField> fields) {
        this.fields = fields;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
