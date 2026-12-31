package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2023-07-24
 */
public class HJServiceRegisterRecordParameter extends HJServiceRegisterParameter{
    /**
     * 用户选择的值
     */
    @Field("FieldValue")
    private String fieldValue ;
    /**
     * 备注
     */
    @Field("Remarks")
    private String remarks;

    public String getFieldValue() {
        return fieldValue;
    }

    public void setFieldValue(String fieldValue) {
        this.fieldValue = fieldValue;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
