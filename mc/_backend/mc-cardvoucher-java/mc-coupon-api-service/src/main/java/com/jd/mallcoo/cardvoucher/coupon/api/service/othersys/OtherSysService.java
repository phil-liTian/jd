package com.jd.mallcoo.cardvoucher.coupon.api.service.othersys;

import com.jd.mallcoo.cardvoucher.contract.entity.ShopActivity;
import com.jd.mallcoo.cardvoucher.contract.entity.ShopGroupon;
import com.jd.mallcoo.cardvoucher.contract.entity.ShopPromotion;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.othersys.*;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.putin.PutInCouponManageRepository;
import com.jd.mallcoo.cardvoucher.dto.v1.querycvr.model.MallCommercialType;
import com.jd.mallcoo.cardvoucher.dto.v1.querycvr.model.ShopVerificationModel;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.rule.PutInCouponManage;
import com.jd.mallcoo.cardvoucher.entity.rule.JoinShop;
import com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType;
import com.jd.mallcoo.spmall.pojo.MallConfig;
import com.jd.mallcoo.spmall.pojo.Shop;
import com.jd.mallcoo.spmall.pojo.ShopConfig;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.*;
import java.util.stream.Collectors;

/**
 * OtherSys系统相关服务
 * 对应 C#: Mc.Coupon.API.Service.OtherSysService
 */
@Slf4j
@Service
public class OtherSysService {

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

//    @Autowired
//    private ShopRepository shopRepository;
//
//    @Autowired
//    private ShopPromotionRepository shopPromotionRepository;
//
//    @Autowired
//    private ShopGrouponRepository shopGrouponRepository;
//
//    @Autowired
//    private ShopActivityRepository shopActivityRepository;

    @Autowired
    private PutInCouponManageRepository putInCouponManageRepository;

//    @Autowired
//    private MallConfigRepository mallConfigRepository;

//    @Autowired
//    private ShopConfigRepository shopConfigRepository;

    /**
     * 更新商户表是否有团购
     *
     * @param mallID    商场ID
     * @param cvrID     券模板ID
     * @param isPutin   是否为投放调用
     * @param grouponID 团购ID
     * @param picmID    投放ID
     */
    public void updateShopHasGroupon(long mallID, long cvrID, boolean isPutin, long grouponID, long picmID) {
//        // 是否为投放调用
//        if (isPutin) {
//            // 获取券模板信息
//            CardVoucherRule cvrinfo = cardVoucherRuleRepository.getByCVRIDAndMallID(cvrID, mallID);
//            // 判断是否为商户核销
//            if (cvrinfo.getVerification() == VerificationType.ShopVerification.getCode()) {
//                if (cvrinfo.getJoinShopList() == null || cvrinfo.getJoinShopList().isEmpty()) {
//                    return;
//                }
//                // 取得商户ID集合
//                List<Long> shopIDList = cvrinfo.getJoinShopList().stream()
//                        .map(JoinShop::getId)
//                        .collect(Collectors.toList());
//                if (shopIDList.isEmpty()) {
//                    return;
//                }
//                // 更新
////                shopRepository.updateHasGroupon(mallID, shopIDList, true);
//
//                // 批量新增商户与团购的关系数据
//                List<ShopGroupon> sgList = new ArrayList<>();
//                for (Long item : shopIDList) {
//                    ShopGroupon sg = new ShopGroupon();
//                    sg.setCvrID(cvrID);
//                    sg.setMallID(mallID);
//                    sg.setGrouponID(grouponID);
//                    sg.setShopID(item);
//                    sg.setPicmID(picmID);
//                    sgList.add(sg);
//                }
////                shopGrouponRepository.insertBatch(sgList);
//            }
//        } else {
//            // 查询出当前商场下投放到优惠渠道的券模板数据
//            List<PutInCouponManage> picmList = putInCouponManageRepository.getListByMallIDAndChannelIDAndCVRID(
//                    mallID, 4, cvrID);
//
//            if (picmList == null || picmList.isEmpty()) {
//                return;
//            }
//
//            // 取得已经投放到优惠渠道的券模板ID集合
//            List<Long> cvrIDList = picmList.stream().map(PutInCouponManage::getCardVoucherRuleID).collect(Collectors.toList());
//            if (cvrIDList.isEmpty()) {
//                return;
//            }
//
//            CardVoucherRule cvr = cardVoucherRuleRepository.getById(cvrID);
//            if (cvr == null || cvr.getJoinShopList() == null) {
//                return;
//            }
//
//            List<Long> shopIDList = cvr.getJoinShopList().stream()
//                    .map(JoinShop::getId)
//                    .collect(Collectors.toList());
//            if (shopIDList.isEmpty()) {
//                return;
//            }
//            // 更新
////            shopRepository.updateHasGroupon(mallID, shopIDList, true);
//
//            // 取得上面查出投放信息所有的投放ID
//            List<Long> picmIDList = picmList.stream().map(PutInCouponManage::getId).collect(Collectors.toList());
//            // 通过投放ID删除团购与商户的关系数据
//            shopGrouponRepository.deleteByPICMIDs(picmIDList);
//
//            // 批量新增商户与团购的关系数据
//            List<ShopGroupon> sgList = new ArrayList<>();
//            for (PutInCouponManage item0 : picmList) {
//                for (JoinShop item1 : cvr.getJoinShopList()) {
//                    ShopGroupon sg = new ShopGroupon();
//                    sg.setCvrID(cvrID);
//                    sg.setMallID(mallID);
//                    sg.setGrouponID(item0.getThirdPartyID() != null ? Long.valueOf(item0.getThirdPartyID()) : 0);
//                    sg.setShopID(item1.getId());
//                    sg.setPicmID(item0.getId());
//                    sgList.add(sg);
//                }
//            }
//            shopGrouponRepository.insertBatch(sgList);
//        }
    }

    /**
     * 更新商户表是否有活动
     *
     * @param mallID     商场ID
     * @param cvrID      券模板ID
     * @param isPutin    是否为投放调用
     * @param activityID 活动ID
     * @param picmID     投放ID
     */
    public void updateShopHasActivity(long mallID, long cvrID, boolean isPutin, long activityID, long picmID) {
//        // 是否为投放调用
//        if (isPutin) {
//            // 获取券模板信息
//            CardVoucherRule cvrinfo = cardVoucherRuleRepository.getByCVRIDAndMallID(cvrID, mallID);
//            // 判断是否为商户核销
//            if (cvrinfo.getVerification() == VerificationType.ShopVerification.getCode()) {
//                if (cvrinfo.getJoinShopList() == null || cvrinfo.getJoinShopList().isEmpty()) {
//                    return;
//                }
//                // 取得商户ID集合
//                List<Long> shopIDList = cvrinfo.getJoinShopList().stream()
//                        .map(JoinShop::getId)
//                        .collect(Collectors.toList());
//                if (shopIDList.isEmpty()) {
//                    return;
//                }
//                // 更新
//                shopRepository.updateHasActivity(mallID, shopIDList, true);
//
//                // 批量新增商户与活动的关系数据
//                List<ShopActivity> saList = new ArrayList<>();
//                for (Long item : shopIDList) {
//                    ShopActivity sa = new ShopActivity();
//                    sa.setCvrID(cvrID);
//                    sa.setMallID(mallID);
//                    sa.setActivityID(activityID);
//                    sa.setShopID(item);
//                    sa.setPicmID(picmID);
//                    saList.add(sa);
//                }
//                shopActivityRepository.insertBatch(saList);
//            }
//        } else {
//            // 查询出当前商场下投放到优惠渠道的券模板数据
//            List<PutInCouponManage> picmList = putInCouponManageRepository.getListByMallIDAndChannelIDAndCVRID(
//                    mallID, 4, cvrID);
//
//            if (picmList == null || picmList.isEmpty()) {
//                return;
//            }
//
//            // 取得已经投放到优惠渠道的券模板ID集合
//            List<Long> cvrIDList = picmList.stream().map(PutInCouponManage::getCardVoucherRuleID).collect(Collectors.toList());
//            if (cvrIDList.isEmpty()) {
//                return;
//            }
//
//            CardVoucherRule cvr = cardVoucherRuleRepository.getById(cvrID);
//            if (cvr == null || cvr.getJoinShopList() == null) {
//                return;
//            }
//
//            List<Long> shopIDList = cvr.getJoinShopList().stream()
//                    .map(JoinShop::getId)
//                    .collect(Collectors.toList());
//            if (shopIDList.isEmpty()) {
//                return;
//            }
//            // 更新
//            shopRepository.updateHasActivity(mallID, shopIDList, true);
//
//            // 取得上面查出投放信息所有的投放ID
//            List<Long> picmIDList = picmList.stream().map(PutInCouponManage::getId).collect(Collectors.toList());
//            // 通过投放ID删除活动与商户的关系数据
//            shopActivityRepository.deleteByPICMIDs(picmIDList);
//
//            // 批量新增商户与活动的关系数据
//            List<ShopActivity> saList = new ArrayList<>();
//            for (PutInCouponManage item0 : picmList) {
//                for (JoinShop item1 : cvr.getJoinShopList()) {
//                    ShopActivity sa = new ShopActivity();
//                    sa.setCvrID(cvrID);
//                    sa.setMallID(mallID);
//                    sa.setActivityID(item0.getThirdPartyID() != null ? Long.valueOf(item0.getThirdPartyID()) : 0);
//                    sa.setShopID(item1.getId());
//                    sa.setPicmID(item0.getId());
//                    saList.add(sa);
//                }
//            }
//            shopActivityRepository.insertBatch(saList);
//        }
    }

    /**
     * 更新商户表是否有优惠
     *
     * @param mallID      商场ID
     * @param cvrID       券模板ID
     * @param isPutin     是否为投放调用
     * @param promotionID 优惠ID
     * @param picmID      投放ID
     */
    public void updateShopHasPromotion(long mallID, long cvrID, boolean isPutin, long promotionID, long picmID) {
//        // 是否为投放调用
//        if (isPutin) {
//            // 获取券模板信息
//            CardVoucherRule cvrinfo = cardVoucherRuleRepository.getByCVRIDAndMallID(cvrID, mallID);
//            // 判断是否为商户核销
//            if (cvrinfo.getVerification() == VerificationType.ShopVerification.getCode()) {
//                if (cvrinfo.getJoinShopList() == null || cvrinfo.getJoinShopList().isEmpty()) {
//                    return;
//                }
//                // 取得商户ID集合
//                List<Long> shopIDList = cvrinfo.getJoinShopList().stream()
//                        .map(JoinShop::getId)
//                        .collect(Collectors.toList());
//                if (shopIDList.isEmpty()) {
//                    return;
//                }
//                // 更新
//                shopRepository.updateHasPromotion(mallID, shopIDList, true);
//
//                // 批量新增商户与优惠的关系数据
//                List<ShopPromotion> spList = new ArrayList<>();
//                for (Long item : shopIDList) {
//                    ShopPromotion sp = new ShopPromotion();
//                    sp.setCvrID(cvrID);
//                    sp.setMallID(mallID);
//                    sp.setPromotionID(promotionID);
//                    sp.setShopID(item);
//                    sp.setPicmID(picmID);
//                    spList.add(sp);
//                }
//                shopPromotionRepository.insertBatch(spList);
//            }
//        } else {
//            // 查询出当前商场下投放到优惠渠道的券模板数据 (PutInChannelID = 3 表示优惠渠道)
//            List<PutInCouponManage> picmList = putInCouponManageRepository.getListByMallIDAndChannelIDAndCVRID(
//                    mallID, 3, cvrID);
//
//            if (picmList == null || picmList.isEmpty()) {
//                return;
//            }
//
//            // 取得已经投放到优惠渠道的券模板ID集合
//            List<Long> cvrIDList = picmList.stream().map(PutInCouponManage::getCardVoucherRuleID).collect(Collectors.toList());
//            if (cvrIDList.isEmpty()) {
//                return;
//            }
//
//            CardVoucherRule cvr = cardVoucherRuleRepository.getById(cvrID);
//            if (cvr == null || cvr.getJoinShopList() == null) {
//                return;
//            }
//
//            List<Long> shopIDList = cvr.getJoinShopList().stream()
//                    .map(JoinShop::getId)
//                    .collect(Collectors.toList());
//            if (shopIDList.isEmpty()) {
//                return;
//            }
//            // 更新
//            shopRepository.updateHasPromotion(mallID, shopIDList, true);
//
//            // 取得上面查出投放信息所有的投放ID
//            List<Long> picmIDList = picmList.stream().map(PutInCouponManage::getId).collect(Collectors.toList());
//            // 通过投放ID删除优惠与商户的关系数据
//            shopPromotionRepository.deleteByPICMIDs(picmIDList);
//
//            // 批量新增商户与优惠的关系数据
//            List<ShopPromotion> spList = new ArrayList<>();
//            for (PutInCouponManage item0 : picmList) {
//                for (JoinShop item1 : cvr.getJoinShopList()) {
//                    ShopPromotion sp = new ShopPromotion();
//                    sp.setCvrID(cvrID);
//                    sp.setMallID(mallID);
//                    sp.setPromotionID(item0.getThirdPartyID() != null ? Long.valueOf(item0.getThirdPartyID()) : 0);
//                    sp.setShopID(item1.getId());
//                    sp.setPicmID(item0.getId());
//                    spList.add(sp);
//                }
//            }
//            shopPromotionRepository.insertBatch(spList);
//        }
    }

//    /**
//     * 获取商户验证控件相关数据
//     *
//     * @param mallID  商场ID
//     * @param shopIDs 商户ID集合
//     * @return 商户验证控件数据
//     */
//    public Map<String, Object> getShopVerification(long mallID, List<Long> shopIDs) {
//        if (mallID < 1 || shopIDs == null || shopIDs.isEmpty()) {
//            return null;
//        }
//
//        MallConfig mallConfig = mallConfigRepository.getByMallID(mallID);
//        if (mallConfig == null) {
//            mallConfig = new MallConfig();
//            mallConfig.setIsHasPasswordForVerify(false);
//        }
//
//        List<Shop> shopList = shopRepository.getListCommercialType(shopIDs);
//        if (shopList == null || shopList.isEmpty()) {
//            Map<String, Object> result = new HashMap<>();
//            result.put("shopList", null);
//            result.put("commercialTypeList", null);
//            result.put("hasPasswordForVerify", mallConfig.getIsHasPasswordForVerify());
//            return result;
//        }
//
//        var shopIds = shopList.stream().mapToLong(Shop::getId).distinct().boxed().toList();
//        List<ShopConfig> shopConfigList = shopConfigRepository.getListByMallIDAndShopIDs(mallID, shopIds);
//        // 根据ShopID去重
//        shopConfigList = shopConfigList.stream()
//                .collect(Collectors.collectingAndThen(
//                        Collectors.toMap(ShopConfig::getShopID, s -> s, (existing, replacement) -> existing),
//                        map -> new ArrayList<>(map.values())
//                ));
//        Map<Long, ShopConfig> shopConfigMap = shopConfigList.stream()
//                .collect(Collectors.toMap(ShopConfig::getShopID, s -> s));
//
//        // 独有业态处理
//        List<MallCommercialType> mcList = new ArrayList<>();
//        List<ShopVerificationModel> sList = new ArrayList<>();
//
//        // 通过一级业态ID分组
//        Map<Integer, List<Shop>> grouped = shopList.stream()
//                .collect(Collectors.groupingBy(s -> s.getCommercialTypeID()));
//
//        // 循环取得分组后的业态数据
//        for (Map.Entry<Integer, List<Shop>> entry : grouped.entrySet()) {
//            Shop firstShop = entry.getValue().get(0);
//            MallCommercialType mct = new MallCommercialType();
//            mct.setId((long)firstShop.getCommercialTypeID());
//            mct.setParentId(0);
//            mct.setName(firstShop.getCommercialTypeName() );
//            mcList.add(mct);
//        }
//
//        // 循环生成传输实体
//        for (Shop shop : shopList) {
//            boolean hasPasswordForVerify = false;
//            if (shopConfigMap.containsKey(shop.getId())) {
//                ShopConfig sc = shopConfigMap.get(shop.getId());
//                hasPasswordForVerify = sc.getPasswordForVerify() != null && !sc.getPasswordForVerify().isEmpty();
//            }
//
//            MallCommercialType mct = new MallCommercialType();
//            mct.setId((long)shop.getCommercialTypeID() );
//            mct.setName(shop.getCommercialTypeName());
//            mct.setParentId(0);
//
//            ShopVerificationModel svm = new ShopVerificationModel();
//            svm.setId(shop.getId());
//            svm.setName(shop.getName());
//            svm.setLogo(shop.getLogo());
//            svm.setMct(mct);
//            svm.setHasPasswordForVerify(hasPasswordForVerify);
//            svm.setFunModuleList(null);
//            sList.add(svm);
//        }
//
//        Map<String, Object> result = new HashMap<>();
//        result.put("shopList", sList);
//        result.put("commercialTypeList", mcList);
//        result.put("hasPasswordForVerify", mallConfig.getIsHasPasswordForVerify());
//        return result;
//    }
}
