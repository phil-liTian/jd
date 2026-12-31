package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 模型引擎能力域实体
 *
 * @author mallcoo
 */
@Document(collection = "model_engine_capability")
public class ModelEngineCapability extends BaseEntity {
    /** 能力域code（唯一） */
    @Field("code")
    private String code;

    /** 能力域名称 */
    @Field("name")
    private String name;

    /** 描述 */
    @Field("description")
    private String description;

    /** 引用字段code列表 */
    @Field("field_codes")
    private List<Integer> fieldCodes;

    /** 状态，CapabilityStatusEnum.code */
    @Field("status")
    private Integer status;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public List<Integer> getFieldCodes() {
        return fieldCodes;
    }

    public void setFieldCodes(List<Integer> fieldCodes) {
        this.fieldCodes = fieldCodes;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
