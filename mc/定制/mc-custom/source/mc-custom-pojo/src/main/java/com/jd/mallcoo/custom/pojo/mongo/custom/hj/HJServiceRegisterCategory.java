package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 *
 * @author liuxiaoqing45
 * @date 2022-04-11
 */
public class HJServiceRegisterCategory {
    public HJServiceRegisterCategory(){

    }

    public HJServiceRegisterCategory(String id, String name) {
        this.id = id;
        this.name = name;
    }

    @Field(value = "ID")
    private String id;

    @Field(value = "Name")
    private  String name;

    /**
     * 模板
     */
    @Field("Template")
    private  String template;

    /**
     * 参数
     */
    @Field("Parameters")
    private List<HJServiceRegisterParameter> parameters;

    public String getTemplate() {
        return template;
    }

    public void setTemplate(String template) {
        this.template = template;
    }

    public List<HJServiceRegisterParameter> getParameters() {
        return parameters;
    }

    public void setParameters(List<HJServiceRegisterParameter> parameters) {
        this.parameters = parameters;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
