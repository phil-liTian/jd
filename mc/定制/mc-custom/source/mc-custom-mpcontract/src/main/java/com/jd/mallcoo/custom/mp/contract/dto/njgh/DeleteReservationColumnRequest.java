package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import javax.validation.constraints.NotNull;

/**
 * 南京光环来宾楼 - 删除参观预约栏目请求
 *
 * @author liuxiaoqing45
 */
public class DeleteReservationColumnRequest extends BaseMallIDRequest {

    /** 栏目ID（必填） */
    @NotNull(message = "栏目ID不能为空")
    private Long id;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
}