package com.jd.mallcoo.custom.contract.dto.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-04-19
 */
public class ServiceRegisterParameterDto {
    @ApiModelProperty(value = "字段类型（1：常量，2：文本,3:单选）")
    @JsonProperty("FieldType")
    private  int fieldType;
    @ApiModelProperty(value = "前端展示名称")
    @JsonProperty("FieldDesc")
    private String fieldDesc ;

    @ApiModelProperty(value = "占位符")
    @JsonProperty("PlaceHolder")
    private String placeHolder;

    /**
     * select的选项
     */
    @JsonProperty("FieldOptions")
    private List<String> fieldOptions;

    public List<String> getFieldOptions() {
        return fieldOptions;
    }

    public void setFieldOptions(List<String> fieldOptions) {
        this.fieldOptions = fieldOptions;
    }

    public int getFieldType() {
        return fieldType;
    }

    public void setFieldType(int fieldType) {
        this.fieldType = fieldType;
    }

    public String getFieldDesc() {
        return fieldDesc;
    }

    public void setFieldDesc(String fieldDesc) {
        this.fieldDesc = fieldDesc;
    }

    public String getPlaceHolder() {
        return placeHolder;
    }

    public void setPlaceHolder(String placeHolder) {
        this.placeHolder = placeHolder;
    }
}
