package com.jd.mallcoo.custom.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author liuxiaoqing45
 * @date 2022-08-29
 */
public class BaseTRequest<T> extends  BaseMallIDRequest{
    private T value;

    public T getValue() {
        return value;
    }

    public void setValue(T value) {
        this.value = value;
    }

    @Override
    public String validate() {
        if(value==null){
            return "值错误";
        }
        return super.validate();
    }
}
