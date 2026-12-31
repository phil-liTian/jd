package com.jd.mallcoo.cardvoucher.mp.service.cms;


import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple3;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.ContractShop;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.GetMallListByGroupIDModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.MallBaseInfoModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.ShopHasPwdInfoModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.SubGroupBaseInfoModel;
import com.jd.mallcoo.cardvoucher.contract.entity.MallCommercialType;
import com.jd.mallcoo.cardvoucher.contract.entity.ShopPromotion;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.rule.PutInCouponManage;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.PutInCouponManageRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.shared.*;
import com.jd.mallcoo.mall.entity.Shop;
import com.jd.mallcoo.spmall.pojo.MallConfig;
import com.jd.mallcoo.spmall.pojo.ShopActivity;
import com.jd.mallcoo.spmall.pojo.ShopConfig;
import com.jd.mallcoo.spmall.pojo.ShopGroupon;
import com.jd.mallcoo.spmall.pojo.group.Mall;
import com.jd.mallcoo.spmall.pojo.group.MallGroup;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * CMS系统相关服务
 * 对应 C#: Mc.CardVoucher.MP.Service.CMS.CMSService
 */
@Service
public class CMSService {

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private ShopRepository shopRepository;

    @Autowired
    private ShopConfigRepository shopConfigRepository;

    @Autowired
    private MallConfigRepository mallConfigRepository;

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

    @Autowired
    private PutInCouponManageRepository putInCouponManageRepository;

    @Autowired
    private ShopPromotionRepository shopPromotionRepository;

    @Autowired
    private ShopGrouponRepository shopGrouponRepository;

    @Autowired
    private ShopActivityRepository shopActivityRepository;

    @Autowired
    private MallGroupRepository mallGroupRepository;

    /**
     * 通过商户ID集合 获取其对应的商户基础信息
     *
     * @param shopIDList 商户ID集合
     * @return 商户列表
     */
    public List<Shop> getShopListByIDs(List<Long> shopIDList) {
        return shopRepository.getListByIDs(shopIDList);
    }

    /**
     * 通过商户ID 获取其对应的商户基础信息
     *
     * @param shopID 商户ID
     * @return 商户
     */
    public Shop getShopByID(long shopID) {
        List<Long> shopIDList = new ArrayList<>();
        shopIDList.add(shopID);
        List<Shop> shopList = shopRepository.getListByIDs(shopIDList);
        return shopList.isEmpty() ? null : shopList.get(0);
    }

    /**
     * 获取商户验证控件相关数据
     *
     * @param mallID 商场ID
     * @return 元组(商户列表, 业态列表, 是否开启口令核销)
     */
    public Tuple3<List<ContractShop>, List<MallCommercialType>, Boolean> getShopVerificationData(long mallID) {
        if (mallID < 1) {
            return new Tuple3<>(null, null, null);
        }

        MallConfig mallConfig = mallConfigRepository.getByMallID(mallID);
        if (mallConfig == null) {
            mallConfig = new MallConfig();
            mallConfig.setIsHasPasswordForVerify(false);
        }

        List<Shop> shopList = shopRepository.getListByMallID(mallID);
        List<Long> shopIds = shopList.stream().map(Shop::getId).distinct().toList();
        List<ShopConfig> shopConfigList = shopConfigRepository.getListByMallIDAndShopIDs(mallID, shopIds);

        // 根据ShopID去重
        shopConfigList = shopConfigList.stream()
                .collect(Collectors.collectingAndThen(
                        Collectors.toMap(ShopConfig::getShopID, sc -> sc, (existing, replacement) -> existing),
                        map -> new ArrayList<>(map.values())
                ));

        // 判断业态数据是否为独有业态和商户数据是否存在
        if (shopList != null) {
            // 独有业态
            List<MallCommercialType> mcList = new ArrayList<>();
            List<ContractShop> sList = new ArrayList<>();

            // 通过一级业态ID分组
            shopList.stream()
                    .collect(Collectors.groupingBy(Shop::getCommercialTypeID))
                    .forEach((key, value) -> {
                        if (!value.isEmpty()) {

                            mcList.add(new MallCommercialType(Long.valueOf(value.get(0).getCommercialTypeID()), 0, value.get(0).getCommercialTypeName()));
                        }
                    });

            // 循环生成传输实体
            for (Shop item : shopList) {
                boolean hasPasswordForVerify = false;

                ShopConfig shopConfig = shopConfigList.stream()
                        .filter(sc -> sc.getShopID() == item.getId())
                        .findFirst()
                        .orElse(null);

                if (shopConfig != null) {
                    hasPasswordForVerify = shopConfig.getPasswordForVerify() != null && !shopConfig.getPasswordForVerify().trim().isEmpty();
                }

                ContractShop contractShop = new ContractShop();
                contractShop.setID(item.getId());
                contractShop.setName(item.getName());
                contractShop.setLogo(item.getLogo());
                contractShop.setTypeID(item.getCommercialTypeID());
                contractShop.setMct(new MallCommercialType(Long.valueOf(item.getCommercialTypeID()), 0,item.getCommercialTypeName()));
                contractShop.setHasPasswordForVerify(hasPasswordForVerify);
                contractShop.setFunModuleList(null);
                sList.add(contractShop);
            }

            return new Tuple3<>(sList, mcList, mallConfig.getIsHasPasswordForVerify());
        } else {
            return new Tuple3<>(null, null, mallConfig.getIsHasPasswordForVerify());
        }
    }

    /**
     * 获取商场名称
     *
     * @param mallID 商场ID
     * @return 商场名称
     */
    public String getByMallName(long mallID) {
        Mall mall = mallRepository.getMallBaseInfo(mallID);
        return mall == null ? "" : mall.getName();
    }

    /**
     * 获取商场基础信息
     *
     * @param mallID 商场ID
     * @return 商场
     */
    public Mall getMallByID(long mallID) {
        return mallRepository.getMallBaseInfo(mallID);
    }

    /**
     * 通过IDList获取商户
     *
     * @param IDList ID列表
     * @param mid    商场ID
     * @return ID列表
     */
    public List<Long> getByIDList(List<Long> IDList, long mid) {
        return shopRepository.getByIDList(IDList, mid);
    }

    /**
     * 通过ID查询shop名称
     *
     * @param shopID ID
     * @return 商户名称
     */
    public String getShopName(long shopID) {
        Shop shopEntity = shopRepository.get(shopID);
        return shopEntity != null ? shopEntity.getName() : "";
    }

    /**
     * 通过商场ID查询商场配置
     *
     * @param mallID 商场ID
     * @return 商场配置
     */
    public MallConfig getMallConfig(long mallID) {
        return mallConfigRepository.getByMallID(mallID);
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
        // 查询出当前商场下投放到优惠渠道的券模板数据
        List<PutInCouponManage> picmList = putInCouponManageRepository.getListByMallIDAndChannelIDAndCVRID(mallID, 3, cvrID);
        if (picmList == null || picmList.isEmpty()) {
            return;
        }

        CardVoucherRule cvr = cardVoucherRuleRepository.get(new QueryWrapper<CardVoucherRule>().eq("_id", cvrID));
        if (cvr == null || cvr.getJoinShopList() == null) {
            return;
        }

        List<Long> shopIDList = cvr.getJoinShopList().stream().map(t->t.getId()).collect(Collectors.toList());
        if (shopIDList.isEmpty()) {
            return;
        }

        // 更新
        shopRepository.updateHasPromotion(mallID, shopIDList, true);

        // 取得上面查出投放信息所有的投放ID
        List<Long> picmIDList = picmList.stream().map(t->t.getId()).collect(Collectors.toList());
        // 通过投放ID删除优惠与商户的关系数据
        shopPromotionRepository.deleteByPICMIDs(picmIDList);

        // 批量新增商户与优惠的关系数据
        // 获取所有正常的投放（不包括删除的）
        List<PutInCouponManage> picmNormalList = picmList.stream().filter(x -> x.getState() != State.Deleted.getCode()).collect(Collectors.toList());
        if (picmNormalList.isEmpty()) {
            return;
        }

        List<ShopPromotion> spList = new ArrayList<>();
        for (PutInCouponManage picm : picmNormalList) {
            for (var item1 : cvr.getJoinShopList()) {
                ShopPromotion sp = new ShopPromotion();
                sp.setCvrID(cvrID);
                sp.setMallID(mallID);
                sp.setPromotionID(Long.parseLong(picm.getThirdPartyID()));
                sp.setShopID(item1.getId());
                sp.setPicmID(picm.getId());
                spList.add(sp);
            }
        }

        shopPromotionRepository.insertBatch(spList);
    }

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
        // 查询出当前商场下投放到团购渠道的券模板数据
        List<PutInCouponManage> picmList = putInCouponManageRepository.getListByMallIDAndChannelIDAndCVRID(mallID, 4, cvrID);
        if (picmList == null || picmList.isEmpty()) {
            return;
        }

        CardVoucherRule cvr = cardVoucherRuleRepository.get(new QueryWrapper<CardVoucherRule>().eq("_id", cvrID));
        if (cvr == null || cvr.getJoinShopList() == null) {
            return;
        }

        List<Long> shopIDList = cvr.getJoinShopList().stream().map(t->t.getId()).collect(Collectors.toList());
        if (shopIDList.isEmpty()) {
            return;
        }

        // 更新
        shopRepository.updateHasGroupon(mallID, shopIDList, true);

        // 取得上面查出投放信息所有的投放ID
        List<Long> picmIDList = picmList.stream().map(t->t.getId()).collect(Collectors.toList());
        // 通过投放ID删除团购与商户的关系数据
        shopGrouponRepository.deleteByPICMIDs(picmIDList);

        // 批量新增商户与团购的关系数据
        List<PutInCouponManage> picmNormalList = picmList.stream().filter(x -> x.getState() != State.Deleted.getCode()).collect(Collectors.toList());
        if (picmNormalList.isEmpty()) {
            return;
        }

        List<ShopGroupon> sgList = new ArrayList<>();
        for (PutInCouponManage picm : picmNormalList) {
            for (var item1 : cvr.getJoinShopList()) {
                ShopGroupon sg = new ShopGroupon();
                sg.setCVRID(cvrID);
                sg.setMallID(mallID);
                sg.setGrouponID(Long.parseLong(picm.getThirdPartyID()));
                sg.setShopID(item1.getId());
                sg.setPICMID(picm.getId());
                sgList.add(sg);
            }
        }

        shopGrouponRepository.insertBatch(sgList);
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
        // 查询出当前商场下投放到活动渠道的券模板数据
        List<PutInCouponManage> picmList = putInCouponManageRepository.getListByMallIDAndChannelIDAndCVRID(mallID, 2, cvrID);
        if (picmList == null || picmList.isEmpty()) {
            return;
        }

        CardVoucherRule cvr = cardVoucherRuleRepository.get(new QueryWrapper<CardVoucherRule>().eq("_id", cvrID));
        if (cvr == null || cvr.getJoinShopList() == null) {
            return;
        }

        List<Long> shopIDList = cvr.getJoinShopList().stream().map(t->t.getId()).collect(Collectors.toList());
        if (shopIDList.isEmpty()) {
            return;
        }

        // 更新
        shopRepository.updateHasActivity(mallID, shopIDList, true);

        // 取得上面查出投放信息所有的投放ID
        List<Long> picmIDList = picmList.stream().map(t->t.getId()).collect(Collectors.toList());
        // 通过投放ID删除活动与商户的关系数据
        shopActivityRepository.deleteByPICMIDs(picmIDList);

        // 批量新增商户与活动的关系数据
        List<PutInCouponManage> picmNormalList = picmList.stream().filter(x -> x.getState() != State.Deleted.getCode()).collect(Collectors.toList());
        if (picmNormalList.isEmpty()) {
            return;
        }

        List<ShopActivity> saList = new ArrayList<>();
        for (PutInCouponManage picm : picmNormalList) {
            for (var item1 : cvr.getJoinShopList()) {
                ShopActivity sa = new ShopActivity();
                sa.setCVRID(cvrID);
                sa.setMallID(mallID);
                sa.setActivityID(Long.parseLong(picm.getThirdPartyID()));
                sa.setShopID(item1.getId());
                sa.setPICMID(picm.getId());
                saList.add(sa);
            }
        }

        shopActivityRepository.insertBatch(saList);
    }

//    /**
//     * 获取商场及其对应子集团基本信息
//     *
//     * @param groupID 集团ID
//     * @return 模型
//     */
//    public GetMallListByGroupIDModel getMallListVerify(long groupID) {
//        GetMallListByGroupIDModel model = new GetMallListByGroupIDModel();
//        model.setData(getMallBaseInfoList(groupID, 0));
//        model.setData2(new ArrayList<>());
//
//        // 集团（注：crm3.0中已经没有子集团概念了）
//        MallGroup mallGroup = mallGroupRepository.get(groupID);
//        if (mallGroup != null) {
//            SubGroupBaseInfoModel subGroup = new SubGroupBaseInfoModel();
//            subGroup.setId(mallGroup.getId());
//            subGroup.setName(mallGroup.getName());
//            model.getData2().add(subGroup);
//        }
//
//        return model;
//    }

    /**
     * 获取带核销口令开关的商户基本数据集合
     *
     * @param groupID 集团ID
     * @param mallID  商场ID
     * @return 列表
     */
    public List<ShopHasPwdInfoModel> getShopVerifyAndHasPwd(long groupID, long mallID) {
        List<Mall> mallList = mallRepository.getMallBaseInfoList(groupID, mallID);
        List<Long> mallIDs = mallList.stream().map(Mall::getId).collect(Collectors.toList());

        // 获取其对应的商场配置信息
        List<MallConfig> mallConfigList = mallConfigRepository.getListByMallIDs(mallIDs);

        // 获取其下的所有商户信息
        List<Shop> shopList = shopRepository.getListByMallIDsAndStatus(mallIDs);
        List<Long> shopIDs = shopList.stream().map(Shop::getId).collect(Collectors.toList());

        // 获取所有商户对应的商户配置信息
        List<ShopConfig> shopConfigList = shopConfigRepository.getListByShopIDs(shopIDs);

        // 拼接结果集
        List<ShopHasPwdInfoModel> shopHPInfoList = new ArrayList<>();
        for (Shop shop : shopList) {
            ShopHasPwdInfoModel shopHPInfo = new ShopHasPwdInfoModel();
            shopHPInfo.setId(shop.getId());
            shopHPInfo.setMallID(shop.getMallID());
            shopHPInfo.setName(shop.getName());
            shopHPInfo.setLogo(shop.getLogo());
            shopHPInfoList.add(shopHPInfo);

            // 看商场配置中是否开启了口令核销，如果没有开启则不用管商户配置了
            MallConfig mallConfig = mallConfigList.stream().filter(x -> x.getMallID() == shop.getMallID()).findFirst().orElse(null);
            if (mallConfig == null || !Boolean.TRUE.equals(mallConfig.getIsHasPasswordForVerify())) {
                continue;
            }

            // 如果商场开启了口令核销，还需要看商户是否开启口令核销
            ShopConfig shopConfig = shopConfigList.stream().filter(x -> x.getShopID() == shop.getId()).findFirst().orElse(null);
            if (shopConfig != null) {
                shopHPInfo.setHasPasswordForVerify(shopConfig.getPasswordForVerify() != null && !shopConfig.getPasswordForVerify().trim().isEmpty());
            }
        }

        return shopHPInfoList;
    }

    /**
     * 获取指定商场或集团下所有商场的基本信息
     *
     * @param groupID 集团ID
     * @param mallID  商场ID
     * @return 列表
     */
    public List<MallBaseInfoModel> getMallBaseInfoList(long groupID, long mallID) {
        List<Mall> mallBaseInfoList = mallRepository.getMallBaseInfoList(groupID, mallID);

        // 拼接结果集
        List<MallBaseInfoModel> mallInfoList = new ArrayList<>();
        for (Mall mall : mallBaseInfoList) {
            MallBaseInfoModel mallModel = new MallBaseInfoModel();
            mallModel.setId(mall.getId());
            mallModel.setName(mall.getName());
            mallModel.setLogo(mall.getLogo());
            mallModel.setGroupID(mall.getGroupID() != null ? mall.getGroupID() : 0);
            mallModel.setSubGroupID(mall.getSubGroupID() != null ? mall.getSubGroupID() : 0);
            mallInfoList.add(mallModel);
        }

        return mallInfoList;
    }

    /**
     * 获取指定商场对应的集团ID
     *
     * @param mallID 商场ID
     * @return 集团ID
     */
    public long getGroupIDByMall(long mallID) {
        Mall mall = mallRepository.getMallBaseInfo(mallID);
        if (mall == null || mall.getGroupID() == null) {
            return 0;
        }
        return mall.getGroupID();
    }

    /**
     * 商户名自动补全
     *
     * @param mallID   商场ID
     * @param name     商户名
     * @param pageSize 返回结果条数
     * @return 列表
     */
    public List<Shop> autoCompleteShop(long mallID, String name, int pageSize) {
        return shopRepository.autoComplete(mallID, name, pageSize);
    }

    /**
     * 商户 - 根据ID集合获取正常状态的ID集合（用于剔除异常状态的商户）
     *
     * @param shopIDList ID列表
     * @return 列表
     */
    public List<Shop> getShopBaseListByIDsNormal(List<Long> shopIDList) {
        return shopRepository.getBaseListByIDsNormal(shopIDList);
    }


}
