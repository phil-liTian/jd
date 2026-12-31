package com.jd.mallcoo.invitelease.api.core.client.tuan.dto;

import java.util.List;

/**
 * 获取团购限时活动列表响应
 * 对应 C# GoodsLimitActivityListResponse
 * @author mallcoo
 */
public class GetGoodsLimitActivityListResponse {
    /**
     * 团购限时活动列表
     */
    public List<GoodsLimitActivityResultModel> ActivityList;

    /**
     * 记录总数
     */
    public Long Count;

    public static class GoodsLimitActivityResultModel {
        /**
         * 活动ID
         */
        public Long ID;

        /**
         * 商场ID
         */
        public Long MallId;

        /**
         * 活动名称
         */
        public String Name;

        /**
         * 活动类型
         */
        public Integer Type;

        /**
         * 标签名称
         */
        public String TagName;

        /**
         * 商品数量
         */
        public Integer GoodsNumber;

        /**
         * 创建时间
         */
        public String CreateTime;
    }
}