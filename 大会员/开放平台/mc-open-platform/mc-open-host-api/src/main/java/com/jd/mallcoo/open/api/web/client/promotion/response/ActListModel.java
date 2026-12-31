package com.jd.mallcoo.open.api.web.client.promotion.response;

import lombok.Data;

import java.util.List;

/**
 * 活动列表模型
 */
@Data
public class ActListModel {
    /**
     * 优惠列表
     */
    private List<SPModel> spModelList;

    /**
     * 活动列表
     */
    private List<SPModel> saModelList;

    /**
     * 团购列表
     */
    private List<SGModel> sgModelList;
}