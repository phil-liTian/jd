package com.jd.mallcoo.open.api.web.client.tuan.response;

import lombok.Data;

import java.util.List;

/**
 * 团购列表结果模型
 */
@Data
public class TuanListResultModel {
    /**
     * 团购列表
     */
    private List<TuanResultModel> tuans;

    /**
     * 记录条数
     */
    private Long count;
}