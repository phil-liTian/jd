package com.jd.mallcoo.mp.common.client.shoppingmall.dto.response;

import lombok.Data;

import java.util.List;

/**
 * 分页数据
 * 对应 C#: PageData<T>
 */
@Data
public class PageData<T> {

    /**
     * 总数
     */
    private Long count;

    /**
     * 数据列表
     */
    private List<T> data;
}
