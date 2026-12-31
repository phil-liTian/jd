package com.jd.mallcoo.mp.mp.core.business.coupon;

import com.jd.mallcoo.mp.mp.contract.dto.CouponMsgRes;
import com.jd.mallcoo.mp.mp.core.business.AutoIncrementedBusiness;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.pojo.entity.promotion.RewardPlan;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * 优惠券活动服务
 * 对应C#中的 Mc.Mall.MP.Service.CouponActivityService 类
 * 处理活动多场次循环周期投放
 */
@Service
public class CouponActivityService {

    @Autowired
    private AutoIncrementedBusiness autoIncrementedBusiness;

    /**
     * 活动券循环投放
     * 支持新增(1)、修改(2)、删除(3)、删除新增(4)四种操作类型
     *
     * @param mallID       商场ID
     * @param userID       用户ID
     * @param userName     用户名
     * @param oldModel     旧活动模型
     * @param newModel     新活动模型
     * @param rewardPlan   奖励计划
     * @param opType       操作类型【1、新增；2、修改；3、删除；4、删除新增】
     * @param operateCount 操作数量
     * @return 优惠券消息响应
     */
    public CouponMsgRes couponCyclePutIn(Long mallID, Long userID, String userName, 
                                          Promotion oldModel, Promotion newModel, 
                                          RewardPlan rewardPlan, int opType, int operateCount) {
        CouponMsgRes res = new CouponMsgRes();
        res.setCode(1);

        List<RewardPlan> putinCouponList = new ArrayList<>();
        
        // 获取旧奖励计划（如果存在）
        RewardPlan oldItem = new RewardPlan();
        if (oldModel != null && oldModel.getRewardPlanList() != null 
                && !oldModel.getRewardPlanList().isEmpty()) {
            oldItem = oldModel.getRewardPlanList().get(0);
        }

        switch (opType) {
            case 1: // 新增
                return handleAddPutIn(mallID, userID, userName, newModel, rewardPlan, operateCount, putinCouponList);
            case 2: // 修改
                return handleUpdatePutIn(mallID, userID, userName, newModel, oldItem, operateCount, putinCouponList);
            case 3: // 删除
                return handleDeletePutIn(mallID, userID, userName, newModel, oldItem, putinCouponList);
            case 4: // 删除新增
                return handleDeleteAndAddPutIn(mallID, userID, userName, newModel, oldItem, rewardPlan, operateCount, putinCouponList);
            default:
                res.setCode(-1);
                res.setMsg("未知的操作类型");
                res.setNewRewardPlan(putinCouponList);
                return res;
        }
    }

    /**
     * 处理新增投放
     */
    private CouponMsgRes handleAddPutIn(Long mallID, Long userID, String userName, 
                                         Promotion newModel, RewardPlan rewardPlan, 
                                         int operateCount, List<RewardPlan> putinCouponList) {
        CouponMsgRes res = new CouponMsgRes();
        
        try {
            Long rewardPlanId = autoIncrementedBusiness.getIncValue("Promotion", "RewardPlanID");
            
            // 调用外部优惠券API进行投放
            // 原C#: Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync
            // 构建投放参数
            PutInCouponsParam putParams = buildPutInCouponsParam(mallID, userID, userName);
            PutInCouponEntity putInEntity = buildPutInCouponEntity(rewardPlan, newModel, rewardPlanId, operateCount);
            
            // 调用外部API
            PutInCouponResult apiResult = callPutInCouponBatch(putParams, putInEntity);
            
            if (apiResult != null && apiResult.isSuccess()) {
                // 创建新的奖励计划实体
                RewardPlan planEn = createRewardPlanEntity(rewardPlanId, rewardPlan, operateCount);
                planEn.setRefID(apiResult.getPutInId());
                
                putinCouponList.add(planEn);
                res.setCode(1);
                res.setNewRewardPlan(putinCouponList);
            } else {
                res.setCode(apiResult != null ? apiResult.getCode() : 55);
                res.setMsg(apiResult != null ? apiResult.getMessage() : "投放失败");
            }
            
        } catch (Exception ex) {
            res.setCode(-1);
            res.setMsg("新增投放出现异常: " + ex.getMessage());
        }
        
        return res;
    }

    /**
     * 处理修改投放
     */
    private CouponMsgRes handleUpdatePutIn(Long mallID, Long userID, String userName, 
                                            Promotion newModel, RewardPlan oldItem, 
                                            int operateCount, List<RewardPlan> putinCouponList) {
        CouponMsgRes res = new CouponMsgRes();
        
        try {
            // 构建修改参数
            PutInCouponsParam putParams = buildPutInCouponsParam(mallID, userID, userName);
            PutInCouponEntity updateEntity = buildUpdateCouponEntity(oldItem, newModel, operateCount);
            
            // 调用外部API
            PutInCouponResult apiResult = callUpdateCouponBatch(putParams, updateEntity);
            
            if (apiResult != null && apiResult.isSuccess()) {
                if (oldItem != null) {
                    oldItem.setUseNumber(oldItem.getUseNumber() + operateCount);
                    putinCouponList.add(oldItem);
                }
                
                res.setCode(1);
                res.setNewRewardPlan(putinCouponList);
            } else {
                res.setCode(apiResult != null ? apiResult.getCode() : 55);
                res.setMsg(apiResult != null ? apiResult.getMessage() : "修改投放失败");
            }
            
        } catch (Exception ex) {
            res.setCode(-1);
            res.setMsg("修改投放出现异常: " + ex.getMessage());
        }
        
        return res;
    }

    /**
     * 处理删除投放
     */
    private CouponMsgRes handleDeletePutIn(Long mallID, Long userID, String userName, 
                                            Promotion newModel, RewardPlan oldItem, 
                                            List<RewardPlan> putinCouponList) {
        CouponMsgRes res = new CouponMsgRes();
        
        try {
            // 构建删除参数
            PutInCouponsParam putParams = buildPutInCouponsParam(mallID, userID, userName);
            PutInCouponEntity deleteEntity = buildDeleteCouponEntity(oldItem, newModel);
            
            // 调用外部API
            PutInCouponResult apiResult = callDeleteCouponBatch(putParams, deleteEntity);
            
            if (apiResult != null && apiResult.isSuccess()) {
                res.setCode(1);
                res.setNewRewardPlan(new ArrayList<>());
            } else {
                res.setCode(apiResult != null ? apiResult.getCode() : 55);
                res.setMsg(apiResult != null ? apiResult.getMessage() : "删除投放失败");
            }
            
        } catch (Exception ex) {
            res.setCode(-1);
            res.setMsg("删除投放出现异常: " + ex.getMessage());
        }
        
        return res;
    }

    /**
     * 处理删除并新增投放（替换）
     */
    private CouponMsgRes handleDeleteAndAddPutIn(Long mallID, Long userID, String userName, 
                                                  Promotion newModel, RewardPlan oldItem, 
                                                  RewardPlan rewardPlan, int operateCount, 
                                                  List<RewardPlan> putinCouponList) {
        CouponMsgRes res = new CouponMsgRes();
        
        try {
            Long rewardPlanId = autoIncrementedBusiness.getIncValue("Promotion", "RewardPlanID");
            
            // 构建删除和新增参数
            PutInCouponsParam putParams = buildPutInCouponsParam(mallID, userID, userName);
            PutInCouponEntity deleteEntity = buildDeleteCouponEntity(oldItem, newModel);
            PutInCouponEntity addEntity = buildPutInCouponEntity(rewardPlan, newModel, rewardPlanId, operateCount);
            
            // 调用外部API执行删除新增
            PutInCouponResult apiResult = callDeleteAndAddCouponBatch(putParams, deleteEntity, addEntity);
            
            if (apiResult != null && apiResult.isSuccess()) {
                // 创建新的奖励计划实体
                RewardPlan planEn = createRewardPlanEntity(rewardPlanId, rewardPlan, operateCount);
                planEn.setRefID(apiResult.getPutInId());
                
                putinCouponList.add(planEn);
                res.setCode(1);
                res.setNewRewardPlan(putinCouponList);
            } else {
                res.setCode(apiResult != null ? apiResult.getCode() : 55);
                res.setMsg(apiResult != null ? apiResult.getMessage() : "替换投放失败");
            }
            
        } catch (Exception ex) {
            res.setCode(-1);
            res.setMsg("替换投放出现异常: " + ex.getMessage());
        }
        
        return res;
    }

    /**
     * 创建奖励计划实体
     */
    private RewardPlan createRewardPlanEntity(Long rewardPlanId, RewardPlan source, int storeCount) {
        RewardPlan planEn = new RewardPlan();
        planEn.setId(rewardPlanId);
        planEn.setStartDay(0);
        planEn.setEndDay(0);
        planEn.setCardVoucherID(source.getCardVoucherID());
        planEn.setUseNumber((long) storeCount);
        planEn.setRewardTitle(source.getRewardTitle());
        planEn.setCardVoucherTypeID(source.getCardVoucherTypeID());
        planEn.setIsEDMaxGetInfinite(true);
        planEn.setPerDayLimite(0L);
        planEn.setBalancePerDayLimite(0L);
        planEn.setIsEPMaxGetInfinite(true);
        planEn.setPerLimit(0L);
        planEn.setEPEDMaxGet(0L);
        planEn.setGetLimit(0L);
        // 奖励类型设置为卡券
        // planEn.setRewardType(RewardType.CardVoucher.getCode());
        return planEn;
    }

    /**
     * 构建投放参数
     */
    private PutInCouponsParam buildPutInCouponsParam(Long mallID, Long userID, String userName) {
        PutInCouponsParam param = new PutInCouponsParam();
        param.setMallID(mallID);
        param.setUserID(userID);
        param.setUserName(userName);
        return param;
    }

    /**
     * 构建投放实体
     */
    private PutInCouponEntity buildPutInCouponEntity(RewardPlan item, Promotion newModel, Long rewardPlanId, int operateCount) {
        PutInCouponEntity entity = new PutInCouponEntity();
        entity.setCardVoucherRuleID(item.getCardVoucherID());
        entity.setIsEDMaxGetInfinite(true);
        entity.setIsEPMaxGetInfinite(true);
        entity.setIsEPEDMaxGetInfinite(true);
        entity.setPutInChannelID(2);
        entity.setThirdPartyID(newModel.getId());
        entity.setThirdPartyName(newModel.getName());
        entity.setThirdPartyItemID(rewardPlanId);
        entity.setType(2); // CardVoucherType.EntranceVoucher = 2
        entity.setStoreCount(operateCount);
        return entity;
    }

    /**
     * 构建更新实体
     */
    private PutInCouponEntity buildUpdateCouponEntity(RewardPlan oldItem, Promotion newModel, int operateCount) {
        PutInCouponEntity entity = new PutInCouponEntity();
        entity.setId(oldItem.getRefID());
        entity.setCardVoucherRuleID(oldItem.getCardVoucherID());
        entity.setIsEDMaxGetInfinite(true);
        entity.setIsEPMaxGetInfinite(true);
        entity.setIsEPEDMaxGetInfinite(true);
        entity.setPutInChannelID(2);
        entity.setThirdPartyID(newModel.getId());
        entity.setThirdPartyName(newModel.getName());
        entity.setThirdPartyItemID(oldItem.getId());
        entity.setType(2); // CardVoucherType.EntranceVoucher = 2
        entity.setStoreCount(operateCount);
        return entity;
    }

    /**
     * 构建删除实体
     */
    private PutInCouponEntity buildDeleteCouponEntity(RewardPlan oldItem, Promotion newModel) {
        PutInCouponEntity entity = new PutInCouponEntity();
        entity.setId(oldItem.getRefID());
        entity.setCardVoucherRuleID(oldItem.getCardVoucherID());
        entity.setIsEDMaxGetInfinite(true);
        entity.setIsEPMaxGetInfinite(true);
        entity.setIsEPEDMaxGetInfinite(true);
        entity.setPutInChannelID(2);
        entity.setThirdPartyID(newModel.getId());
        entity.setThirdPartyName(newModel.getName());
        entity.setThirdPartyItemID(oldItem.getId());
        entity.setType(2); // CardVoucherType.EntranceVoucher = 2
        return entity;
    }

    // ==================== 外部API调用方法 ====================

    private PutInCouponResult callPutInCouponBatch(PutInCouponsParam param, PutInCouponEntity entity) {
        // 调用优惠券中心API进行投放
        // 原C#: Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync
        // 实际实现需要根据项目中的RPC客户端配置
        return null;
    }

    private PutInCouponResult callUpdateCouponBatch(PutInCouponsParam param, PutInCouponEntity entity) {
        // 调用优惠券中心API修改投放
        // 原C#: Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync
        return null;
    }

    private PutInCouponResult callDeleteCouponBatch(PutInCouponsParam param, PutInCouponEntity entity) {
        // 调用优惠券中心API删除投放
        // 原C#: Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync
        return null;
    }

    private PutInCouponResult callDeleteAndAddCouponBatch(PutInCouponsParam param, PutInCouponEntity deleteEntity, PutInCouponEntity addEntity) {
        // 调用优惠券中心API删除并新增投放
        // 原C#: Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync
        return null;
    }

    // ==================== 内部DTO类 ====================

    public static class PutInCouponsParam {
        private Long mallID;
        private Long userID;
        private String userName;
        private List<PutInCouponEntity> addPutInCoupon = new ArrayList<>();
        private List<PutInCouponEntity> updatePutInCoupon = new ArrayList<>();
        private List<PutInCouponEntity> deletePutInCoupon = new ArrayList<>();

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
        private Boolean isEDMaxGetInfinite;
        private Boolean isEPMaxGetInfinite;
        private Boolean isEPEDMaxGetInfinite;
        private Integer putInChannelID;
        private Long thirdPartyID;
        private String thirdPartyName;
        private Long thirdPartyItemID;
        private Integer type;
        private Integer storeCount;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public Long getCardVoucherRuleID() { return cardVoucherRuleID; }
        public void setCardVoucherRuleID(Long cardVoucherRuleID) { this.cardVoucherRuleID = cardVoucherRuleID; }
        public Boolean getIsEDMaxGetInfinite() { return isEDMaxGetInfinite; }
        public void setIsEDMaxGetInfinite(Boolean isEDMaxGetInfinite) { this.isEDMaxGetInfinite = isEDMaxGetInfinite; }
        public Boolean getIsEPMaxGetInfinite() { return isEPMaxGetInfinite; }
        public void setIsEPMaxGetInfinite(Boolean isEPMaxGetInfinite) { this.isEPMaxGetInfinite = isEPMaxGetInfinite; }
        public Boolean getIsEPEDMaxGetInfinite() { return isEPEDMaxGetInfinite; }
        public void setIsEPEDMaxGetInfinite(Boolean isEPEDMaxGetInfinite) { this.isEPEDMaxGetInfinite = isEPEDMaxGetInfinite; }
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
    }

    public static class PutInCouponResult {
        private int code;
        private String message;
        private Long putInId;
        private boolean success;

        public int getCode() { return code; }
        public void setCode(int code) { this.code = code; }
        public String getMessage() { return message; }
        public void setMessage(String message) { this.message = message; }
        public Long getPutInId() { return putInId; }
        public void setPutInId(Long putInId) { this.putInId = putInId; }
        public boolean isSuccess() { return success; }
        public void setSuccess(boolean success) { this.success = success; }
    }
}
