package com.jd.mallcoo.tuan.mp.contract.response;

import com.jd.mallcoo.tuan.mp.contract.model.MallCardTypeObj;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/**
 * 团购详情响应实体类
 */
@Data
public class TuanEditResponse {

    /**
     * 团购优惠信息
     */
    private TuanOfferDto tuanOffer = new TuanOfferDto();

    /**
     * 团购详情
     */
    private TuanDetailDto tuanDetail = new TuanDetailDto();

    /**
     * 商品信息列表
     */
    private List<GoodsInfoDto> goodsInfoList = new ArrayList<>();

    /**
     * 团购日志列表
     */
    private List<Map<String, String>> tuanLogList = new ArrayList<>();

    /**
     * 团购详情链接地址
     */
    private String linkUrl;

    /**
     * 会员卡列表
     */
    private List<MallCardTypeObj> cardList = new  ArrayList<>();

    /**
     * 全局配置信息
     */
    private GlobalConfigDto globalConfigInfo = new GlobalConfigDto();

    /**
     * 是否开启仅会员服务
     */
    private boolean isOpenMembershipOnlyService;

    /**
     * 是否开启付费团购服务
     */
    private boolean isOpenPaiedGroupService;

    /**
     * 是否复制团购
     */
    private boolean isCopyTuan = false;

    /**
     * 付费会员卡等级列表
     */
    private List<MallCardTypeObj> paidMembercardLevelList;
}