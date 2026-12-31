package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-08-17
 */
public class GetBatchShopsRequest {
    /**
     * 根据Mall IDs，Shop IDs获取其对应的商户基本信息
     */
    private List<GetBatchShopsReqModel> GetBatchShopsReqModel;

    public List<GetBatchShopsRequest.GetBatchShopsReqModel> getGetBatchShopsReqModel() {
        return GetBatchShopsReqModel;
    }

    public void setGetBatchShopsReqModel(List<GetBatchShopsRequest.GetBatchShopsReqModel> getBatchShopsReqModel) {
        GetBatchShopsReqModel = getBatchShopsReqModel;
    }

    public static class  GetBatchShopsReqModel{
        /**
         * 商户ID集合
         */
        private List<Long> shopIds;

        private long MallID;

        public List<Long> getShopIds() {
            return shopIds;
        }

        public void setShopIds(List<Long> shopIds) {
            this.shopIds = shopIds;
        }

        public long getMallID() {
            return MallID;
        }

        public void setMallID(long mallID) {
            MallID = mallID;
        }
    }
}
