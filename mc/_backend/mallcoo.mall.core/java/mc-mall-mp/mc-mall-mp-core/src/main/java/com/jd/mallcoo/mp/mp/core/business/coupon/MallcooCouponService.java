package com.jd.mallcoo.mp.mp.core.business.coupon;

import com.jd.mallcoo.mp.mp.contract.dto.CouponMsgRes;
import com.jd.mallcoo.mp.mp.contract.dto.VoucherBonusViewModel;
import com.jd.mallcoo.mp.mp.core.business.AutoIncrementedBusiness;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.pojo.entity.promotion.RewardPlan;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionSign;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Slf4j
@Service
public class MallcooCouponService implements ICouponService {

    @Autowired
    private AutoIncrementedBusiness autoIncrementedBusiness;

    private Long mallID;
    private Long updaterID;
    private String updater;
    private List<RewardPlan> rewardPlanList;

    public MallcooCouponService() {
    }

    public MallcooCouponService(List<RewardPlan> rewardPlanList) {
        this.rewardPlanList = rewardPlanList;
    }

    public MallcooCouponService(Long mallID, Long updaterID, String updater) {
        this.mallID = mallID;
        this.updater = updater;
        this.updaterID = updaterID;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getUpdaterID() {
        return updaterID;
    }

    public void setUpdaterID(Long updaterID) {
        this.updaterID = updaterID;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public List<RewardPlan> getRewardPlanList() {
        return rewardPlanList;
    }

    public void setRewardPlanList(List<RewardPlan> rewardPlanList) {
        this.rewardPlanList = rewardPlanList;
    }

    public List<VoucherBonusViewModel> getDetails() {
        List<VoucherBonusViewModel> planList = new ArrayList<>();
        List<GetCouponRuleListIn> putInIDList = new ArrayList<>();

        if (rewardPlanList != null && !rewardPlanList.isEmpty()) {
            for (RewardPlan rpvm : rewardPlanList) {
                VoucherBonusViewModel vm = new VoucherBonusViewModel();
                vm.setId(rpvm.getId());
                vm.setCardVoucherID(rpvm.getCardVoucherID());
                vm.setUseNumber(rpvm.getUseNumber());
                vm.setPerDayLimite(rpvm.getPerDayLimite());
                vm.setRefID(rpvm.getRefID());
                vm.setPerLimit(rpvm.getPerLimit());
                vm.setEpedMaxGet(rpvm.getEPEDMaxGet());
                vm.setEDMaxGetInfinite(rpvm.getIsEDMaxGetInfinite() != null && rpvm.getIsEDMaxGetInfinite());
                vm.setEPMaxGetInfinite(rpvm.getIsEPMaxGetInfinite() != null && rpvm.getIsEPMaxGetInfinite());
                vm.setCardVoucherTypeID(rpvm.getCardVoucherTypeID() != null ? rpvm.getCardVoucherTypeID() : 0);
                vm.setCardVoucherTypeName("");
                vm.setRewardTitle(rpvm.getRewardTitle());
                planList.add(vm);

                GetCouponRuleListIn in = new GetCouponRuleListIn();
                in.setCvrid(rpvm.getCardVoucherID());
                in.setPutInID(rpvm.getRefID());
                putInIDList.add(in);
            }
        }

        if (!putInIDList.isEmpty()) {
            GetCouponRuleListParam param = new GetCouponRuleListParam();
            param.setGetCouponRuleInList(putInIDList);

            GetCouponRuleListResult d = getCouponRuleList(param);

            if (d != null && d.isSuccess()) {
                for (GetCouponRuleListOut t : d.getGetCouponRuleOutList()) {
                    long id = t.getId();
                    VoucherBonusViewModel rpvm = planList.stream()
                            .filter(s -> s.getCardVoucherID() != null && s.getCardVoucherID() == id && s.getRefID() != null && s.getRefID().equals(t.getPutInID()))
                            .findFirst()
                            .orElse(null);
                    if (rpvm != null) {
                        rpvm.setCardVoucherTypeName(t.getTypeDesc());
                        rpvm.setCardVoucherNo(t.getRuleNo());
                        rpvm.setRewardTitle(t.getName());
                        rpvm.setCardVoucherImg(t.getCoverImage() != null && t.getCoverImage().length() > 21 ? t.getCoverImage().substring(21) : "");
                        rpvm.setInventory(t.getStoreCount());
                        rpvm.setAvailable(t.getStoreOverGount());
                        rpvm.setUseNumber(t.getPutInStoreCount());
                        rpvm.setBalanceUseNumber(t.getPutInStoreOverGount());
                        rpvm.setProvide(t.getVerificationDesc() != null && t.getVerificationDesc().length() >= 2 ? t.getVerificationDesc().substring(0, 2) : "");
                        rpvm.setIsSupportPassword(t.getIsPwdForVerify() ? "是" : "否");
                        rpvm.setCardVoucherStatus("审核通过");
                        rpvm.setEpedMaxGet(t.getEPEDMaxGet());
                        rpvm.setPerLimit(t.getEPMaxGet());
                        rpvm.setPerDayLimite(t.getEDMaxGet());
                        rpvm.setBalancePerDayLimite(t.getEDMaxGetOverplus());
                        if (t.getJoinShopList() != null) {
                            if (rpvm.getProvideShopList() == null) {
                                rpvm.setProvideShopList(new ArrayList<>());
                            }
                            rpvm.getProvideShopList().addAll(
                                    t.getJoinShopList().stream().map(ShopInfo::getName).collect(Collectors.toList())
                            );
                        }
                    }
                }
                return planList;
            }
        }
        return planList;
    }

    public CouponMsgRes couponPutIn(Promotion oldModel, Promotion newModel) {
        CouponMsgRes res = new CouponMsgRes();

        List<RewardPlan> putinCouponList = new ArrayList<>();

        List<RewardPlan> newPutinCouponList = newModel == null ? null : newModel.getRewardPlanList();
        List<RewardPlan> oldPutinCouponList = oldModel == null ? null : oldModel.getRewardPlanList();

        if (oldModel == null && newModel != null && newPutinCouponList != null && !newPutinCouponList.isEmpty() && oldPutinCouponList == null) {
            List<PutInCouponEntity> add = new ArrayList<>();
            try {
                for (RewardPlan item : newPutinCouponList) {
                    item.setId(autoIncrementedBusiness.getIncValue("Promotion", "RewardPlanID"));
                    item.setRefID(0L);
                    add.add(getPutInThirdCouponModel(item, getUsedForType(newModel.getUsedForType()), newModel.getId(), newModel.getName(), item.getUseNumber() != null ? item.getUseNumber() : 0L));
                }

                PutInCouponsParam putParams = new PutInCouponsParam();
                putParams.setMallID(mallID);
                putParams.setUserID(updaterID);
                putParams.setUserName(updater);
                putParams.setAddPutInCoupon(add);

                PutInCouponsResult d = putInCouponBatchSync(putParams);

                if (d != null && d.isSuccess()) {
                    res.setCode(1);
                    putinCouponList.addAll(getputinCouponList(d.getItemResult(), add, newPutinCouponList));
                } else {
                    res.setCode(d != null ? d.getCode() : -1);
                    res.setMsg(d != null ? d.getMessage() : "投放失败");
                }
                res.setNewRewardPlan(putinCouponList);
                return res;
            } catch (Exception ex) {
                log.error("添加投放出现异常", ex);
                res.setCode(-1);
                res.setMsg("添加出现异常");
                return res;
            }
        }

        if ((newPutinCouponList == null || newPutinCouponList.isEmpty()) && newModel != null && oldModel != null && oldPutinCouponList != null && !oldPutinCouponList.isEmpty()) {
            List<PutInCouponEntity> del = new ArrayList<>();
            for (RewardPlan item : oldPutinCouponList) {
                del.add(getPutInThirdCouponModel(item, getUsedForType(oldModel.getUsedForType()), oldModel.getId(), oldModel.getName(), 0L));
            }

            try {
                PutInCouponsParam putParams = new PutInCouponsParam();
                putParams.setMallID(mallID);
                putParams.setUserID(updaterID);
                putParams.setUserName(updater);
                putParams.setDeletePutInCoupon(del);

                PutInCouponsResult d = putInCouponBatchSync(putParams);
                if (d != null && d.isSuccess()) {
                    res.setCode(1);
                } else {
                    res.setCode(d != null ? d.getCode() : -1);
                    res.setMsg(d != null ? d.getMessage() : "删除失败");
                }
                res.setNewRewardPlan(putinCouponList);
                return res;
            } catch (Exception ex) {
                log.error("删除老的投放出现异常", ex);
                res.setCode(-1);
                res.setMsg("删除老的出现异常");
                return res;
            }
        }

        if (oldModel != null && newModel != null && newPutinCouponList != null && !newPutinCouponList.isEmpty()) {
            List<PutInCouponEntity> editAdd = new ArrayList<>();
            List<PutInCouponEntity> editEdit = new ArrayList<>();
            List<PutInCouponEntity> editDel = new ArrayList<>();
            List<PutInCouponEntity> deitAll = new ArrayList<>();

            List<RewardPlan> oldListCopy = oldPutinCouponList != null ? new ArrayList<>(oldPutinCouponList) : new ArrayList<>();

            for (RewardPlan item : newPutinCouponList) {
                if (!oldListCopy.isEmpty()) {
                    RewardPlan old = oldListCopy.stream()
                            .filter(x -> x.getId() != null && x.getId().equals(item.getId()))
                            .findFirst()
                            .orElse(null);
                    if (old != null) {
                        item.setRefID(old.getRefID());
                        long diffCount = (item.getUseNumber() != null ? item.getUseNumber() : 0L) - (old.getUseNumber() != null ? old.getUseNumber() : 0L);
                        editEdit.add(getPutInThirdCouponModel(item, getUsedForType(oldModel.getUsedForType()), oldModel.getId(), oldModel.getName(), diffCount));
                        oldListCopy.remove(old);
                    } else {
                        item.setId(autoIncrementedBusiness.getIncValue("Promotion", "RewardPlanID"));
                        editAdd.add(getPutInThirdCouponModel(item, getUsedForType(oldModel.getUsedForType()), oldModel.getId(), oldModel.getName(), item.getUseNumber() != null ? item.getUseNumber() : 0L));
                    }
                } else {
                    item.setId(autoIncrementedBusiness.getIncValue("Promotion", "RewardPlanID"));
                    editAdd.add(getPutInThirdCouponModel(item, getUsedForType(oldModel.getUsedForType()), oldModel.getId(), oldModel.getName(), item.getUseNumber() != null ? item.getUseNumber() : 0L));
                }
            }

            if (!oldListCopy.isEmpty()) {
                for (RewardPlan item : oldListCopy) {
                    editDel.add(getPutInThirdCouponModel(item, getUsedForType(oldModel.getUsedForType()), oldModel.getId(), oldModel.getName(), 0L));
                }
            }

            try {
                PutInCouponsParam putParams = new PutInCouponsParam();
                putParams.setMallID(mallID);
                putParams.setUserID(updaterID);
                putParams.setUserName(updater);
                putParams.setUpdatePutInCoupon(editEdit);
                putParams.setAddPutInCoupon(editAdd);
                putParams.setDeletePutInCoupon(editDel);

                PutInCouponsResult d = putInCouponBatchSync(putParams);
                if (d != null && d.isSuccess()) {
                    res.setCode(1);

                    deitAll.addAll(editAdd);
                    deitAll.addAll(editEdit);

                    putinCouponList.addAll(getputinCouponList(d.getItemResult(), deitAll, newPutinCouponList));
                } else {
                    res.setCode(d != null ? d.getCode() : -1);
                    res.setMsg(d != null ? d.getMessage() : "修改失败");
                }
                res.setNewRewardPlan(putinCouponList);
                return res;
            } catch (Exception ex) {
                log.error("修改投放出现异常", ex);
                res.setCode(-1);
                res.setMsg("修改出现异常");
                return res;
            }
        }

        res.setCode(-1);
        res.setMsg("没有处理券");
        res.setNewRewardPlan(new ArrayList<>());
        return res;
    }

    public CouponMsgRes sendCoupon(Promotion promotion, PromotionSign obj, UserCModel userInfo) {
        CouponMsgRes res = new CouponMsgRes();

        SendCouponParam coupReq = new SendCouponParam();
        coupReq.setAllSuccess(true);
        coupReq.setMallID(promotion.getMallID());
        coupReq.setChangeChannel(1);
        coupReq.setChangePlatform(1);
        coupReq.setReceiveState(1);

        List<SendCouponUserInfo> userList = new ArrayList<>();
        SendCouponUserInfo userInfoItem = new SendCouponUserInfo();
        userInfoItem.setBussinessID(null);
        userInfoItem.setNickName(userInfo.getNickName());
        userInfoItem.setUserName(obj.getUserName());
        userInfoItem.setCardNo(obj.getCardNo() != null && !obj.getCardNo().isEmpty() ? obj.getCardNo() : "");
        userInfoItem.setMobile(obj.getMobile());
        if (promotion.getRewardPlanList() != null && !promotion.getRewardPlanList().isEmpty()) {
            userInfoItem.setPicmid(promotion.getRewardPlanList().get(0).getRefID());
        }
        userInfoItem.setTraceID(obj.getIdentityID());
        userInfoItem.setUserID(obj.getUid());
        userList.add(userInfoItem);
        coupReq.setUserList(userList);

        SendCouponResult seedRes = sendCouponToApi(coupReq);
        if (seedRes == null || !seedRes.isSuccess()) {
            res.setCode(-1);
            res.setMsg("发券失败！");
            return res;
        }

        SendCouponModel resModel = seedRes.getData() != null && !seedRes.getData().isEmpty() ? seedRes.getData().get(0) : null;
        if (resModel == null) {
            res.setCode(-1);
            res.setMsg("发券失败！");
            return res;
        }

        if (resModel.getCode() == 4) {
            res.setCode(4);
            res.setMsg("已领取过");
            return res;
        }

        if (resModel.getCode() != 0) {
            res.setCode(-1);
            res.setMsg("发券失败！");
            return res;
        }

        if (resModel.getCode() == 5) {
            res.setCode(5);
            res.setMsg("券已被领光！");
            return res;
        }

        res.setMsg("");
        res.setCode(1);
        res.setCouponID(resModel.getCviid() != null ? resModel.getCviid() : 0L);
        return res;
    }

    private long getUsedForType(Integer usedForType) {
        if (usedForType != null && usedForType == 1) {
            return 2;
        }
        return 3;
    }

    private List<RewardPlan> getputinCouponList(Map<String, PutInEntity> itemResult, List<PutInCouponEntity> add, List<RewardPlan> newCouponList) {
        List<RewardPlan> list = new ArrayList<>();
        List<PutInEntity> entityList = new ArrayList<>();

        if (itemResult == null || add == null) {
            return list;
        }

        for (PutInCouponEntity item : add) {
            String key = item.getThirdPartyID() + String.valueOf(item.getThirdPartyItemID());
            PutInEntity d = itemResult.get(key);
            if (d != null) {
                entityList.add(d);
            }
        }

        for (RewardPlan item : newCouponList) {
            PutInEntity d = entityList.stream()
                    .filter(x -> x.getCardVoucherRuleID() != null && x.getCardVoucherRuleID().equals(item.getCardVoucherID()))
                    .findFirst()
                    .orElse(null);
            if (d != null) {
                item.setRefID(d.getPutInID());
                if (item.getRewardTitle() != null) {
                    try {
                        item.setRewardTitle(java.net.URLDecoder.decode(item.getRewardTitle(), "UTF-8"));
                    } catch (Exception e) {
                    }
                }
                list.add(item);
            }
        }
        return list;
    }

    private PutInCouponEntity getPutInThirdCouponModel(RewardPlan model, long putInChannel, Long promotionID, String promotionName, Long storeCount) {
        PutInCouponEntity d = new PutInCouponEntity();
        d.setCardVoucherRuleID(model.getCardVoucherID());
        d.setEdMaxGet(model.getPerDayLimite() != null ? model.getPerDayLimite().intValue() : 0);
        d.setEpMaxGet(model.getPerLimit() != null ? model.getPerLimit().intValue() : 0);
        d.setId(model.getRefID());
        d.setIsEDMaxGetInfinite(model.getIsEDMaxGetInfinite() != null && model.getIsEDMaxGetInfinite());
        d.setIsEPMaxGetInfinite(model.getIsEPMaxGetInfinite() != null && model.getIsEPMaxGetInfinite());
        d.setPutInChannelID((int) putInChannel);
        d.setStoreCount(storeCount != null ? storeCount.intValue() : 0);
        d.setThirdPartyID(promotionID);
        d.setThirdPartyName(promotionName);
        d.setThirdPartyItemID(model.getId());
        d.setEpedMaxGet(model.getEPEDMaxGet() != null ? model.getEPEDMaxGet().intValue() : 0);
        d.setIsEPEDMaxGetInfinite(true);
        if (model.getEPEDMaxGet() != null && model.getEPEDMaxGet() > 0) {
            d.setIsEPEDMaxGetInfinite(false);
        }
        d.setType(model.getCardVoucherTypeID() != null ? model.getCardVoucherTypeID() : 0);
        return d;
    }

    @Override
    public CouponMsgRes sendCoupon(Long userId, Long couponId) {
        log.info("发送卡券: userId={}, couponId={}", userId, couponId);
        CouponMsgRes res = new CouponMsgRes();
        res.setCode(0);
        res.setMsg("成功");
        return res;
    }

    @Override
    public CouponMsgRes verifyCoupon(Long userId, String couponCode) {
        log.info("核销卡券: userId={}, couponCode={}", userId, couponCode);
        CouponMsgRes res = new CouponMsgRes();
        res.setCode(0);
        res.setMsg("成功");
        return res;
    }

    @Override
    public List<Object> getUserCoupons(Long userId, Integer status) {
        log.info("查询用户卡券列表: userId={}, status={}", userId, status);
        return null;
    }

    @Override
    public Object getCouponDetail(Long couponId) {
        log.info("查询卡券详情: couponId={}", couponId);
        return null;
    }

    private GetCouponRuleListResult getCouponRuleList(GetCouponRuleListParam param) {
        return null;
    }

    private PutInCouponsResult putInCouponBatchSync(PutInCouponsParam param) {
        return null;
    }

    private SendCouponResult sendCouponToApi(SendCouponParam param) {
        return null;
    }

    public static class GetCouponRuleListIn {
        private Long cvrid;
        private Long putInID;

        public Long getCvrid() { return cvrid; }
        public void setCvrid(Long cvrid) { this.cvrid = cvrid; }
        public Long getPutInID() { return putInID; }
        public void setPutInID(Long putInID) { this.putInID = putInID; }
    }

    public static class GetCouponRuleListParam {
        private List<GetCouponRuleListIn> getCouponRuleInList;

        public List<GetCouponRuleListIn> getGetCouponRuleInList() { return getCouponRuleInList; }
        public void setGetCouponRuleInList(List<GetCouponRuleListIn> getCouponRuleInList) { this.getCouponRuleInList = getCouponRuleInList; }
    }

    public static class GetCouponRuleListOut {
        private Long id;
        private Long putInID;
        private Integer type;
        private String typeDesc;
        private String ruleNo;
        private String name;
        private String coverImage;
        private Long storeCount;
        private Long storeOverGount;
        private Long putInStoreCount;
        private Long putInStoreOverGount;
        private String verificationDesc;
        private boolean isPwdForVerify;
        private Long epedMaxGet;
        private Long epMaxGet;
        private Long edMaxGet;
        private Long edMaxGetOverplus;
        private List<ShopInfo> joinShopList;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public Long getPutInID() { return putInID; }
        public void setPutInID(Long putInID) { this.putInID = putInID; }
        public Integer getType() { return type; }
        public void setType(Integer type) { this.type = type; }
        public String getTypeDesc() { return typeDesc; }
        public void setTypeDesc(String typeDesc) { this.typeDesc = typeDesc; }
        public String getRuleNo() { return ruleNo; }
        public void setRuleNo(String ruleNo) { this.ruleNo = ruleNo; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getCoverImage() { return coverImage; }
        public void setCoverImage(String coverImage) { this.coverImage = coverImage; }
        public Long getStoreCount() { return storeCount; }
        public void setStoreCount(Long storeCount) { this.storeCount = storeCount; }
        public Long getStoreOverGount() { return storeOverGount; }
        public void setStoreOverGount(Long storeOverGount) { this.storeOverGount = storeOverGount; }
        public Long getPutInStoreCount() { return putInStoreCount; }
        public void setPutInStoreCount(Long putInStoreCount) { this.putInStoreCount = putInStoreCount; }
        public Long getPutInStoreOverGount() { return putInStoreOverGount; }
        public void setPutInStoreOverGount(Long putInStoreOverGount) { this.putInStoreOverGount = putInStoreOverGount; }
        public String getVerificationDesc() { return verificationDesc; }
        public void setVerificationDesc(String verificationDesc) { this.verificationDesc = verificationDesc; }
        public boolean getIsPwdForVerify() { return isPwdForVerify; }
        public void setIsPwdForVerify(boolean isPwdForVerify) { this.isPwdForVerify = isPwdForVerify; }
        public Long getEPEDMaxGet() { return epedMaxGet; }
        public void setEPEDMaxGet(Long epedMaxGet) { this.epedMaxGet = epedMaxGet; }
        public Long getEPMaxGet() { return epMaxGet; }
        public void setEPMaxGet(Long epMaxGet) { this.epMaxGet = epMaxGet; }
        public Long getEDMaxGet() { return edMaxGet; }
        public void setEDMaxGet(Long edMaxGet) { this.edMaxGet = edMaxGet; }
        public Long getEDMaxGetOverplus() { return edMaxGetOverplus; }
        public void setEDMaxGetOverplus(Long edMaxGetOverplus) { this.edMaxGetOverplus = edMaxGetOverplus; }
        public List<ShopInfo> getJoinShopList() { return joinShopList; }
        public void setJoinShopList(List<ShopInfo> joinShopList) { this.joinShopList = joinShopList; }
    }

    public static class GetCouponRuleListResult {
        private int code;
        private String message;
        private List<GetCouponRuleListOut> getCouponRuleOutList;

        public boolean isSuccess() { return code == 0; }
        public int getCode() { return code; }
        public void setCode(int code) { this.code = code; }
        public String getMessage() { return message; }
        public void setMessage(String message) { this.message = message; }
        public List<GetCouponRuleListOut> getGetCouponRuleOutList() { return getCouponRuleOutList; }
        public void setGetCouponRuleOutList(List<GetCouponRuleListOut> getCouponRuleOutList) { this.getCouponRuleOutList = getCouponRuleOutList; }
    }

    public static class ShopInfo {
        private String name;

        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
    }

    public static class PutInCouponsParam {
        private Long mallID;
        private Long userID;
        private String userName;
        private List<PutInCouponEntity> addPutInCoupon;
        private List<PutInCouponEntity> updatePutInCoupon;
        private List<PutInCouponEntity> deletePutInCoupon;

        public Long getMallID() { return mallID; }
        public void setMallID(Long mallID) { this.mallID = mallID; }
        public Long getUserID() { return userID; }
        public void setUserID(Long userID) { this.userID = userID; }
        public String getUserName() { return userName; }
        public void setUserName(String userName) { this.userName = userName; }
        public List<PutInCouponEntity> getAddPutInCoupon() { return addPutInCoupon; }
        public void setAddPutInCoupon(List<PutInCouponEntity> addPutInCoupon) { this.addPutInCoupon = addPutInCoupon; }
        public List<PutInCouponEntity> getUpdatePutInCoupon() { return updatePutInCoupon; }
        public void setUpdatePutInCoupon(List<PutInCouponEntity> updatePutInCoupon) { this.updatePutInCoupon = updatePutInCoupon; }
        public List<PutInCouponEntity> getDeletePutInCoupon() { return deletePutInCoupon; }
        public void setDeletePutInCoupon(List<PutInCouponEntity> deletePutInCoupon) { this.deletePutInCoupon = deletePutInCoupon; }
    }

    public static class PutInCouponEntity {
        private Long id;
        private Long cardVoucherRuleID;
        private boolean isEDMaxGetInfinite;
        private boolean isEPMaxGetInfinite;
        private boolean isEPEDMaxGetInfinite;
        private Integer putInChannelID;
        private Long thirdPartyID;
        private String thirdPartyName;
        private Long thirdPartyItemID;
        private Integer type;
        private Integer storeCount;
        private Integer edMaxGet;
        private Integer epMaxGet;
        private Integer epedMaxGet;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public Long getCardVoucherRuleID() { return cardVoucherRuleID; }
        public void setCardVoucherRuleID(Long cardVoucherRuleID) { this.cardVoucherRuleID = cardVoucherRuleID; }
        public boolean getIsEDMaxGetInfinite() { return isEDMaxGetInfinite; }
        public void setIsEDMaxGetInfinite(boolean isEDMaxGetInfinite) { this.isEDMaxGetInfinite = isEDMaxGetInfinite; }
        public boolean getIsEPMaxGetInfinite() { return isEPMaxGetInfinite; }
        public void setIsEPMaxGetInfinite(boolean isEPMaxGetInfinite) { this.isEPMaxGetInfinite = isEPMaxGetInfinite; }
        public boolean getIsEPEDMaxGetInfinite() { return isEPEDMaxGetInfinite; }
        public void setIsEPEDMaxGetInfinite(boolean isEPEDMaxGetInfinite) { this.isEPEDMaxGetInfinite = isEPEDMaxGetInfinite; }
        public Integer getPutInChannelID() { return putInChannelID; }
        public void setPutInChannelID(Integer putInChannelID) { this.putInChannelID = putInChannelID; }
        public Long getThirdPartyID() { return thirdPartyID; }
        public void setThirdPartyID(Long thirdPartyID) { this.thirdPartyID = thirdPartyID; }
        public String getThirdPartyName() { return thirdPartyName; }
        public void setThirdPartyName(String thirdPartyName) { this.thirdPartyName = thirdPartyName; }
        public Long getThirdPartyItemID() { return thirdPartyItemID; }
        public void setThirdPartyItemID(Long thirdPartyItemID) { this.thirdPartyItemID = thirdPartyItemID; }
        public Integer getType() { return type; }
        public void setType(Integer type) { this.type = type; }
        public Integer getStoreCount() { return storeCount; }
        public void setStoreCount(Integer storeCount) { this.storeCount = storeCount; }
        public Integer getEdMaxGet() { return edMaxGet; }
        public void setEdMaxGet(Integer edMaxGet) { this.edMaxGet = edMaxGet; }
        public Integer getEpMaxGet() { return epMaxGet; }
        public void setEpMaxGet(Integer epMaxGet) { this.epMaxGet = epMaxGet; }
        public Integer getEpedMaxGet() { return epedMaxGet; }
        public void setEpedMaxGet(Integer epedMaxGet) { this.epedMaxGet = epedMaxGet; }
    }

    public static class PutInEntity {
        private Long putInID;
        private Long cardVoucherRuleID;

        public Long getPutInID() { return putInID; }
        public void setPutInID(Long putInID) { this.putInID = putInID; }
        public Long getCardVoucherRuleID() { return cardVoucherRuleID; }
        public void setCardVoucherRuleID(Long cardVoucherRuleID) { this.cardVoucherRuleID = cardVoucherRuleID; }
    }

    public static class PutInCouponsResult {
        private int code;
        private String message;
        private Map<String, PutInEntity> itemResult;

        public boolean isSuccess() { return code == 0; }
        public int getCode() { return code; }
        public void setCode(int code) { this.code = code; }
        public String getMessage() { return message; }
        public void setMessage(String message) { this.message = message; }
        public Map<String, PutInEntity> getItemResult() { return itemResult; }
        public void setItemResult(Map<String, PutInEntity> itemResult) { this.itemResult = itemResult; }
    }

    public static class SendCouponParam {
        private boolean isAllSuccess;
        private Long mallID;
        private int changeChannel;
        private int changePlatform;
        private int receiveState;
        private List<SendCouponUserInfo> userList;

        public boolean isAllSuccess() { return isAllSuccess; }
        public void setAllSuccess(boolean allSuccess) { this.isAllSuccess = allSuccess; }
        public Long getMallID() { return mallID; }
        public void setMallID(Long mallID) { this.mallID = mallID; }
        public int getChangeChannel() { return changeChannel; }
        public void setChangeChannel(int changeChannel) { this.changeChannel = changeChannel; }
        public int getChangePlatform() { return changePlatform; }
        public void setChangePlatform(int changePlatform) { this.changePlatform = changePlatform; }
        public int getReceiveState() { return receiveState; }
        public void setReceiveState(int receiveState) { this.receiveState = receiveState; }
        public List<SendCouponUserInfo> getUserList() { return userList; }
        public void setUserList(List<SendCouponUserInfo> userList) { this.userList = userList; }
    }

    public static class SendCouponUserInfo {
        private String bussinessID;
        private String nickName;
        private String userName;
        private String cardNo;
        private String mobile;
        private Long picmid;
        private String traceID;
        private Long userID;

        public String getBussinessID() { return bussinessID; }
        public void setBussinessID(String bussinessID) { this.bussinessID = bussinessID; }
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
        public String getTraceID() { return traceID; }
        public void setTraceID(String traceID) { this.traceID = traceID; }
        public Long getUserID() { return userID; }
        public void setUserID(Long userID) { this.userID = userID; }
    }

    public static class SendCouponResult {
        private int code;
        private String message;
        private List<SendCouponModel> data;

        public boolean isSuccess() { return code == 0; }
        public int getCode() { return code; }
        public void setCode(int code) { this.code = code; }
        public String getMessage() { return message; }
        public void setMessage(String message) { this.message = message; }
        public List<SendCouponModel> getData() { return data; }
        public void setData(List<SendCouponModel> data) { this.data = data; }
    }

    public static class SendCouponModel {
        private int code;
        private Long cviid;

        public int getCode() { return code; }
        public void setCode(int code) { this.code = code; }
        public Long getCviid() { return cviid; }
        public void setCviid(Long cviid) { this.cviid = cviid; }
    }
}