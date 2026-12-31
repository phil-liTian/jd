package com.jd.mallcoo.service.core.service.othersys;

import com.jd.mallcoo.enums.basic.VerificationType;
import com.jd.mallcoo.pojo.othersys.ShopActivity;
import com.jd.mallcoo.pojo.othersys.ShopGroupon;
import com.jd.mallcoo.pojo.othersys.ShopPromotion;
import com.jd.mallcoo.service.core.repository.othersys.ShopActivityRepository;
import com.jd.mallcoo.service.core.repository.othersys.ShopGrouponRepository;
import com.jd.mallcoo.service.core.repository.othersys.ShopPromotionRepository;
import com.jd.mallcoo.service.core.repository.othersys.ShopRepository;
import com.jd.mallcoo.service.inner.contract.v1.put.model.PutInRuleModel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 商户关系操作service
 */
@Service
public class ShopRelationService {

    // 服务注入
    /**
     * 商户活动表 - 仓储
     */
    @Autowired
    private ShopActivityRepository saRepo;

    /**
     * 商户优惠表 - 仓储
     */
    @Autowired
    private ShopPromotionRepository spRepo;

    /**
     * 商户团购表 - 仓储
     */
    @Autowired
    private ShopGrouponRepository sgRepo;

    /**
     * 商户 - 仓储
     */
    @Autowired
    private ShopRepository shopRepo;

    /**
     * 更新商户表是否有团购
     *
     * @param cvrInfo   券模板信息
     * @param grouponID 团购ID
     * @param picmID    投放ID
     */
    public void updateShopHasGroupon(PutInRuleModel cvrInfo, long grouponID, long picmID) {
        if (cvrInfo.getVerification() != VerificationType.ShopVerification.getCode() || cvrInfo.getJoinShopList() == null || cvrInfo.getJoinShopList().isEmpty()) {
            return;
        }

        // 取得商户ID集合
        List<Long> shopIDList = cvrInfo.getJoinShopList().stream().map(x -> x.getID()).collect(Collectors.toList());
        if (shopIDList.isEmpty()) {
            return;
        }
        // 更新
        shopRepo.updateHasGroupon(shopIDList);

        // 批量新增商户与团购的关系数据
        List<ShopGroupon> sgList = new ArrayList<>();
        for (var joinShop : cvrInfo.getJoinShopList()) {
            ShopGroupon sg = new ShopGroupon();
            sg.setCVRID(cvrInfo.getID());
            sg.setMallID(joinShop.getMallID());
            sg.setGrouponID(grouponID);
            sg.setShopID(joinShop.getID());
            sg.setPICMID(picmID);
            sgList.add(sg);
        }
        sgRepo.insertBatch(sgList);
    }

    /**
     * 更新商户表是否有活动
     *
     * @param cvrInfo    券模板信息
     * @param activityID 活动ID
     * @param picmID     投放ID
     */
    public void updateShopHasActivity(PutInRuleModel cvrInfo, long activityID, long picmID) {
        if (cvrInfo.getVerification() != VerificationType.ShopVerification.getCode() || cvrInfo.getJoinShopList() == null || cvrInfo.getJoinShopList().isEmpty()) {
            return;
        }

        // 取得商户ID集合
        List<Long> shopIDList = cvrInfo.getJoinShopList().stream().map(x -> x.getID()).collect(Collectors.toList());
        if (shopIDList.isEmpty()) {
            return;
        }
        // 更新
        shopRepo.updateHasActivity(shopIDList);

        // 批量新增商户与活动的关系数据
        List<ShopActivity> saList = new ArrayList<>();
        for (var joinShop : cvrInfo.getJoinShopList()) {
            ShopActivity sa = new ShopActivity();
            sa.setCVRID(cvrInfo.getID());
            sa.setMallID(joinShop.getMallID());
            sa.setActivityID(activityID);
            sa.setShopID(joinShop.getID());
            sa.setPICMID(picmID);
            saList.add(sa);
        }
        saRepo.insertBatch(saList);
    }

    /**
     * 更新商户表是否有优惠
     *
     * @param cvrInfo     券模板信息
     * @param promotionID 优惠ID
     * @param picmID      投放ID
     */
    public void updateShopHasPromotion(PutInRuleModel cvrInfo, long promotionID, long picmID) {
        if (cvrInfo.getVerification() != VerificationType.ShopVerification.getCode() || cvrInfo.getJoinShopList() == null || cvrInfo.getJoinShopList().isEmpty()) {
            return;
        }

        // 取得商户ID集合
        List<Long> shopIDList = cvrInfo.getJoinShopList().stream().map(x -> x.getID()).collect(Collectors.toList());
        if (shopIDList.isEmpty()) {
            return;
        }
        // 更新
        shopRepo.updateHasPromotion(shopIDList);

        // 批量新增商户与优惠的关系数据
        List<ShopPromotion> spList = new ArrayList<>();
        for (var joinShop : cvrInfo.getJoinShopList()) {
            ShopPromotion sp = new ShopPromotion();
            sp.setCVRID(cvrInfo.getID());
            sp.setMallID(joinShop.getMallID());
            sp.setPromotionID(promotionID);
            sp.setShopID(joinShop.getID());
            sp.setPICMID(picmID);
            spList.add(sp);
        }
        spRepo.insertBatch(spList);
    }

    /**
     * 删除商户表与 团购、活动、优惠的对应关系
     *
     * @param putInChannelID 投放渠道ID
     * @param picmID         投放ID
     */
    public void deleteRelation(long putInChannelID, long picmID) {
        switch ((int) putInChannelID) {
            case 3:
                // 通过投放ID删除优惠与商户的关系数据
                spRepo.deleteByPicmID(picmID);
                break;
            case 4:
                // 通过投放ID删除团购与商户的关系数据
                sgRepo.deleteByPicmID(picmID);
                break;
            case 2:
                // 通过投放ID删除活动与商户的关系数据
                saRepo.deleteByPicmID(picmID);
                break;
        }
    }
}
