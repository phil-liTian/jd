package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 字段分页查询请求
 *
 * @author mallcoo
 */
public class FieldPageListRequest extends BasePageRequest {

    /** 字段code */
    @Schema(description = "字段code")
    private Integer code;

    /** 字段名称（模糊） */
    @Schema(description = "字段名称（模糊）")
    private String name;

    /** 数据类型 */
    @Schema(description = "数据类型")
    private String dataType;

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDataType() {
        return dataType;
    }

    public void setDataType(String dataType) {
        this.dataType = dataType;
    }
}
