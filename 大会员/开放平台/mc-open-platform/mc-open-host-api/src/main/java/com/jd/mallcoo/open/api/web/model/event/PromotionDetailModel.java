package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;
import java.util.List;

/**
 * 优惠详情模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class PromotionDetailModel {
    /**
     * 优惠ID
     */
    private Long promotionID;

    /**
     * 优惠名称
     */
    private String name;

    /**
     * 副标题
     */
    private String subTitle;

    /**
     * 优惠图片
     */
    private String photo;

    /**
     * 优惠内容
     */
    private String article;

    /**
     * 协议/条款
     */
    private String pact;

    /**
     * 开始时间
     */
    private Date startTime;

    /**
     * 结束时间
     */
    private Date endTime;

    /**
     * 排序
     */
    private Integer rank;

    /**
     * 优惠分类ID
     */
    private Long promotionCategoryID;

    /**
     * 优惠子分类ID
     */
    private Long promotionSubCategoryID;

    /**
     * 优惠券列表
     */
    private List<PromotionCoupon> couponList;

    /**
     * 小程序页面URL
     */
    private String miniPageUrl;

    /**
     * 页面URL
     */
    private String pageUrl;

    /**
     * 优惠券信息
     */
    @Data
    @NoArgsConstructor
    @AllArgsConstructor
    public static class PromotionCoupon {
        /**
         * 券类型
         */
        private Integer couponType;

        /**
         * 券名称
         */
        private String couponName;
    }
}
