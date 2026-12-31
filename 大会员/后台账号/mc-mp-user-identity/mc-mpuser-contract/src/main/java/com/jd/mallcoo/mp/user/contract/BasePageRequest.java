package com.jd.mallcoo.mp.user.contract;

import lombok.Data;

import javax.validation.constraints.Max;
import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 通用分页请求类，包含页索引、页大小属性。
 *
 * @author damon
 * @date 2020-08-13
 */
@Data
public class BasePageRequest {
    /**
     * 页索引
     */
    @NotNull
    @Min(value = 0, message = "页索引必须是大于或等于0的整数，从0开始")
    private int pageIndex;

    /**
     * 页大小
     */
    @NotNull
    @Min(value = 1, message = "页大小必须是大于或等于1的整数")
    @Max(value = 2000, message = "页大小不超过2000")
    private int pageSize;

    public BasePageRequest() {
        this.pageIndex = 1;
        this.pageSize = 10;
    }
}
