package com.jd.mallcoo.cardvoucher.contract.dto.openapi;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * 基础分页参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "基础分页参数")
public class BaseParamPage extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 每页显示数据的数量
     */
    @Schema(description = "每页显示数据的数量")
    @JsonProperty("PageSize")
    private Integer pageSize;

    /**
     * 当前页最小ID[因为是倒序](首页则填写0)
     */
    @Schema(description = "当前页最小ID[因为是倒序](首页则填写0)")
    @JsonProperty("MinID")
    private Long minID;

    /**
     * 默认构造函数
     */
    public BaseParamPage() {
        this.minID = 0L;
        this.pageSize = 10;
    }
}
