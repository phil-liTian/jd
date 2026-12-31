package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-08-17
 */
public class BatchShopsModel {
    /**
     * 根据商场ID集合，商户ID集合获取其对应的商户基本信息
      */
    public List<BatchShopsItemModel> GetBatchShopsResModelList;
    public static class BatchShopsItemModel {
        /**
         * 商场ID
         */
        public long MallID;
        /**
         * 商场名
         */
        public String MallName;
        /**
         * 商户集合
         */

        public List<BatchShopInfo> ShopList;
    }

    public static class BatchShopInfo
    {
        /**
         * 商户ID
         */
        public long ShopID;
        /**
         * 商户名
          */
        public String Name;
        /**
         *  商户自定义编号
          */
        public String ShopCode;
        /**
         *  商户Logo
          */
        public String ShopLogo;
        /**
         * 商户地址
         */
        public String Address;
        /**
         * 业态ID
          */
        public Long TypeID ;
        /**
         * 业态名
         */
        public String TypeName ;
        /**
         *  商户状态
          */
        public Integer Status ;
    }

}
