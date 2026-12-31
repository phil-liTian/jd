package com.jd.mallcoo.invitelease.service.core.client.tuan.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
public class GetTuanListByIdsRequest {
    public GetTuanListByIdsRequest(List<Long> tuanIDList) {
        TuanIDList = tuanIDList;
    }

    public GetTuanListByIdsRequest() {
    }

    /**
     * 需要查询的TuanID集合【必填】
     */
    public List<Long> TuanIDList;
    /**
     * 对展示进行过滤
     */
    public Boolean ShowLimit ;
    /**
     * 状态
     */
    public Integer Status ;
    /**
     *   上下架状态
     */
    public Integer ShelfStatusType ;
    //
    // 摘要:
    //     是否不展示
    public Boolean IsNotShow;
}
