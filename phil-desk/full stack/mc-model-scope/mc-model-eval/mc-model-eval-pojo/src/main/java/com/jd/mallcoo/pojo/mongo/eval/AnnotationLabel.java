package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

/** 标注系统对不可评估样本设置的标签。 */
public class AnnotationLabel {
    /** 旧标注系统标签编码。 */
    @Field("code")
    private Integer code;

    /** 标签名称。 */
    @Field("name")
    private String name;

    public Integer getCode() { return code; }
    public void setCode(Integer code) { this.code = code; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
