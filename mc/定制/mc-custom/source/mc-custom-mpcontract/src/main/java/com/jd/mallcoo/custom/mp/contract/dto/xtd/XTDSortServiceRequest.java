package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 拖拽排序请求
 */
public class XTDSortServiceRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "排序列表", required = true)
    private List<SortItem> sortItems;

    public List<SortItem> getSortItems() {
        return sortItems;
    }

    public void setSortItems(List<SortItem> sortItems) {
        this.sortItems = sortItems;
    }

    public static class SortItem {
        @ApiModelProperty("服务ID")
        private long id;

        @ApiModelProperty("排序权重")
        private long sortOrder;

        public long getId() {
            return id;
        }

        public void setId(long id) {
            this.id = id;
        }

        public long getSortOrder() {
            return sortOrder;
        }

        public void setSortOrder(long sortOrder) {
            this.sortOrder = sortOrder;
        }
    }
}