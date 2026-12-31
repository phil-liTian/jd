package com.jd.mallcoo.custom.mp.contract.request.bahq;

import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @Description ID请求参数
 * @Author qianbingshun.1
 * @Date 2025/10/16 15:32
 **/
public class IDRequest implements ICustomValidate {

    @NotNull(message = "ID不能为空")
    @Min(value = 0, message = "ID不能小于0")
    @ApiModelProperty("ID")
    private Long id;

    @Override
    public String validate() {
        return "";
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

}
