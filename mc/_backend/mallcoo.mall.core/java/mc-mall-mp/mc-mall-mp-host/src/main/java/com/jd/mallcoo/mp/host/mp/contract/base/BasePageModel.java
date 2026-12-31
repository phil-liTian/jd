package com.jd.mallcoo.mp.host.mp.contract.base;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 基础分页模型
 * 对应 .NET: BasePageModel
 */
@Data
@Schema(description = "基础分页模型")
public class BasePageModel<T> implements Serializable {

    private static final long serialVersionUID = 1L;

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "每页大小", example = "20")
    private Integer pageSize = 20;

    @Schema(description = "排序字段")
    private String sortField;

    @Schema(description = "排序方式(asc/desc)")
    private String sortOrder;

    @Schema(description = "数据列表")
    private List<T> items;

    @Schema(description = "总记录数")
    private Long totalCount;

    /**
     * 获取起始索引
     */
    public int getStartIndex() {
        return (pageIndex - 1) * pageSize;
    }

    /**
     * 获取结束索引
     */
    public int getEndIndex() {
        return pageIndex * pageSize;
    }

    public void setDataList(T shopList) {
        this.items = (List<T>) shopList;
    }
}
