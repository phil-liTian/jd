package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 模型引擎方案实体
 *
 * @author mallcoo
 */
@Document(collection = "model_engine_plan")
public class ModelEnginePlan extends BaseEntity {
    /** 方案名称 */
    @Field("name")
    private String name;

    /** 版本号 */
    @Field("version")
    private String version;

    /** 描述 */
    @Field("description")
    private String description;

    /** 方案路由配置列表（嵌入式子文档） */
    @Field("routes")
    private List<PlanRoute> routes;

    /** 是否默认方案 */
    @Field("is_default")
    private Boolean defaultFlag;

    /** 方案类型，PlanTypeEnum.code */
    @Field("type")
    private Integer type;

    /** 状态，PlanStatusEnum.code */
    @Field("status")
    private Integer status;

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

    public List<PlanRoute> getRoutes() {
        return routes;
    }

    public void setRoutes(List<PlanRoute> routes) {
        this.routes = routes;
    }

    public Boolean getDefaultFlag() {
        return defaultFlag;
    }

    public void setDefaultFlag(Boolean defaultFlag) {
        this.defaultFlag = defaultFlag;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
