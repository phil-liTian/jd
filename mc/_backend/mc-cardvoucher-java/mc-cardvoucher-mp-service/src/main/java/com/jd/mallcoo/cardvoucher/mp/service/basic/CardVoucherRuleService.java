package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.GetPutListByIDsRequest;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.PutInCouponBatchRequest;
import com.jd.mallcoo.cardvoucher.client.mall.MallClient;
import com.jd.mallcoo.cardvoucher.client.mall.dto.request.UpdateSysfunctionResRequest;
import com.jd.mallcoo.cardvoucher.contract.Response;
import com.jd.mallcoo.cardvoucher.enums.Basic.ActiveStatus;
import com.jd.mallcoo.cardvoucher.enums.Basic.BlevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CheckState;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponShowType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType;
import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultBuilder;
import com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.model.CardVoucherPageModel;
import com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.param.GetCouponRuleStateParam;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherRuleResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.history.CouponCardVoucherRuleModel;
import com.jd.mallcoo.cardvoucher.contract.dto.history.CouponCardVoucherRuleSearchParam;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.sysfunction.SysfunctionResModel;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.entity.PutInCouponEntity;
import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.entity.rule.*;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponRule;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.VerificationRule;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.*;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon.MPPutInCouponInfoRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.info.ThirdPartyVCodeRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingLogRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.PutInCouponManageRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.auditrule.AuditRuleRecordRepository;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import com.jd.mallcoo.cardvoucher.mp.service.group.GroupRuleService;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.mp.service.common.FieldHandle;
import com.jd.mallcoo.cardvoucher.mp.service.objmapping.CardVoucherRuleMapping;
import com.jd.mallcoo.cardvoucher.mp.service.redis.CardVoucherRuleRedis;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.time.LocalTime;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.UUID;
import java.util.stream.Collectors;

/**
 * 卡券模板信息服务
 * 对应 C#: Mc.CardVoucher.MP.Service.Basic.CardVoucherRuleService
 */
@Slf4j
@Service
public class CardVoucherRuleService {

    // ==================== Repository 依赖 ====================

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

    @Autowired
    private CouponRuleRepository couponRuleRepository;

    @Autowired
    private CouponAffiliateRepository couponAffiliateRepository;

    @Autowired
    private CouponAffiliateRepositoryHidden couponAffiliateRepositoryHidden;

    @Autowired
    private VerificationRuleRepository verificationRuleRepository;

    @Autowired
    private MPPutInCouponInfoRepository mpPutInCouponInfoRepository;

    @Autowired
    private ThirdPartyVCodeRepository thirdPartyVCodeRepository;

    @Autowired
    private OperatingLogRepository operatingLogRepository;

    @Autowired
    private PutInCouponManageRepository putInCouponManageRepository;

    @Autowired
    private AuditRuleRecordRepository auditRuleRecordRepository;

    @Autowired
    private ShopRelationTaskRepository shopRelationTaskRepository;

    @Autowired
    private RuleChangeNotifyTaskRepository ruleChangeNotifyTaskRepository;

    // ==================== Service 依赖 ====================

    @Autowired
    private ThirdPartyVCodeService thirdPartyVCodeService;

    @Autowired
    private CMSService cmsService;

    @Autowired
    private GroupRuleService groupRuleService;

    @Autowired
    private CardVoucherRuleRedis cardVoucherRuleRedis;

    @Autowired
    private CouponClient couponAPIClient;

    @Autowired
    private MallClient mallClient;

    // ==================== 获取用户数量 ====================

    /**
     * 获取用户数量
     *
     * @param mallID 商场ID
     * @param id     模板ID
     * @return 用户数量
     */
    public long countUser(long mallID, long id) {
        return mpPutInCouponInfoRepository.countUser(mallID, id);
    }

    // ==================== 分页查询 ====================

    /**
     * 分页查询【应该废弃了吧】
     *
     * @param cvr             卡券模板信息实体
     * @param typeList        类型列表
     * @param createTimeBegin 创建时间[开始]
     * @param createTimeEnd   创建时间[结束]
     * @param checkStatList   审核状态列表
     * @param pageSize        数量
     * @param pageIndex       页数
     * @param shopID          商户ID
     * @param isStock         是否有库存
     * @return 分页结果
     */
    public Result<List<CardVoucherRuleResponse>> getPageList2(CardVoucherRule cvr, List<CardVoucherType> typeList,
                                                              LocalDateTime createTimeBegin, LocalDateTime createTimeEnd,
                                                              CheckState[] checkStatList, int pageSize, int pageIndex,
                                                              Long shopID, boolean isStock) {
        var data = cardVoucherRuleRepository.getPageList2(cvr, typeList, createTimeBegin, createTimeEnd,
                checkStatList, pageSize, pageIndex, shopID, isStock);
        var result = new Result<List<CardVoucherRuleResponse>>();
        result.setCode(Code.Success.getCode());
        result.setMessage(Code.Success.getDesc());
        result.setCount(data.getItem2());
        result.setData(data.getItem1());

        // 有效期
        if (result.getData() != null && !result.getData().isEmpty()) {
            for (var item : result.getData()) {
                item.setYxq(CouponBusiness.getUseSpanDsc(item.getIndateType(), item.getFixedDateBegin(),
                        item.getFixedDateEnd(), item.getDelayEffectiveDays(), item.getDelayEffectiveTime(),
                        item.getEffectiveDays(), item.getEffectiveTime(), item.getDateCycleType()));
            }
        }

        return result;
    }

    /**
     * 分页查询
     *
     * @param cvr             卡券模板信息实体
     * @param createTimeBegin 创建时间[开始]
     * @param createTimeEnd   创建时间[结束]
     * @param checkStatList   审核状态列表
     * @param pageSize        数量
     * @param pageIndex       页数
     * @param joinShopID      关联商户ID
     * @param isStock         是否有库存
     * @param isPWDVer        是否密码验证
     * @param isThirdVCode    是否第三方券码
     * @param blevelType      级别类型
     * @param updateTimeBegin 更新时间开始
     * @param updateTimeEnd   更新时间结束
     * @return 分页结果
     */
    public MPResponse<List<CardVoucherPageModel>> getPageList3(CardVoucherRule cvr, LocalDateTime createTimeBegin,
                                                               LocalDateTime createTimeEnd, CheckState[] checkStatList,
                                                               int pageSize, int pageIndex, Long joinShopID, boolean isStock,
                                                               boolean isPWDVer, boolean isThirdVCode, int blevelType,
                                                               LocalDateTime updateTimeBegin, LocalDateTime updateTimeEnd) {
        if (cvr.getMallID() <= 0 && cvr.getGroupID() <= 0) {
            return MPResponse.fail("请传入商场ID或者集团ID");
        }

        var data = cardVoucherRuleRepository.getPageList3(cvr, createTimeBegin, createTimeEnd, checkStatList,
                pageSize, pageIndex, joinShopID, isStock, isPWDVer, isThirdVCode, blevelType, updateTimeBegin, updateTimeEnd);

        // 需要 ModelConverter 转换
        List<CardVoucherPageModel> newData = CardVoucherRuleMapping.INSTANCE.toModelList(data.getItem1());

        // 获取其对应的投放数据
        List<PutInCouponManageRepository.AggregatePutInManageEntity> groupResult = putInCouponManageRepository.getPutInAggregate(0, cvr.getMallID(),
                newData.stream().map(CardVoucherPageModel::getId).collect(Collectors.toList()));

        // 如果是集团层券模板列表，则获取其对应的分配数据
        List<CardVoucherRule> distribList = getDistribByRules(cvr.getGroupID(), blevelType, newData);

        for (var item : newData) {
            // 判断当前券模板是否进行过投放
            getIsPutIn(groupResult, item);

            // 判断当前券模板是否进行过分配
            item.setIsDistrib(distribList.stream().anyMatch(x -> x.getGroupRuleID() == item.getGroupRuleID()));

            // 当前是否为受赠券（商户赠与给商场的券）
            item.setAreBestowal(item.getLevelType() == LevelType.Shop.getCode() && item.getCreateLevelType() == CreateLevelType.Distribution.getCode());

            // 类别描述
            item.setTypeDesc(CouponBusiness.getTypeDesc2(item.getType()));
            // 券有效期描述
            item.setIndateDesc(CouponBusiness.getUseSpanDsc(item.getIndateType(), item.getFixedDateBegin(),
                    item.getFixedDateEnd(), item.getDelayEffectiveDays(), item.getDelayEffectiveTime(),
                    item.getEffectiveDays(), item.getEffectiveTime(), item.getDateCycleType()));
            // 券激活状态描述
            ActiveStatus activeStatus = CommonEnum.getEnum(item.getActiveStatus(), ActiveStatus.class);
            item.setActiveStatusDesc(activeStatus.getDesc());
        }

        MPResponse<List<CardVoucherPageModel>> result = new MPResponse<>();
        result.setCode(Code.Success.getCode());
        result.setMessage(Code.Success.getDesc());
        result.setCount(data.getItem2());
        result.setData(newData);
        return result;
    }

    /**
     * 如果是集团层券模板列表，则获取其对应的分配数据
     */
    private List<CardVoucherRule> getDistribByRules(long groupID, int blevelType, List<CardVoucherPageModel> newData) {
        if (blevelType != BlevelType.Group.getCode()) {
            return new ArrayList<>();
        }
        return cardVoucherRuleRepository.getDistribByIDs(groupID,
                newData.stream().map(CardVoucherPageModel::getGroupRuleID).collect(Collectors.toList()));
    }

    /**
     * 判断当前券模板是否进行过投放
     */
    private void getIsPutIn(List<PutInCouponManageRepository.AggregatePutInManageEntity> groupResult, CardVoucherPageModel item) {
        // 如果未进行投放，则聚合出来的数据是不包含ID的
//        if (groupResult.stream().anyMatch(l -> {
//            //  需要 AggregatePutInManageEntity 类型
//            return false;
//        })) {
//            // item.setIsPutIn(item.getStoreCount() != item.getStoreOverCount() || ...);
//        } else {
//            item.setIsPutIn(false);
//        }
        PutInCouponManageRepository.AggregatePutInManageEntity matchedGroupItem = null;
        boolean isInGroup = false;

        // 单次遍历同时检查存在性和获取匹配项
        for (PutInCouponManageRepository.AggregatePutInManageEntity g : groupResult) {
            if (g.getCouponCenterRuleID() == (item.getId())) {
                matchedGroupItem = g;
                isInGroup = true;
                break;
            }
        }
        if (isInGroup) {
            boolean hasStockIssue = item.getStoreCount() != item.getStoreOverCount();
            boolean hasGroupCount = matchedGroupItem.getCount() > 0;
            item.setIsPutIn(hasStockIssue || hasGroupCount);
        } else {
            item.setIsPutIn(false);
        }
    }

    // ==================== 获取商场是否有分配过集团券 ====================

    /**
     * 获取商场是否有分配过集团券
     *
     * @param mallID 商场ID
     * @return true：分配过，false：未分配
     */
    public boolean isDistribByMallID(long mallID) {
        return cardVoucherRuleRepository.isDistribByMallID(mallID);
    }

    // ==================== 查询最大的卡券模板编号 ====================

    /**
     * 查询最大的卡券模板编号
     *
     * @param mallID  商场ID
     * @param groupID 集团ID
     * @param shopID  商户ID
     * @param addType 新增类别
     * @return 最大编号
     */
    private String getByMaxRuleNo(long mallID, long groupID, long shopID, int addType) {
        // 商户券（addType != 5 是因为商家赠与商场的券应该走商场券模板编号规则）
        if (mallID > 0 && shopID > 0 && addType != 5) {
            return cardVoucherRuleRepository.getByMaxRuleNoShop(mallID, shopID);
        }
        // 商场券 或 集团分配至商场券
        else if (mallID > 0) {
            return cardVoucherRuleRepository.getByMaxRuleNoMall(mallID);
        }
        // 集团券
        else if (groupID > 0) {
            return cardVoucherRuleRepository.getByMaxRuleNoGroup(groupID);
        }

        return "-1";
    }

    /**
     * 查询当前生成券模板编号时使用的最细主体ID
     */
    private long getMainBodyIDByMaxRuleNo(long mallID, long groupID, long shopID, int addType) {
        // 商户券（addType != 5 是因为商家赠与商场的券应该走商场券模板编号规则）
        if (mallID > 0 && shopID > 0 && addType != 5) {
            return shopID;
        }
        // 商场券 或 集团分配至商场券
        else if (mallID > 0) {
            return mallID;
        }
        // 集团券
        else if (groupID > 0) {
            return groupID;
        }

        return 0;
    }

    // ==================== 根据核销规则版本ID集合，批量获取对应核销信息 ====================

    /**
     * 根据核销规则版本ID集合，批量获取对应核销信息
     *
     * @param versionIDs 版本ID集合
     * @return 核销规则列表
     */
    public List<VerificationRule> getVerifiRuleListByVersionIDs(List<Long> versionIDs) {
        return verificationRuleRepository.getListByVersionIDs(versionIDs);
    }

    // ==================== 根据券ID集合批量获取券附属模板信息 ====================

    /**
     * 批量获取券对应的附属模板信息集合
     *
     * @param couponIDList 券ID集合
     * @return 附属模板列表
     */
    public List<CouponAffiliate> getPageAffiliateList(List<Long> couponIDList) {
        return couponAffiliateRepository.getPageList(couponIDList);
    }

    /**
     * 批量获取券对应的附属模板信息集合【导出使用】
     *
     * @param couponIDList 券ID集合
     * @return 附属模板列表
     */
    public List<CouponAffiliate> getExportAffiliateList(List<Long> couponIDList) {
        return couponAffiliateRepositoryHidden.getExportList(couponIDList);
    }

    // ==================== 根据卡券模板ID查询 ====================

    /**
     * 根据卡券模板ID集合查询
     *
     * @param idList 模板ID集合
     * @return 券模板列表
     */
    public List<CardVoucherRule> getListByIDList(List<Long> idList) {
        return cardVoucherRuleRepository.getListByIDList(idList);
    }

    /**
     * 根据卡券模板ID查询
     *
     * @param id 卡券模板ID
     * @return 券模板
     */
    public CardVoucherRule getByID(long id) {
        return cardVoucherRuleRepository.get(new QueryWrapper<CardVoucherRule>().eq("_id", id));
    }

    // ==================== 获取卡券模板信息 ====================

    /**
     * 获取卡券模板信息
     *
     * @param cvrID   卡券模板ID
     * @param mallID  商场ID
     * @param groupID 集团ID
     * @param shopID  商户ID
     * @return 结果
     */
    public Result<CardVoucherRule> getByCVRIDAndMallID(long cvrID, long mallID, long groupID, long shopID) {
        if (cvrID < 1 || (mallID < 1 && groupID < 1)) {
            return ResultBuilder.fail(Code.ParameterError.getDesc());
        }

        var data = cardVoucherRuleRepository.getByCVRIDAndMallID(cvrID, mallID, groupID, shopID);

        if (data == null) {
            return ResultBuilder.fail(Code.DataEmpty.getDesc());
        }

        return ResultBuilder.success(data);
    }

    // ==================== 新增卡券模板 ====================

    /**
     * 新增卡券模板
     *
     * @param cvr             卡券模板
     * @param addType         新增类别（1：商场券，2：集团券，3：集团分配至商场券，4：商家券，5：商家券赠与商场）
     * @param currentUserID   操作人ID
     * @param currentUserName 操作人名称
     * @param sysResInfo      系统资源信息
     * @return 结果
     */
    public Result add(CardVoucherRule cvr, int addType, long currentUserID, String currentUserName,
                      SysfunctionResModel sysResInfo) {
        cvr.setDeductible(cvr.getDeductible());
        cvr.setCreateID(currentUserID);
        cvr.setCreateName(currentUserName);
        cvr.setCreateTime(LocalDateTime.now());
        cvr.setUpdateID(currentUserID);
        cvr.setUpdateName(currentUserName);
        cvr.setUpdateTime(cvr.getCreateTime());
        cvr.setState(State.Normal.getCode());
        cvr.setName(cvr.getName()==null?cvr.getName():cvr.getName().trim());
        cvr.setWxCheckState(CheckState.Success.getCode());

        cvr = FieldHandle.entranceVoucherConvert(cvr);

        List<DailyPartTime> dptList = new ArrayList<>();
        for (var item : cvr.getDptList()) {
            DailyPartTime dpt = new DailyPartTime();
            dpt.setWeek(item.getWeek());
            dpt.setTimeBegin(LocalTime.of(item.getTimeBegin().getHour(), item.getTimeBegin().getMinute(), 0));
            dpt.setTimeEnd(LocalTime.of(item.getTimeEnd().getHour(), item.getTimeEnd().getMinute(), 59));
            dptList.add(dpt);
        }
        cvr.setDptList(dptList);

        if (cvr.getShowType() == CouponShowType.None.getCode()
                || ((cvr.getShowType() == CouponShowType.ThirdPartyBarCode.getCode() || cvr.getShowType() == CouponShowType.ThirdPartyQRCode.getCode())
                && !cvr.getIsThirdVCode())) {
            return ResultBuilder.fail("只有库存选择为自定义券码才能使用第三方 条形码/二维码");
        }

        // 数据验证
        if (cvr.getVerification() == VerificationType.None.getCode()) {
            return ResultBuilder.fail(Code.VerificationTypeCheckFail.getDesc());
        }

        if (cvr.getName() == null || cvr.getName().isEmpty()) {
            return ResultBuilder.fail(Code.VoucherNameNotEmpty.getDesc());
        }

        if (cvr.getType() == CardVoucherType.Vouchers.getCode()) {
            if (cvr.getReduceMoney() == null) {
                return ResultBuilder.fail(Code.ReduceMoneyNotEmpty.getDesc());
            }
        }

        if (cvr.getType() == CardVoucherType.DiscountCoupon.getCode()) {
            if (cvr.getDiscountAmount() == null || cvr.getDiscountAmount() < 1 || cvr.getDiscountAmount() > 9.9) {
                return ResultBuilder.fail(Code.DiscountAmountError.getDesc());
            }
        }

        if (cvr.getType() == CardVoucherType.ParkingTicket.getCode()) {
            if (cvr.getInsteadTime() <= 0 && cvr.getInsteadMoney() <= 0) {
                return ResultBuilder.fail(Code.InsteadTimeIsNotInt.getDesc());
            }
            if (cvr.getInsteadMoney() > 0 && !decimalDigitsCheck(cvr.getInsteadMoney(), 2)) {
                return ResultBuilder.fail(Code.InsteadMoneyOnly2DecimalDigits.getDesc());
            }
            if (cvr.getInsteadTime() != 0 && !String.valueOf(cvr.getInsteadTime()).matches("^[1-9]\\d*$")) {
                return ResultBuilder.fail(Code.InsteadTimeIsNotInt.getDesc());
            }
        }

        if (cvr.getUseDesc() == null || cvr.getUseDesc().isEmpty()) {
            return ResultBuilder.fail(Code.UseDescNotEmpty.getDesc());
        }
        if (cvr.getJoinShopList() != null && cvr.getJoinShopList().size() > 1300) {
            return ResultBuilder.fail("核销商户数量不能超过1300个，请重新选择");
        }

        if (cvr.getIsDonation() && cvr.getDonationCount() <= 0) {
            return ResultBuilder.fail("开启转赠后必须要填写可转赠次数");
        }

        if (cvr.getIsUseDist() && cvr.getDistKM() <= 0) {
            return ResultBuilder.fail("开启券使用范围设置后必须要填写用户与商场的距离");
        }

        if (cvr.getStoreCount() > 2100000000L) {
            return ResultBuilder.fail("券库存最大不能超过21亿");
        }

        // 跳转按钮处理
        Result handleJBResult = handleJumpButton(cvr, sysResInfo);
        if (handleJBResult.getCode() != Code.Success.getCode()) {
            return ResultBuilder.fail(handleJBResult.getMessage());
        }

        // 加锁，防止同一个主体同时新增导致券模板编号重复
        long mainBodyID = getMainBodyIDByMaxRuleNo(cvr.getMallID(), cvr.getGroupID(), cvr.getShopID(), addType);
        boolean lockResult = cardVoucherRuleRedis.lockeTake(mainBodyID);
        if (!lockResult) {
            // 等待3秒后再去拿锁
            try {
                Thread.sleep(3000);
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
            }
            lockResult = cardVoucherRuleRedis.lockeTake(mainBodyID);
            if (!lockResult) {
                return ResultBuilder.fail("");
            }
        }

        String ruleNo = getByMaxRuleNo(cvr.getMallID(), cvr.getGroupID(), cvr.getShopID(), addType);
        if ("-1".equals(ruleNo)) {
            cardVoucherRuleRedis.lockRelease(mainBodyID);
            return ResultBuilder.fail(Code.Failure.getDesc());
        }

        // 获取卡券模板编号
        cvr.setRuleNo(CouponBusiness.getCouponRuleNo(ruleNo, cvr.getMallID(), cvr.getGroupID(), cvr.getShopID(), addType));

        cvr.setStoreCount(cvr.getIsThirdVCode() ? 0 : cvr.getStoreCount());
        cvr.setStoreOverCount(cvr.getStoreCount());

        // 券激活状态，没赋值的都当成已激活
        if (cvr.getActiveStatus() == ActiveStatus.None.getCode()) {
            cvr.setActiveStatus(ActiveStatus.Activated.getCode());
        }

        // 新增卡券模板
        cardVoucherRuleRepository.insert(cvr);
        cardVoucherRuleRedis.lockRelease(mainBodyID);

        // 新增集团券模板时，将生成券模板ID重新写入当前券的集团券模板上
        if (cvr.getLevelType() == LevelType.Group.getCode() && cvr.getCreateLevelType() == CreateLevelType.OneSelf.getCode()) {
            cvr.setGroupRuleID(cvr.getId());
            cvr.setGroupRuleNo(cvr.getRuleNo());
            cardVoucherRuleRepository.updateGroupRuleIDByAdd(cvr);
        }

        // 新增券中心模板（冗余，部分线上业务还未改成使用新版投放接口）
        saveCCCouponRule(cvr);

        // 非自建的券模板不用生成核销商户版本控制，跟其对应的券模板共用就行
        if (addType != 3 && addType != 5) {
            // 保存券中心核销商户
            cvr.setVerifiRuleVersionID(saveJoinShopRule(cvr.getGroupID(), cvr.getMallID(), cvr.getId(),
                    cvr.getVerification(), cvr.getJoinShopList(), cvr.getJoinMallList(), false));
        }

        return ResultBuilder.success();
    }

    /**
     * 跳转按钮处理
     */
    private Result handleJumpButton(CardVoucherRule cvr, SysfunctionResModel sysResInfo) {
        if (sysResInfo == null) {
            return ResultBuilder.success();
        }

        // 考虑到券模板修改跳转按钮不能影响到已发出去的券，所以每次修改都是新增配置（新ID）
        sysResInfo.setID(0);
        var sysResRequest = new UpdateSysfunctionResRequest();
        sysResRequest.setUpdateList(List.of(sysResInfo));
        var sysResResponse = mallClient.updateSysfunctionRes(sysResRequest);

        if (sysResResponse.code != Code.Success.getCode()) {
            return ResultBuilder.fail(sysResResponse.msg);
        }
        if (sysResResponse.data == null || sysResResponse.data.isEmpty()) {
            return ResultBuilder.fail("未返回任何可用数据");
        }

        cvr.getJumpButton().setSysResID(sysResResponse.data.get(0));

        return ResultBuilder.success();
    }

    /**
     * 新增券中心模板（冗余，部分线上业务还未改成使用新版投放接口）
     */
    private void saveCCCouponRule(CardVoucherRule cvr) {
        CouponRule ccRule = new CouponRule();
        ccRule.setId(cvr.getId());
        ccRule.setRuleNo(cvr.getRuleNo());
        ccRule.setMallID(cvr.getMallID());
        ccRule.setGroupID(cvr.getGroupID());
        ccRule.setShopID(cvr.getShopID());
        ccRule.setName(cvr.getName());
        ccRule.setPlatformID(cvr.getId());
        ccRule.setPlatformRuleNo(cvr.getRuleNo());
        ccRule.setPlatformType(CouponBusiness.PLATFORMTYPE_VALUE);
        ccRule.setLevelType(cvr.getLevelType());
        ccRule.setCreateLevelType(cvr.getCreateLevelType());

        couponRuleRepository.add(ccRule);
    }

    /**
     * 修改券中心模板中冗余的字段信息
     */
    private void updateCCCouponRule(CardVoucherRule newRule) {
        couponRuleRepository.updateRedundance(newRule.getId(), newRule.getName());
    }

    /**
     * 保存券中心核销商户
     */
    private long saveJoinShopRule(long groupID, long mallID, long cvrID, int verificationType,
                                  List<JoinShop> joinShopList, List<JoinMall> joinMallList, boolean isApplyToAll) {
        if (joinMallList.isEmpty() && joinShopList.isEmpty()) {
            return 0;
        }

        VerificationRule vr = new VerificationRule();
        vr.setGroupID(groupID);
        vr.setMallID(mallID);
        vr.setPlatformID(cvrID);
        vr.setPlatformType(CouponBusiness.PLATFORMTYPE_VALUE);
        vr.setJoinShopList(joinShopList);
        vr.setJoinMallList(joinMallList);

        vr = verificationRuleRepository.saveRule(vr, isApplyToAll);
        // 是商户核销则处理版本变更，不是则将版本ID置为0
        cardVoucherRuleRepository.updateVerifyVersionID(cvrID, vr.getId());

        return vr.getId();
    }

    // ==================== 修改卡券模板信息 ====================

    /**
     * 修改卡券模板信息[修改状态不能用此方法]
     *
     * @param cvr             卡券模板信息实体
     * @param isApplyToAll    是否全部应用核销规则
     * @param currentUserID   修改人ID
     * @param currentUserName 修改人名称
     * @param sysResInfo      系统资源信息
     * @return 结果
     */
    @Transactional
    public Result modify(CardVoucherRule cvr, boolean isApplyToAll, long currentUserID, String currentUserName,
                         SysfunctionResModel sysResInfo) {
        // 此处赋值代表修改数据时的日志使用
        cvr.setCreateID(currentUserID);
        cvr.setCreateName(currentUserName);

        cvr.setUpdateID(currentUserID);
        cvr.setUpdateName(currentUserName);
        cvr.setUpdateTime(LocalDateTime.now());
        cvr.setWxCheckState(CheckState.Pending.getCode());
        cvr.setName(cvr.getName().trim());

        cvr = FieldHandle.entranceVoucherConvert(cvr);

        List<DailyPartTime> dptList = new ArrayList<>();
        for (var item : cvr.getDptList()) {
            DailyPartTime dpt = new DailyPartTime();
            dpt.setWeek(item.getWeek());
            dpt.setTimeBegin(LocalTime.of(item.getTimeBegin().getHour(), item.getTimeBegin().getMinute(), 0));
            dpt.setTimeEnd(LocalTime.of(item.getTimeEnd().getHour(), item.getTimeEnd().getMinute(), 59));
//            dpt.setTimeBegin(LocalTime.of(item.getTimeBegin().getHour(), item.getTimeBegin().getMinute(), 0));
//            dpt.setTimeEnd(LocalTime.of(item.getTimeEnd().getHour(), item.getTimeEnd().getMinute(), 59));
            dptList.add(dpt);
        }
        cvr.setDptList(dptList);

        var entity = getByID(cvr.getId());

        // 非自建券，不能走此方法进行修改
        if ((entity.getLevelType() == LevelType.Group.getCode() || entity.getLevelType() == LevelType.Shop.getCode())
                && entity.getCreateLevelType() == CreateLevelType.Distribution.getCode()) {
            return ResultBuilder.fail("分配的券禁止编辑");
        }

        if (!entity.getIsThirdVCode()
                && (cvr.getShowType() == CouponShowType.ThirdPartyBarCode.getCode() || cvr.getShowType() == CouponShowType.ThirdPartyQRCode.getCode())) {
            return ResultBuilder.fail("只有库存选择为自定义券码才能使用第三方条形码");
        }

        if (cvr.getId() <= 0) {
            return ResultBuilder.fail(Code.ModifyConditionNotEmpty.getDesc());
        }

        if (cvr.getName() == null || cvr.getName().isEmpty()) {
            return ResultBuilder.fail(Code.VoucherNameNotEmpty.getDesc());
        }

        if (cvr.getType() == CardVoucherType.Vouchers.getCode() && cvr.getReduceMoney() == null) {
            return ResultBuilder.fail(Code.ReduceMoneyNotEmpty.getDesc());
        }

        // 如果有核销商户则自动剔除非正常状态的商户
        Result checkJoinShopResult = checkJoinShop(cvr);
        if (checkJoinShopResult.getCode() != Code.Success.getCode()) {
            return checkJoinShopResult;
        }

        // 获取修改之前的数据
        CardVoucherRule contentAfter = cardVoucherRuleRepository.get(new QueryWrapper<CardVoucherRule>().eq("_id", cvr.getId()));
        boolean isPutIn = isPutIn(contentAfter);
        if (!checkCardVoucherRuleData(cvr, contentAfter, isPutIn)) {
            return ResultBuilder.fail(Code.UpdateCommonFiledFailure.getDesc());
        }
        cvr.setRuleNo(contentAfter.getRuleNo());

        // 跳转按钮处理
        Result handleJBResult = handleJumpButton(cvr, sysResInfo);
        if (handleJBResult.getCode() != Code.Success.getCode()) {
            return ResultBuilder.fail(handleJBResult.getMessage());
        }

        // 修改卡券模板
        CardVoucherRule newRule = cardVoucherRuleRepository.modify(cvr.getId(), cvr, contentAfter, isPutIn);

        // 修改券中心冗余的券模板信息
        updateCCCouponRule(newRule);

        // 更新商户表是否有优惠
        cmsService.updateShopHasPromotion(cvr.getMallID(), cvr.getId(), false, 0L, 0L);
        // 更新商户表是否有团购
        cmsService.updateShopHasGroupon(cvr.getMallID(), cvr.getId(), false, 0L, 0L);
        // 更新商户表是否有活动
        cmsService.updateShopHasActivity(cvr.getMallID(), cvr.getId(), false, 0L, 0L);

        // 记录商户表是否有对应业务
        updateShopHasBusiness(cvr);

        // 获取微信卡券ID
        cvr.setWxCardID(contentAfter.getWxCardID());

        // 保存券中心核销商户
        cvr.setVerifiRuleVersionID(saveJoinShopRule(cvr.getGroupID(), cvr.getMallID(), cvr.getId(),
                cvr.getVerification(), cvr.getJoinShopList(), cvr.getJoinMallList(), isApplyToAll));

        // 保存券模板变更通知事件
        ruleChangeNotifyTaskRepository.add(cvr.getGroupID(), cvr.getMallID(), cvr.getId(), cvr.getRuleNo());

        return ResultBuilder.success();
    }

    /**
     * 适用商户检查及过滤
     */
    private Result checkJoinShop(CardVoucherRule cvr) {
        if (cvr.getVerification() != VerificationType.ShopVerification.getCode() || cvr.getJoinShopList() == null || cvr.getJoinShopList().isEmpty()) {
            return ResultBuilder.success();
        }

        // 根据ID获取所有状态正常的商户
        var shopIDs = cvr.getJoinShopList().stream().map(JoinShop::getId).distinct().collect(Collectors.toList());
        var shopList = cmsService.getShopBaseListByIDsNormal(shopIDs);
        // 新的适用商户集合中只保留状态正常的商户
        List<JoinShop> newJoinShopList = new ArrayList<>(cvr.getJoinShopList().size());
        for (JoinShop joinShop : cvr.getJoinShopList()) {
            boolean isExists = shopList.stream().anyMatch(x -> x.getId() == joinShop.getId());
            if (isExists) {
                newJoinShopList.add(joinShop);
            }
        }

        if (newJoinShopList.isEmpty()) {
            return ResultBuilder.fail("所有适用的商户状态异常，请重新选择适用商户");
        }
        cvr.setJoinShopList(newJoinShopList);

        return ResultBuilder.success();
    }

    /**
     * 修改商户对应的业务关系【异步任务】
     */
    private void updateShopHasBusiness(CardVoucherRule cvr) {
        if (cvr.getVerification() != VerificationType.ShopVerification.getCode() || cvr.getJoinShopList() == null) {
            return;
        }

        // 查询出当前商场下投放到所有业务的券模板数据（非删除的）
        var picmList = putInCouponManageRepository.getListByMallIDAndRuleID(cvr.getMallID(), cvr.getId());
        if (picmList == null || picmList.isEmpty()) {
            return;
        }

        var shopIDList = cvr.getJoinShopList().stream().map(JoinShop::getId).collect(Collectors.toList());
        if (shopIDList.isEmpty()) {
            return;
        }

        for (PutInCouponManage picm : picmList) {
            shopRelationTaskRepository.add(cvr.getMallID(), picm.getCouponCenterRuleID(), cvr.getRuleNo(),
                    picm.getId(), picm.getThirdPartyID(), shopIDList, picm.getPutInChannelID(), 2);
        }
    }

    // ==================== 集团券修改券模板方法 ====================

    /**
     * 集团券修改券模板方法
     *
     * @param cvr                   券模板实体
     * @param isApplyToAll          是否全部应用核销规则
     * @param currentUserID         修改人ID
     * @param currentUserName       修改人名称
     * @param maxJoinMallLimitCount 最大已发券数量限制
     * @param sysResInfo            系统资源信息
     * @return 结果
     */
    @Transactional
    public Result groupModify(CardVoucherRule cvr, boolean isApplyToAll, long currentUserID,
                              String currentUserName, int maxJoinMallLimitCount, SysfunctionResModel sysResInfo) {
        Result result = new Result();

        // 适用商场校验
        var jmCheckResult = joinMallUpdateCheck(isApplyToAll, cvr, maxJoinMallLimitCount);
        if (jmCheckResult.getCode() != Code.Success.getCode()) {
            result.setCode(jmCheckResult.getCode());
            result.setMessage(jmCheckResult.getMessage());
            return result;
        }

        // 修改当前券模板信息
        result = modify(cvr, isApplyToAll, currentUserID, currentUserName, sysResInfo);
        if (result.getCode() != Code.Success.getCode() || cvr.getId() <= 0) {
            return result;
        }

        // 券表上的适用商场ID集合修改
        if (jmCheckResult.getData() != null && !jmCheckResult.getData().isEmpty()) {
            groupRuleService.addJoinUpdateTask(cvr.getGroupID(), cvr.getId(), jmCheckResult.getData());
        }

        // 集团券模板分配出去的券模板做同步修改
        result = distribModify(cvr);

        return result;
    }

    /**
     * 适用商场验证
     *
     * @param isApplyToAll          是否全部应用核销规则
     * @param groupRule             集团券模板实体
     * @param maxJoinMallLimitCount 最大已发券数量限制
     * @return Result.Data表示是否需要刷数据的券模板ID集合（有值：需要刷数据，无值：不需要刷）
     */
    private Result<List<Long>> joinMallUpdateCheck(boolean isApplyToAll, CardVoucherRule groupRule, int maxJoinMallLimitCount) {
        Result<List<Long>> result = new Result<>();

        // 如果不需要全部变更时，则仅变更券模板自身
        if (!isApplyToAll) {
            return result;
        }

        // 判断适用商场是否重复
        var groupRuleRaw = getByID(groupRule.getId());
        var isJoinMallRepeat = verificationRuleRepository.joinMallRepeat(groupRuleRaw.getJoinMallList(), groupRule.getJoinMallList());

        // 如果适用商场不重复，则表示有改动，需要验证是否可变动
        if (!isJoinMallRepeat) {
            var isJMUpdateResult = groupRuleService.isJoinMallCanUpdate(groupRule.getGroupID(), groupRule.getId(), maxJoinMallLimitCount);
            if (!isJMUpdateResult.getData().getIsCanUpdate()) {
                result.setCode(Code.Failure.getCode());
                result.setMessage(String.format("已发券数量超出限制（%d），无法变更适用商场", maxJoinMallLimitCount));
                return result;
            }

            // 需要刷券数据
            result.setData(isJMUpdateResult.getData().getCvridList());
        }

        return result;
    }

    /**
     * 集团券模板分配出去的券模板做同步修改
     */
    private Result distribModify(CardVoucherRule groupRule) {
        Result result = new Result();

        // 获取其分配出去的所有券模板信息
        List<CardVoucherRule> distribCVRList = cardVoucherRuleRepository.getAllDistribByGroupRuleID(groupRule.getGroupID(), groupRule.getId());
        if (distribCVRList == null || distribCVRList.isEmpty()) {
            // 表示没有分配到商场去过
            return result;
        }

        // 循环修改
        for (CardVoucherRule distribRule : distribCVRList) {
            groupRule.setId(distribRule.getId());
            groupRule.setMallID(distribRule.getMallID());

            // 获取对应商场信息（支持编辑券模板时重新获取最新的商场相关信息）
            var mallBaseInfo = cmsService.getMallByID(distribRule.getMallID());
            if (mallBaseInfo != null) {
                groupRule.setMallLogo(mallBaseInfo.getLogo());
            }

            // 获取修改之前的数据
            CardVoucherRule contentAfter = cardVoucherRuleRepository.get(new QueryWrapper<CardVoucherRule>().eq("_id", groupRule.getId()));
            // 修改卡券模板
            boolean isPutIn = isPutIn(distribRule);
            cardVoucherRuleRepository.modify(groupRule.getId(), groupRule, contentAfter, isPutIn);

            // 核销规则版本ID处理
            cardVoucherRuleRepository.updateVerifyVersionID(groupRule.getId(), groupRule.getVerifiRuleVersionID());
        }

        return result;
    }

    /**
     * 进行优惠券模板修改的时候，对个别的字段进行校验
     */
    private boolean checkCardVoucherRuleData(CardVoucherRule newRule, CardVoucherRule oldRule, boolean isPutIn) {
        if (isPutIn) {
            List<Boolean> checkBooleanValue = new ArrayList<>();
            checkBooleanValue.add(oldRule.getName().equals(newRule.getName()));
            checkBooleanValue.add(oldRule.getStoreCount() == newRule.getStoreCount() || newRule.getIsThirdVCode());
            checkBooleanValue.add(newRule.getVerification() == VerificationType.None.getCode() || oldRule.getVerification() == newRule.getVerification());

            // 适用商场验证（集团券）
            // 已投放的集团券，不能变更适用商场
            if (newRule.getLevelType() == LevelType.Group.getCode()) {
                checkBooleanValue.add(newRule.getJoinMallList().size() != oldRule.getJoinMallList().size());
                List<Long> newJoinMallIDList = newRule.getJoinMallList().stream().map(JoinMall::getId).distinct().collect(Collectors.toList());
                List<Long> oldJoinMallIDList = oldRule.getJoinMallList().stream().map(JoinMall::getId).distinct().collect(Collectors.toList());
                checkBooleanValue.add(oldJoinMallIDList.containsAll(newJoinMallIDList) && oldJoinMallIDList.size() == newJoinMallIDList.size());
            }

            return checkBooleanValue.stream().allMatch(c -> c);
        }
        return true;
    }

    /**
     * 判断卡券是否已投放
     *
     * @param oldRule 券模板
     * @return true:已投放;false:未投放
     */
    private boolean isPutIn(CardVoucherRule oldRule) {
        // 此处的逻辑是：当总库存和可用库存相等的时候，显示为未投放
        return oldRule.getStoreCount() != oldRule.getStoreOverCount();
    }

    // ==================== 删除券模板 ====================

    /**
     * 删除集团券模板
     *
     * @param id         模板ID
     * @param updateID   修改人ID
     * @param updateName 修改人名称
     * @param groupID    集团ID
     * @return 结果
     */
    @Transactional
    public Result deleteGroupCouponRule(long id, long updateID, String updateName, long groupID) {
        Result result = new Result();

        // 基础入参校验
        if (id < 1 || groupID < 1) {
            result.setCode(Code.ParameterError.getCode());
            result.setMessage(Code.ParameterError.getDesc());
            return result;
        }

        // 判断该集团券是否已进行过分配
        List<CardVoucherRule> distribRuleList = cardVoucherRuleRepository.getAllDistribIDByGroupRuleID(groupID, id);
        if (!distribRuleList.isEmpty()) {
            result.setCode(Code.DeleteCommonFiledFailure.getCode());
            result.setMessage("券已分配，不能再对券模板进行删除");
            return result;
        }

        // 判断是否已进行投放
        var checkDeletePutInResult = checkDeleteCVRPutIn(groupID, 0, id);
        if (checkDeletePutInResult.getCode() != Code.Success.getCode()) {
            result.setCode(checkDeletePutInResult.getCode());
            result.setMessage(checkDeletePutInResult.getMessage());
            return result;
        }
        var cvr = checkDeletePutInResult.getData();

        // 进行数据修改
        result = ruleDataDelete(groupID, 0, cvr, updateID, updateName);

        return result;
    }

    /**
     * 删除商场券模板
     *
     * @param id         模板ID
     * @param updateID   修改人ID
     * @param updateName 修改人名称
     * @param mallID     商场ID
     * @return 结果
     */
    @Transactional
    public Result deleteCouponRule(long id, long updateID, String updateName, long mallID) {
        Result result = new Result();

        // 基础入参校验
        if (id < 1 || mallID < 1) {
            result.setCode(Code.ParameterError.getCode());
            result.setMessage(Code.ParameterError.getDesc());
            return result;
        }

        // 判断是否已进行投放
        var checkDeletePutInResult = checkDeleteCVRPutIn(0, mallID, id);
        if (checkDeletePutInResult.getCode() != Code.Success.getCode()) {
            result.setCode(checkDeletePutInResult.getCode());
            result.setMessage(checkDeletePutInResult.getMessage());
            return result;
        }
        var cvr = checkDeletePutInResult.getData();

        // 进行数据修改
        result = ruleDataDelete(0, mallID, cvr, updateID, updateName);

        return result;
    }

    /**
     * 判断要删除的券模板是否已经投放
     */
    private Result<CardVoucherRule> checkDeleteCVRPutIn(long groupID, long mallID, long id) {
        Result<CardVoucherRule> result = new Result<>();

        var cvr = cardVoucherRuleRepository.getStoreByID(groupID, mallID, id);
        // 判断当前的券模板的状态
        if (cvr.getState() == State.Deleted.getCode()) {
            result.setCode(Code.CouponDelete.getCode());
            result.setMessage(Code.CouponDelete.getDesc());
            return result;
        }
        // 是否已进行投放
        if (cvr.getStoreCount() != cvr.getStoreOverCount() || putInCouponManageRepository.isPutIn(groupID, mallID, id)) {
            result.setCode(Code.DeleteCommonFiledFailure.getCode());
            result.setMessage(Code.DeleteCommonFiledFailure.getDesc());
            return result;
        }

        result.setData(cvr);
        return result;
    }

    /**
     * 删除券模板数据
     */
    private Result ruleDataDelete(long groupID, long mallID, CardVoucherRule cvr, long updateID, String updateName) {
        Result result = new Result();

        // 如果是第三方的券先删除第三方券，然后在将券模板逻辑删除
        if (cvr.getIsThirdVCode() && cvr.getStoreCount() > 0) {
            // 只有商场券才支持第三方券码（cvr.getIsThirdVCode() is true）
            boolean deleteFlag = thirdPartyVCodeRepository.logicalDelete(cvr.getId(), updateID, updateName, mallID);
            if (!deleteFlag) {
                result.setCode(Code.Failure.getCode());
                result.setMessage(Code.Failure.getDesc());
                return result;
            }
        }

        // 将券模板状态置为删除
        cardVoucherRuleRepository.deleteByID(groupID, mallID, cvr.getId(), cvr.getStoreCount(),
                cvr.getStoreOverCount(), updateID, updateName);

        // 新增日志
        OperatingLog log = new OperatingLog();
        State statusEnum = CommonEnum.getEnum(cvr.getState(), State.class);
        log.setContentAfter(statusEnum.getDesc());
        log.setContentBefore(State.Deleted.getDesc());
        log.setGroupID(groupID);
        log.setMallID(mallID);
        log.setOperatingID(updateID);
        log.setOperatingName(updateName);
        log.setOperatingTime(LocalDateTime.now());
        log.setTableName("CardVoucherRule");
        log.setType(LogType.Update.getCode());
        operatingLogRepository.insert(log);

        result.setCode(Code.Success.getCode());
        result.setMessage(Code.Success.getDesc());
        return result;
    }

    // ==================== 修改库存 ====================

    /**
     * 修改库存
     *
     * @param cvrID      卡券模板ID
     * @param storeCount 库存(正数加，负数减)
     * @param mallID     商场ID
     * @param groupID    集团ID
     * @param userID     用户ID
     * @param userName   用户姓名
     * @return 券模板
     */
    public CardVoucherRule operatingStoreCount(long cvrID, int storeCount, long mallID, long groupID,
                                               long userID, String userName) {
        if (cvrID < 1 || (mallID < 1 && groupID < 1) || userID < 1 || storeCount == 0) {
            return null;
        }

        return cardVoucherRuleRepository.operatingStoreCount(cvrID, storeCount, mallID, groupID, userID, userName);
    }

    // ==================== 减少库存[减少第三方VCode的库存专用方法] ====================

    /**
     * 减少库存[减少第三方VCode的库存专用方法]
     *
     * @param cvrID      卡券模板ID
     * @param count      减少的数量
     * @param mallID     商场ID
     * @param updateID   操作人ID
     * @param updateName 操作人姓名
     * @return 结果
     */
    public Result<Integer> lessenStoreCount(long cvrID, int count, long mallID, long updateID, String updateName) {
        if (cvrID < 1 || mallID < 1 || updateID < 1 || count < 1) {
            return ResultBuilder.fail(Code.ParameterError.getDesc());
        }

        // 校验要修改的券模板是否有充足库存
        CardVoucherRule storeRule = cardVoucherRuleRepository.getByCVRIDAndMallID(cvrID, mallID);
        if (storeRule == null) {
            return ResultBuilder.fail("未找到对应券模板");
        }
        if (storeRule.getStoreOverCount() < count) {
            return ResultBuilder.fail("库存不足，扣减失败");
        }

        ThirdPartyVCode tpvc = new ThirdPartyVCode();
        tpvc.setCardVoucherRuleID(cvrID);
        tpvc.setMallID(mallID);
        tpvc.setState(State.Normal.getCode());
        tpvc.setUseState(UseCouponState.Normal.getCode());
        // 查询出当前满足条件的数据及其数量
        var data = thirdPartyVCodeService.getPageList(tpvc, null, null, count, 1);
        // 判断现有数据的数量是否小于需要被删除的数量
        if (data.getSecond() < count) {
            return ResultBuilder.fail(Code.DataIsLessThanTheNumberOfDeleted.getDesc());
        }
        // 删除数据,并获取删除失败的数据
        var failureList = thirdPartyVCodeService.logicalDelete(data.getFirst(), updateID, updateName);
        // 取得实际删除的数量
        int successCount = count - failureList.size();
        // 减少券模板的库存
        cardVoucherRuleRepository.operatingStoreCount(cvrID, -successCount, mallID, 0, updateID, updateName);

        return ResultBuilder.success(successCount);
    }

    // ==================== 重置投放的库存 ====================

    /**
     * 重置投发的库存 -- 对接API - PutinCouponBatch接口
     *
     * @param mallID         商场ID
     * @param thirdPartyID   第三方ID
     * @param thirdPartyName 第三方名称
     * @param ids            投放ID列表
     * @param userID         用户ID
     * @param userName       用户名称
     * @return 响应
     */
    public Result resettingPutInStockNew(long mallID, long thirdPartyID, String thirdPartyName,
                                         List<Long> ids, long userID, String userName) {
        if (ids == null || ids.isEmpty() || mallID < 1 || userID < 1) {
            return ResultBuilder.fail(Code.ParameterError.getDesc());
        }

        List<PutInCouponEntity> opeParamList = new ArrayList<>();

        // 获取券投放信息
        var getPutListByIDsRequest = new GetPutListByIDsRequest();
        getPutListByIDsRequest.setMallID(mallID);
        getPutListByIDsRequest.setPICMIDList(ids);

        var putInCouponManageList = couponAPIClient.getPutListByIDs(getPutListByIDsRequest);

        for (var putManage : putInCouponManageList.getData()) {
            PutInCouponEntity opeParam = new PutInCouponEntity();
            opeParam.setCardVoucherRuleID(putManage.getCardVoucherRuleID());
            opeParam.setEPMaxGet(putManage.getEpMaxGet());
            opeParam.setEDMaxGet(putManage.getEdMaxGet());
            opeParam.setId(putManage.getId());
            opeParam.setIsEDMaxGetInfinite(putManage.getIsEDMaxGetInfinite());
            opeParam.setIsEPMaxGetInfinite(putManage.getIsEPMaxGetInfinite());
            opeParam.setPutInChannelID(putManage.getPutInChannelID());
            opeParam.setThirdPartyID(thirdPartyID);
            opeParam.setThirdPartyName(thirdPartyName);
            opeParam.setThirdPartyItemID(UUID.randomUUID().toString());
            opeParam.setType(putManage.getType());
            opeParamList.add(opeParam);
        }

        if (opeParamList.isEmpty()) {
            return ResultBuilder.success();
        }

        var putInCouponsParam = new PutInCouponBatchRequest();
        putInCouponsParam.setMallID(mallID);
        putInCouponsParam.setUserID(userID);
        putInCouponsParam.setUserName(userName);
        putInCouponsParam.setDeletePutInCoupon(opeParamList);

        couponAPIClient.putInCouponBatch(putInCouponsParam);

        return ResultBuilder.success();
    }

    // ==================== 通过商场ID+商户ID集合查询券模板 ====================

    /**
     * 通过商场ID+商户ID集合查询券模板
     *
     * @param param 查询参数
     * @return 券模板列表
     */
    public Response<List<CouponCardVoucherRuleModel>> getCVRByMallIDAndShopIDList(CouponCardVoucherRuleSearchParam param) {
        if (param.getMallID() < 1) {
            return Response.fail(Code.ParameterError.getDesc());
        }

        List<CardVoucherRule> data;
        if (param.getJoinShopIDList() == null || param.getJoinShopIDList().isEmpty()) {
            data = cardVoucherRuleRepository.getCVRByMallIDAndShopIDList(param.getMallID(), null);
        } else {
            data = cardVoucherRuleRepository.getCVRByMallIDAndShopIDList(param.getMallID(), param.getJoinShopIDList());
        }

        List<CouponCardVoucherRuleModel> data2 = CardVoucherRuleMapping.INSTANCE.toRuleModelList(data);

        if (data == null) {
            return Response.fail(Code.DataEmpty.getDesc());
        }

        return Response.success(data2);
    }

    // ==================== 得到卡券模板的状态 ====================

    /**
     * 得到卡券模板的状态
     *
     * @param param 查询参数
     * @return 状态值
     */
    public MPResponse<Integer> getCouponRuleState(GetCouponRuleStateParam param) {
        MPResponse<Integer> result = new MPResponse<>();
        var cvr = cardVoucherRuleRepository.getByIdAndMallID(param.getCardVoucherRuleID(), param.getMallID());

        if (cvr == null) {
            result.setCode(Code.DataEmpty.getCode());
            result.setMessage(Code.DataEmpty.getDesc());
            result.setData(-1);
            return result;
        }

        result.setCode(Code.Success.getCode());
        result.setMessage(Code.Success.getDesc());
        result.setData(cvr.getState());
        return result;
    }

    // ==================== 根据券模板编号查询对应ID ====================

    /**
     * 根据券模板编号查询对应ID【商场】
     *
     * @param mallID 商场ID
     * @param ruleNo 券模板编号
     * @return 模板ID
     */
    public long getIDByRuleNo(long mallID, String ruleNo) {
        CardVoucherRule rule = cardVoucherRuleRepository.getByRuleNo(mallID, 0, ruleNo);
        return rule != null ? rule.getId() : 0;
    }

    /**
     * 根据券模板编号查询对应ID【集团】
     *
     * @param groupID 集团ID
     * @param ruleNo  券模板编号
     * @return 模板ID
     */
    public long getIDByGroupRuleNo(long groupID, String ruleNo) {
        CardVoucherRule rule = cardVoucherRuleRepository.getByRuleNo(0, groupID, ruleNo);
        return rule != null ? rule.getId() : 0;
    }

    // ==================== 辅助方法 ====================

    /**
     * 小数位数检查
     */
    private boolean decimalDigitsCheck(double value, int digits) {
        String str = String.valueOf(value);
        int dotIndex = str.indexOf('.');
        if (dotIndex == -1) {
            return true;
        }
        String decimalPart = str.substring(dotIndex + 1);
        return decimalPart.length() <= digits;
    }
}
