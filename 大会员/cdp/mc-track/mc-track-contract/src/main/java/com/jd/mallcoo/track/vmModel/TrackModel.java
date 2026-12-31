package com.jd.mallcoo.track.vmModel;

import lombok.Data;

/**
 * 埋点模型类，聚合埋点数据的完整信息。
 * <p>包含推广渠道、用户信息、页面信息、地理位置等。</p>
 */
@Data
public class TrackModel {

    /**
     * 推广渠道
     */
    private String PromotionChannel;

    /**
     * 渠道名称
     */
    private String AppName;

    /**
     * 商城 ID
     */
    private Long MallID;

    /**
     * 店铺 ID
     */
    private Long ShopID;

    /**
     * 用户与应用绑定唯一标识
     */
    private String UUID;

    /**
     * 登录用户 ID
     */
    private Long UserID;

    /**
     * 绑定的 ID
     */
    private String RefID;

    /**
     * 绑定的名称
     */
    private String RefName;

    /**
     * 手机品牌
     */
    private String MobileBrand;

    /**
     * 手机系统版本
     */
    private String MobileSysVersion;

    /**
     * 页面视图信息
     */
    private PageViewInfo PageInfo;

    /**
     * 地理位置信息
     */
    private LocationInfo Location;
}
