package com.jd.mallcoo.mp.mp.core.business.coupon;

import com.jd.mallcoo.mp.mp.contract.dto.CouponMsgRes;
import com.jd.mallcoo.mp.mp.contract.dto.VoucherBonusViewModel;
import com.jd.mallcoo.mp.mp.core.business.AutoIncrementedBusiness;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionSign;
import com.jd.mallcoo.mp.pojo.entity.promotion.RewardPlan;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 优惠券业务实现类
 * 对应C#中的 Mc.Mall.MP.Business.MallcooCouponBusiness
 * 提供优惠券的查询、投放和发放功能
 */
@Service
public class CouponBusinessImpl implements CouponService {

    @Autowired
    private AutoIncrementedBusiness autoIncrementedBusiness;

    private Long mallID;
    private Long updaterID;
    private String updater;
    private List<RewardPlan> rewardPlanList;

    public CouponBusinessImpl() {
    }

    public CouponBusinessImpl(List<RewardPlan> rewardPlanList) {
        this.rewardPlanList = rewardPlanList;
    }

    public CouponBusinessImpl(Long mallID, Long updaterID, String updater) {
        this.mallID = mallID;
        this.updater = updater;
        this.updaterID = updaterID;
    }

    @Override
    public List<VoucherBonusViewModel> getDetails() {
        List<VoucherBonusViewModel> planList = new ArrayList<>();
        
        if (rewardPlanList == null || rewardPlanList.isEmpty()) {
            return planList;
        }

        // 组装查询参数
        List<GetCouponRuleIn> putInIDList = new ArrayList<>();
        
        for (RewardPlan rpvm : rewardPlanList) {
            VoucherBonusViewModel vm = new VoucherBonusViewModel();
            vm.setId(rpvm.getId());
            vm.setCardVoucherID(rpvm.getCardVoucherID());
            vm.setUseNumber(rpvm.getUseNumber());
            vm.setPerDayLimite(rpvm.getPerDayLimite());
            vm.setRefID(rpvm.getRefID());
            vm.setPerLimit(rpvm.getPerLimit());
            vm.setEpedMaxGet(rpvm.getEPEDMaxGet());
            vm.setEDMaxGetInfinite(rpvm.getIsEDMaxGetInfinite());
            vm.setEPMaxGetInfinite(rpvm.getIsEPMaxGetInfinite());
            vm.setCardVoucherTypeID(rpvm.getCardVoucherTypeID());
            vm.setCardVoucherTypeName("");
            vm.setRewardTitle(rpvm.getRewardTitle());
            planList.add(vm);

            if (rpvm.getCardVoucherID() != null && rpvm.getRefID() != null) {
                GetCouponRuleIn in = new GetCouponRuleIn();
                in.setCvrid(rpvm.getCardVoucherID());
                in.setPutInID(rpvm.getRefID());
                putInIDList.add(in);
            }
        }

        // 调用外部API获取券规则详
        // 原C#: Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync
        if (!putInIDList.isEmpty()) {
            GetCouponRuleListResult apiResult = callGetCouponRuleList(putInIDList);
            
            if (apiResult != null && apiResult.isSuccess() && apiResult.getRuleList() != null) {
                for (CouponRuleOut ruleOut : apiResult.getRuleList()) {
                    Long id = ruleOut.getId();
                    VoucherBonusViewModel rpvm = findByCardVoucherIDAndRefID(planList, id, ruleOut.getPutInID());
                    if (rpvm != null) {
                        rpvm.setCardVoucherTypeName(getTypeDesc(ruleOut.getType()));
                        rpvm.setCardVoucherNo(ruleOut.getRuleNo());
                        rpvm.setRewardTitle(ruleOut.getName());
                        rpvm.setCardVoucherImg(ruleOut.getCoverImage() != null && ruleOut.getCoverImage().length() > 21 
                            ? ruleOut.getCoverImage().substring(21) : "");
                        rpvm.setInventory(ruleOut.getStoreCount() != null ? ruleOut.getStoreCount().longValue() : 0L);
                        rpvm.setAvailable(ruleOut.getStoreOverGount() != null ? ruleOut.getStoreOverGount().longValue() : 0L);
                        rpvm.setUseNumber(ruleOut.getPutInStoreCount() != null ? ruleOut.getPutInStoreCount().longValue() : 0L);
                        rpvm.setBalanceUseNumber(ruleOut.getPutInStoreOverGount() != null ? ruleOut.getPutInStoreOverGount().longValue() : 0L);
                        rpvm.setProvide(getVerificationDesc(ruleOut.getVerification()));
                        rpvm.setIsSupportPassword(ruleOut.isPwdForVerify() ? "" : "");
                        rpvm.setCardVoucherStatus("审核通过");
                        rpvm.setEpedMaxGet(ruleOut.getEPEDMaxGet() != null ? ruleOut.getEPEDMaxGet().longValue() : 0L);
                        rpvm.setPerLimit(ruleOut.getEPMaxGet() != null ? ruleOut.getEPMaxGet().longValue() : 0L);
                        rpvm.setPerDayLimite(ruleOut.getEDMaxGet() != null ? ruleOut.getEDMaxGet().longValue() : 0L);
                        rpvm.setBalancePerDayLimite(ruleOut.getEDMaxGetOverplus() != null ? ruleOut.getEDMaxGetOverplus().longValue() : 0L);
                        if (ruleOut.getJoinShopList() != null) {
                            for (ShopInfo shop : ruleOut.getJoinShopList()) {
                                rpvm.getProvideShopList().add(shop.getName());
                            }
                        }
                    }
                }
            }
        }
        
        return planList;
    }

    @Override
    public CouponMsgRes couponPutIn(Promotion oldModel, Promotion newModel) {
        CouponMsgRes res = new CouponMsgRes();
        res.setCode(-1);
        
        List<RewardPlan> putinCouponList = new ArrayList<>();
        List<RewardPlan> newPutinCouponList = newModel == null ? null : newModel.getRewardPlanList();
        List<RewardPlan> oldPutinCouponList = oldModel == null ? null : oldModel.getRewardPlanList();

        // 场景1: 添加新投
        if (oldModel == null && newModel != null && newPutinCouponList != null && !newPutinCouponList.isEmpty()) {
            return handleAddPutIn(newModel, newPutinCouponList);
        }

        // 场景2: 删除有�投
        if ((newPutinCouponList == null || newPutinCouponList.isEmpty()) && newModel != null 
                && oldModel != null && oldPutinCouponList != null && !oldPutinCouponList.isEmpty()) {
            return handleDeleteAllPutIn(oldModel, oldPutinCouponList);
        }

        // 场景3: 编辑投放
        if (oldModel != null && newModel != null && newPutinCouponList != null && !newPutinCouponList.isEmpty()) {
            return handleEditPutIn(oldModel, newModel, newPutinCouponList, oldPutinCouponList);
        }

        res.setMsg("没有处理");
        res.setNewRewardPlan(new ArrayList<>());
        return res;
    }

    @Override
    public CouponMsgRes sendCoupon(Promotion promotion, PromotionSign obj, com.jd.mallcoo.mp.mp.core.business.coupon.UserCModel userInfo) {
        CouponMsgRes res = new CouponMsgRes();

        if (promotion == null || promotion.getRewardPlanList() == null
                || promotion.getRewardPlanList().isEmpty()) {
            res.setCode(-1);
            res.setMsg("活动信息不完");
            return res;
        }

        // 构建发�优惠券参数
        SendCouponParam param = new SendCouponParam();
        param.setIsAllSuccess(true);
        param.setMallID(promotion.getMallID());
        param.setChangeChannel(1); // Activity
        param.setChangePlatform(1); // Web
        param.setReceiveState(1); // Receive

        SendCouponUserInfo user = new SendCouponUserInfo();
        user.setBusinessID(null);
        user.setNickName(userInfo != null ? userInfo.getNickName() : "");
        user.setUserName(obj != null ? obj.getUserName() : "");
        user.setCardNo(obj != null && obj.getCardNo() != null ? obj.getCardNo() : "");
        user.setMobile(obj != null ? obj.getMobile() : "");
        user.setPicmid(promotion.getRewardPlanList().get(0).getRefID());
        user.setTraceID(obj != null && obj.getIdentityID() != null ?
                Long.valueOf(obj.getIdentityID().replaceAll("[^0-9]", "").substring(0, Math.min(18, obj.getIdentityID().replaceAll("[^0-9]", "").length()))) : null);
        user.setUserID(obj != null ? obj.getUid() : null);

        param.getUserList().add(user);

        // 调用外部API发�优惠券
        SendCouponResult apiResult = callSendCoupon(param);

        if (apiResult == null || !apiResult.isSuccess()) {
            res.setCode(-1);
            res.setMsg("发券失败");
            return res;
        }

        SendCouponModel resModel = apiResult.getFirstResult();
        if (resModel == null) {
            res.setCode(-1);
            res.setMsg("发券失败");
            return res;
        }

        if (resModel.getCode() == 1003) { // CouponReceive
            res.setCode(1003);
            res.setMsg("已领");
            return res;
        }

        if (resModel.getCode() != 1) { // Success
            res.setCode(-1);
            res.setMsg("发券失败");
            return res;
        }

        if (resModel.getCode() == 2002) { // EDGetInventoryShortage
            res.setCode(2002);
            res.setMsg("券已被领光！");
            return res;
        }

        res.setCode(1);
        res.setMsg("");
        res.setCouponID(resModel.getCviid());
        return res;
    }

    /**
     * 处理新增优惠券投
     */
    private CouponMsgRes handleAddPutIn(Promotion newModel, List<RewardPlan> newPutinCouponList) {
        CouponMsgRes res = new CouponMsgRes();
        List<RewardPlan> putinCouponList = new ArrayList<>();

        try {
            // 获取使用类型
            Long putInChannel = getUsedForType(newModel.getUsedForType());

            List<PutInCouponEntity> addList = new ArrayList<>();
            for (RewardPlan item : newPutinCouponList) {
                Long rewardPlanId = autoIncrementedBusiness.getIncValue("Promotion", "RewardPlanID");
                item.setId(rewardPlanId);
                item.setRefID(0L);
                addList.add(buildPutInCouponEntity(item, putInChannel, newModel.getId(), newModel.getName(), item.getUseNumber()));
            }

            // 调用外部API
            PutInCouponBatchResult apiResult = callPutInCouponBatch(mallID, updaterID, updater, addList, null, null);
            
            if (apiResult != null && apiResult.isSuccess()) {
                res.setCode(1);
                putinCouponList.addAll(assemblePutInCouponList(apiResult.getItemResult(), addList, newPutinCouponList));
            } else {
                res.setCode(apiResult != null ? apiResult.getCode() : -1);
                res.setMsg(apiResult != null ? apiResult.getMessage() : "投放失败");
            }
            res.setNewRewardPlan(putinCouponList);
            return res;
        } catch (Exception ex) {
            res.setCode(-1);
            res.setMsg("添加出现异常");
            return res;
        }
    }

    /**
     * 处理删除有优惠券投放
     */
    private CouponMsgRes handleDeleteAllPutIn(Promotion oldModel, List<RewardPlan> oldPutinCouponList) {
        CouponMsgRes res = new CouponMsgRes();

        try {
            Long putInChannel = getUsedForType(oldModel.getUsedForType());
            List<PutInCouponEntity> delList = new ArrayList<>();
            for (RewardPlan item : oldPutinCouponList) {
                delList.add(buildPutInCouponEntity(item, putInChannel, oldModel.getId(), oldModel.getName(), 0L));
            }

            PutInCouponBatchResult apiResult = callPutInCouponBatch(mallID, updaterID, updater, null, null, delList);
            
            if (apiResult != null && apiResult.isSuccess()) {
                res.setCode(1);
            } else {
                res.setCode(apiResult != null ? apiResult.getCode() : -1);
                res.setMsg(apiResult != null ? apiResult.getMessage() : "删除失败");
            }
            res.setNewRewardPlan(new ArrayList<>());
            return res;
        } catch (Exception ex) {
            res.setCode(-1);
            res.setMsg("删除老的出现异常");
            return res;
        }
    }

    /**
     * 处理编辑优惠券投
     */
    private CouponMsgRes handleEditPutIn(Promotion oldModel, Promotion newModel, 
                                         List<RewardPlan> newPutinCouponList, List<RewardPlan> oldPutinCouponList) {
        CouponMsgRes res = new CouponMsgRes();
        List<RewardPlan> putinCouponList = new ArrayList<>();
        
        Long putInChannel = getUsedForType(oldModel.getUsedForType());
        List<PutInCouponEntity> editAddList = new ArrayList<>();
        List<PutInCouponEntity> editEditList = new ArrayList<>();
        List<PutInCouponEntity> editDelList = new ArrayList<>();
        List<RewardPlan> remainingOldList = oldPutinCouponList != null ? new ArrayList<>(oldPutinCouponList) : new ArrayList<>();

        for (RewardPlan item : newPutinCouponList) {
            RewardPlan old = null;
            if (remainingOldList != null && !remainingOldList.isEmpty()) {
                for (RewardPlan oldItem : remainingOldList) {
                    if (oldItem.getId() != null && oldItem.getId().equals(item.getId())) {
                        old = oldItem;
                        break;
                    }
                }
            }
            
            if (old != null) {
                // 编辑现有
                item.setRefID(old.getRefID());
                long storeCount = item.getUseNumber() != null && old.getUseNumber() != null 
                    ? item.getUseNumber() - old.getUseNumber() : 0;
                editEditList.add(buildPutInCouponEntity(item, putInChannel, oldModel.getId(), oldModel.getName(), storeCount));
                remainingOldList.remove(old);
            } else {
                // 新增
                Long rewardPlanId = autoIncrementedBusiness.getIncValue("Promotion", "RewardPlanID");
                item.setId(rewardPlanId);
                editAddList.add(buildPutInCouponEntity(item, putInChannel, newModel.getId(), newModel.getName(), item.getUseNumber()));
            }
        }

        // 处理剩余的旧券（要删除的
        for (RewardPlan item : remainingOldList) {
            editDelList.add(buildPutInCouponEntity(item, putInChannel, oldModel.getId(), oldModel.getName(), 0L));
        }

        try {
            PutInCouponBatchResult apiResult = callPutInCouponBatch(mallID, updaterID, updater, editAddList, editEditList, editDelList);
            
            if (apiResult != null && apiResult.isSuccess()) {
                res.setCode(1);
                List<PutInCouponEntity> allList = new ArrayList<>();
                allList.addAll(editAddList);
                allList.addAll(editEditList);
                putinCouponList.addAll(assemblePutInCouponList(apiResult.getItemResult(), allList, newPutinCouponList));
            } else {
                res.setCode(apiResult != null ? apiResult.getCode() : -1);
                res.setMsg(apiResult != null ? apiResult.getMessage() : "修改失败");
            }
            res.setNewRewardPlan(putinCouponList);
            return res;
        } catch (Exception ex) {
            res.setCode(-1);
            res.setMsg("修改出现异常");
            return res;
        }
    }

    /**
     * 获取使用类型对应的投放渠
     */
    private Long getUsedForType(Integer usedForType) {
        if (usedForType != null && usedForType == 2) {
            return 2L; // Activity
        }
        return 3L; // 其他
    }

    /**
     * 构建投放实体
     */
    private PutInCouponEntity buildPutInCouponEntity(RewardPlan model, Long putInChannel, Long promotionID, String promotionName, Long storeCount) {
        PutInCouponEntity entity = new PutInCouponEntity();
        entity.setCardVoucherRuleID(model.getCardVoucherID());
        entity.setEdMaxGet(model.getPerDayLimite() != null ? model.getPerDayLimite().intValue() : 0);
        entity.setEpMaxGet(model.getPerLimit() != null ? model.getPerLimit().intValue() : 0);
        entity.setId(model.getRefID());
        entity.setIsEDMaxGetInfinite(model.getIsEDMaxGetInfinite() != null ? model.getIsEDMaxGetInfinite() : true);
        entity.setIsEPMaxGetInfinite(model.getIsEPMaxGetInfinite() != null ? model.getIsEPMaxGetInfinite() : true);
        entity.setPutInChannelID(putInChannel != null ? putInChannel.intValue() : 2);
        entity.setStoreCount(storeCount != null ? storeCount.intValue() : 0);
        entity.setThirdPartyID(promotionID);
        entity.setThirdPartyName(promotionName);
        entity.setThirdPartyItemID(model.getId());
        entity.setEpedMaxGet(model.getEPEDMaxGet() != null ? model.getEPEDMaxGet().intValue() : 0);
        entity.setIsEPEDMaxGetInfinite(model.getEPEDMaxGet() == null || model.getEPEDMaxGet() == 0);
        entity.setType(model.getCardVoucherTypeID() != null ? model.getCardVoucherTypeID() : 2);
        return entity;
    }

    /**
     * 组装投放后的优惠券列
     */
    private List<RewardPlan> assemblePutInCouponList(Map<String, PutInEntity> itemResult, List<PutInCouponEntity> add, List<RewardPlan> newCouponList) {
        List<RewardPlan> list = new ArrayList<>();
        List<PutInEntity> entityList = new ArrayList<>();

        if (itemResult != null && add != null) {
            for (PutInCouponEntity item : add) {
                String key = item.getThirdPartyID() + "" + item.getThirdPartyItemID();
                PutInEntity d = itemResult.get(key);
                if (d != null) {
                    entityList.add(d);
                }
            }
        }

        for (RewardPlan item : newCouponList) {
            PutInEntity d = null;
            if (item.getCardVoucherID() != null) {
                for (PutInEntity entity : entityList) {
                    if (item.getCardVoucherID().equals(entity.getCardVoucherRuleID())) {
                        d = entity;
                        break;
                    }
                }
            }
            if (d != null) {
                item.setRefID(d.getPutInID());
                try {
                    item.setRewardTitle(URLDecoder.decode(item.getRewardTitle(), "UTF-8"));
                } catch (UnsupportedEncodingException e) {
                    // 解码失败，保持原标题
                }
                list.add(item);
            }
        }
        return list;
    }

    private VoucherBonusViewModel findByCardVoucherIDAndRefID(List<VoucherBonusViewModel> list, Long cardVoucherID, Long refID) {
        for (VoucherBonusViewModel vm : list) {
            if (vm.getCardVoucherID() != null && vm.getCardVoucherID().equals(cardVoucherID) 
                    && vm.getRefID() != null && vm.getRefID().equals(refID)) {
                return vm;
            }
        }
        return null;
    }

    // ==================== 外部API调用方法 ====================

    private GetCouponRuleListResult callGetCouponRuleList(List<GetCouponRuleIn> putInIDList) {
        // 调用优惠券中心API获取券规则列
        // 原C#: Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync
        return null;
    }

    private PutInCouponBatchResult callPutInCouponBatch(Long mallID, Long userID, String userName,
                                                         List<PutInCouponEntity> addList,
                                                         List<PutInCouponEntity> updateList,
                                                         List<PutInCouponEntity> deleteList) {
        // 调用优惠券中心API进行批量投放
        // 原C#: Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync
        return null;
    }

    private SendCouponResult callSendCoupon(SendCouponParam param) {
        // 调用优惠券中心API发�优惠券
        // 原C#: Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon
        return null;
    }

    private String getTypeDesc(Integer type) {
        // 获取券类型描
        return "";
    }

    private String getVerificationDesc(Integer verification) {
        // 获取核销方式描述
        return "";
    }

    // ==================== Getters and Setters ====================
    public Long getMallID() { return mallID; }
    public void setMallID(Long mallID) { this.mallID = mallID; }
    public Long getUpdaterID() { return updaterID; }
    public void setUpdaterID(Long updaterID) { this.updaterID = updaterID; }
    public String getUpdater() { return updater; }
    public void setUpdater(String updater) { this.updater = updater; }
    public List<RewardPlan> getRewardPlanList() { return rewardPlanList; }
    public void setRewardPlanList(List<RewardPlan> rewardPlanList) { this.rewardPlanList = rewardPlanList; }

    // ==================== 内部DTO ====================
    public static class GetCouponRuleIn {
        private Long cvrid;
        private Long putInID;
        public Long getCvrid() { return cvrid; }
        public void setCvrid(Long cvrid) { this.cvrid = cvrid; }
        public Long getPutInID() { return putInID; }
        public void setPutInID(Long putInID) { this.putInID = putInID; }
    }

    public static class GetCouponRuleListResult {
        private boolean success;
        private List<CouponRuleOut> ruleList;
        public boolean isSuccess() { return success; }
        public void setSuccess(boolean success) { this.success = success; }
        public List<CouponRuleOut> getRuleList() { return ruleList; }
        public void setRuleList(List<CouponRuleOut> ruleList) { this.ruleList = ruleList; }
    }

    public static class CouponRuleOut {
        private Long id;
        private Long putInID;
        private Integer type;
        private String ruleNo;
        private String name;
        private String coverImage;
        private Integer storeCount;
        private Integer storeOverGount;
        private Integer putInStoreCount;
        private Integer putInStoreOverGount;
        private Integer verification;
        private boolean pwdForVerify;
        private Integer epedMaxGet;
        private Integer epMaxGet;
        private Integer edMaxGet;
        private Integer edMaxGetOverplus;
        private List<ShopInfo> joinShopList;
        // Getters and Setters...
        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public Long getPutInID() { return putInID; }
        public void setPutInID(Long putInID) { this.putInID = putInID; }
        public Integer getType() { return type; }
        public void setType(Integer type) { this.type = type; }
        public String getRuleNo() { return ruleNo; }
        public void setRuleNo(String ruleNo) { this.ruleNo = ruleNo; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getCoverImage() { return coverImage; }
        public void setCoverImage(String coverImage) { this.coverImage = coverImage; }
        public Integer getStoreCount() { return storeCount; }
        public void setStoreCount(Integer storeCount) { this.storeCount = storeCount; }
        public Integer getStoreOverGount() { return storeOverGount; }
        public void setStoreOverGount(Integer storeOverGount) { this.storeOverGount = storeOverGount; }
        public Integer getPutInStoreCount() { return putInStoreCount; }
        public void setPutInStoreCount(Integer putInStoreCount) { this.putInStoreCount = putInStoreCount; }
        public Integer getPutInStoreOverGount() { return putInStoreOverGount; }
        public void setPutInStoreOverGount(Integer putInStoreOverGount) { this.putInStoreOverGount = putInStoreOverGount; }
        public Integer getVerification() { return verification; }
        public void setVerification(Integer verification) { this.verification = verification; }
        public boolean isPwdForVerify() { return pwdForVerify; }
        public void setPwdForVerify(boolean pwdForVerify) { this.pwdForVerify = pwdForVerify; }
        public Integer getEPEDMaxGet() { return epedMaxGet; }
        public void setEPEDMaxGet(Integer epedMaxGet) { this.epedMaxGet = epedMaxGet; }
        public Integer getEPMaxGet() { return epMaxGet; }
        public void setEPMaxGet(Integer epMaxGet) { this.epMaxGet = epMaxGet; }
        public Integer getEDMaxGet() { return edMaxGet; }
        public void setEDMaxGet(Integer edMaxGet) { this.edMaxGet = edMaxGet; }
        public Integer getEDMaxGetOverplus() { return edMaxGetOverplus; }
        public void setEDMaxGetOverplus(Integer edMaxGetOverplus) { this.edMaxGetOverplus = edMaxGetOverplus; }
        public List<ShopInfo> getJoinShopList() { return joinShopList; }
        public void setJoinShopList(List<ShopInfo> joinShopList) { this.joinShopList = joinShopList; }
    }

    public static class ShopInfo {
        private String name;
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
    }

    public static class PutInCouponEntity {
        private Long id;
        private Long cardVoucherRuleID;
        private Integer edMaxGet;
        private Integer epMaxGet;
        private Boolean isEDMaxGetInfinite;
        private Boolean isEPMaxGetInfinite;
        private Integer putInChannelID;
        private Integer storeCount;
        private Long thirdPartyID;
        private String thirdPartyName;
        private Long thirdPartyItemID;
        private Integer epedMaxGet;
        private Boolean isEPEDMaxGetInfinite;
        private Integer type;
        // Getters and Setters...
        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public Long getCardVoucherRuleID() { return cardVoucherRuleID; }
        public void setCardVoucherRuleID(Long cardVoucherRuleID) { this.cardVoucherRuleID = cardVoucherRuleID; }
        public Integer getEdMaxGet() { return edMaxGet; }
        public void setEdMaxGet(Integer edMaxGet) { this.edMaxGet = edMaxGet; }
        public Integer getEpMaxGet() { return epMaxGet; }
        public void setEpMaxGet(Integer epMaxGet) { this.epMaxGet = epMaxGet; }
        public Boolean getIsEDMaxGetInfinite() { return isEDMaxGetInfinite; }
        public void setIsEDMaxGetInfinite(Boolean isEDMaxGetInfinite) { this.isEDMaxGetInfinite = isEDMaxGetInfinite; }
        public Boolean getIsEPMaxGetInfinite() { return isEPMaxGetInfinite; }
        public void setIsEPMaxGetInfinite(Boolean isEPMaxGetInfinite) { this.isEPMaxGetInfinite = isEPMaxGetInfinite; }
        public Integer getPutInChannelID() { return putInChannelID; }
        public void setPutInChannelID(Integer putInChannelID) { this.putInChannelID = putInChannelID; }
        public Integer getStoreCount() { return storeCount; }
        public void setStoreCount(Integer storeCount) { this.storeCount = storeCount; }
        public Long getThirdPartyID() { return thirdPartyID; }
        public void setThirdPartyID(Long thirdPartyID) { this.thirdPartyID = thirdPartyID; }
        public String getThirdPartyName() { return thirdPartyName; }
        public void setThirdPartyName(String thirdPartyName) { this.thirdPartyName = thirdPartyName; }
        public Long getThirdPartyItemID() { return thirdPartyItemID; }
        public void setThirdPartyItemID(Long thirdPartyItemID) { this.thirdPartyItemID = thirdPartyItemID; }
        public Integer getEpedMaxGet() { return epedMaxGet; }
        public void setEpedMaxGet(Integer epedMaxGet) { this.epedMaxGet = epedMaxGet; }
        public Boolean getIsEPEDMaxGetInfinite() { return isEPEDMaxGetInfinite; }
        public void setIsEPEDMaxGetInfinite(Boolean isEPEDMaxGetInfinite) { this.isEPEDMaxGetInfinite = isEPEDMaxGetInfinite; }
        public Integer getType() { return type; }
        public void setType(Integer type) { this.type = type; }
    }

    public static class PutInEntity {
        private Long putInID;
        private Long cardVoucherRuleID;
        public Long getPutInID() { return putInID; }
        public void setPutInID(Long putInID) { this.putInID = putInID; }
        public Long getCardVoucherRuleID() { return cardVoucherRuleID; }
        public void setCardVoucherRuleID(Long cardVoucherRuleID) { this.cardVoucherRuleID = cardVoucherRuleID; }
    }

    public static class PutInCouponBatchResult {
        private int code;
        private String message;
        private boolean success;
        private Map<String, PutInEntity> itemResult = new HashMap<>();
        public int getCode() { return code; }
        public void setCode(int code) { this.code = code; }
        public String getMessage() { return message; }
        public void setMessage(String message) { this.message = message; }
        public boolean isSuccess() { return success; }
        public void setSuccess(boolean success) { this.success = success; }
        public Map<String, PutInEntity> getItemResult() { return itemResult; }
        public void setItemResult(Map<String, PutInEntity> itemResult) { this.itemResult = itemResult; }
    }

    public static class SendCouponParam {
        private boolean isAllSuccess;
        private Long mallID;
        private Integer changeChannel;
        private Integer changePlatform;
        private Integer receiveState;
        private List<SendCouponUserInfo> userList = new ArrayList<>();
        // Getters and Setters...
        public boolean getIsAllSuccess() { return isAllSuccess; }
        public void setIsAllSuccess(boolean isAllSuccess) { this.isAllSuccess = isAllSuccess; }
        public Long getMallID() { return mallID; }
        public void setMallID(Long mallID) { this.mallID = mallID; }
        public Integer getChangeChannel() { return changeChannel; }
        public void setChangeChannel(Integer changeChannel) { this.changeChannel = changeChannel; }
        public Integer getChangePlatform() { return changePlatform; }
        public void setChangePlatform(Integer changePlatform) { this.changePlatform = changePlatform; }
        public Integer getReceiveState() { return receiveState; }
        public void setReceiveState(Integer receiveState) { this.receiveState = receiveState; }
        public List<SendCouponUserInfo> getUserList() { return userList; }
        public void setUserList(List<SendCouponUserInfo> userList) { this.userList = userList; }
    }

    public static class SendCouponUserInfo {
        private Long businessID;
        private String nickName;
        private String userName;
        private String cardNo;
        private String mobile;
        private Long picmid;
        private Long traceID;
        private Long userID;
        // Getters and Setters...
        public Long getBusinessID() { return businessID; }
        public void setBusinessID(Long businessID) { this.businessID = businessID; }
        public String getNickName() { return nickName; }
        public void setNickName(String nickName) { this.nickName = nickName; }
        public String getUserName() { return userName; }
        public void setUserName(String userName) { this.userName = userName; }
        public String getCardNo() { return cardNo; }
        public void setCardNo(String cardNo) { this.cardNo = cardNo; }
        public String getMobile() { return mobile; }
        public void setMobile(String mobile) { this.mobile = mobile; }
        public Long getPicmid() { return picmid; }
        public void setPicmid(Long picmid) { this.picmid = picmid; }
        public Long getTraceID() { return traceID; }
        public void setTraceID(Long traceID) { this.traceID = traceID; }
        public Long getUserID() { return userID; }
        public void setUserID(Long userID) { this.userID = userID; }
    }

    public static class SendCouponResult {
        private boolean success;
        private List<SendCouponModel> results;
        public boolean isSuccess() { return success; }
        public void setSuccess(boolean success) { this.success = success; }
        public List<SendCouponModel> getResults() { return results; }
        public void setResults(List<SendCouponModel> results) { this.results = results; }
        public SendCouponModel getFirstResult() {
            return results != null && !results.isEmpty() ? results.get(0) : null;
        }
    }

    public static class SendCouponModel {
        private int code;
        private Long cviid;
        public int getCode() { return code; }
        public void setCode(int code) { this.code = code; }
        public Long getCviid() { return cviid; }
        public void setCviid(Long cviid) { this.cviid = cviid; }
    }

    public static class UserCModel {
        private String nickName;
        public String getNickName() { return nickName; }
        public void setNickName(String nickName) { this.nickName = nickName; }
    }
}
