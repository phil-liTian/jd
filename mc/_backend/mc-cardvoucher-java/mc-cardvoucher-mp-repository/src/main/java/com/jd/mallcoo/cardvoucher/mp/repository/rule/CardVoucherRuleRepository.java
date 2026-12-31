package com.jd.mallcoo.cardvoucher.mp.repository.rule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherRuleResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong.RuleBelongListView;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal.BestowalRulePageRequest;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.rule.JoinShop;
import com.jd.mallcoo.cardvoucher.enums.Basic.*;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.mp.repository.JoinShopDMapping;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingLogRepository;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;

/**
 * 卡券模板信息-异步仓储
 * 对应 C#: CardVoucherRuleRepositoryAsync (Mc.CardVoucher.MP.Repository.Rule)
 */
@Repository
public class CardVoucherRuleRepository extends CardVoucherBaseRepository<CardVoucherRule, Long> {

    private static final String TABLE_NAME = "CardVoucherRule";

    @Autowired
    private OperatingLogRepository operatingLogRepository;

    public Tuple<List<CardVoucherRuleResponse>, Long> getPageList2(CardVoucherRule cvr, List<CardVoucherType> typeList,
                                                                   LocalDateTime createTimeBegin, LocalDateTime createTimeEnd,
                                                                   CheckState[] checkStatList, int pageSize, int pageIndex,
                                                                   Long shopID, boolean isStock) {
        QueryWrapper<CardVoucherRule> countQw = getSelectWhere2(cvr, typeList, createTimeBegin, createTimeEnd, checkStatList, shopID, isStock);
        long count = count(countQw);

        QueryWrapper<CardVoucherRule> qw = getSelectWhere2(cvr, typeList, createTimeBegin, createTimeEnd, checkStatList, shopID, isStock);
        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("_id");
        qw.last("LIMIT " + skip + ", " + pageSize);

        List<CardVoucherRule> dataList = getList(qw);

        List<CardVoucherRuleResponse> cardvoucherRuleList = new ArrayList<>();

        if (dataList != null && !dataList.isEmpty()) {
            for (CardVoucherRule item : dataList) {
                CardVoucherRuleResponse cardVoucherRule = new CardVoucherRuleResponse();
                cardVoucherRule.setMallID(item.getMallID());
                cardVoucherRule.setDelayEffectiveDays(item.getDelayEffectiveDays());
                cardVoucherRule.setDelayEffectiveTime(item.getDelayEffectiveTime());
                cardVoucherRule.setEffectiveDays(item.getEffectiveDays());
                cardVoucherRule.setEffectiveTime(item.getEffectiveTime());
                cardVoucherRule.setFixedDateBegin(item.getFixedDateBegin());
                cardVoucherRule.setFixedDateEnd(item.getFixedDateEnd());
                cardVoucherRule.setId(item.getId());
                cardVoucherRule.setIndateType(item.getIndateType());
                cardVoucherRule.setDateCycleType(item.getDateCycleType());
                cardVoucherRule.setIsThirdVCode(item.getIsThirdVCode());
                if (!CollectionUtils.isEmpty(item.getJoinShopList()))
                    cardVoucherRule.setJoinShopList(JoinShopDMapping.INSTANCE.toModelList(item.getJoinShopList()));
                cardVoucherRule.setIsPwdForVerify(item.isPwdForVerify());
                cardVoucherRule.setCoverImage(item.getCoverImage());
                cardVoucherRule.setName(item.getName());
                cardVoucherRule.setRuleNo(item.getRuleNo());
                if (item.getVerification() == VerificationType.ShopVerification.getCode()) {
                    cardVoucherRule.setMallOrShopName("商家");
                    cardVoucherRule.setShopIDList((item.getJoinShopList() != null && !item.getJoinShopList().isEmpty())
                            ? item.getJoinShopList().stream().map(JoinShop::getId).toList() : new ArrayList<>());
                    List<String> shopNameList = (item.getJoinShopList() != null && !item.getJoinShopList().isEmpty())
                            ? item.getJoinShopList().stream().map(JoinShop::getName).toList() : new ArrayList<>();
                    if (!shopNameList.isEmpty()) {
                        cardVoucherRule.setShopNameList(String.join(",", shopNameList));
                    }
                } else {
                    cardVoucherRule.setMallOrShopName("商场");
                }
                cardVoucherRule.setStoreCount(item.getStoreCount());
                cardVoucherRule.setStoreOverCount(item.getStoreOverCount());
                cardVoucherRule.setSubtitle(item.getSubtitle());
                cardVoucherRule.setType(item.getType());
                cardVoucherRule.setTypeName(CommonEnum.getEnum(item.getType(), CardVoucherType.class).getDesc());
                cardVoucherRule.setUpdateName(item.getUpdateName());
                cardVoucherRule.setUpdateTime(item.getUpdateTime());
                cardVoucherRule.setVerification(item.getVerification());
                cardVoucherRule.setWxCheckState(item.getWxCheckState());
                cardVoucherRule.setStatuName(CommonEnum.getEnum(item.getWxCheckState(), CheckState.class).getDesc());
                cardvoucherRuleList.add(cardVoucherRule);
            }
        }

        return new Tuple<>(cardvoucherRuleList, count);
    }

    public Tuple<List<CardVoucherRule>, Long> getPageList3(CardVoucherRule cvr, LocalDateTime createTimeBegin,
                                                           LocalDateTime createTimeEnd, CheckState[] checkStatList,
                                                           int pageSize, int pageIndex, Long joinShopID, boolean isStock,
                                                           boolean isPWDVer, boolean isThirdVCode, int blevelType,
                                                           LocalDateTime updateTimeBegin, LocalDateTime updateTimeEnd) {
        QueryWrapper<CardVoucherRule> countQw = getSelectWhere3(cvr, createTimeBegin, createTimeEnd, checkStatList, joinShopID, isStock,
                isPWDVer, isThirdVCode, blevelType, updateTimeBegin, updateTimeEnd);
        long count = count(countQw);

        QueryWrapper<CardVoucherRule> qw = getSelectWhere3(cvr, createTimeBegin, createTimeEnd, checkStatList, joinShopID, isStock,
                isPWDVer, isThirdVCode, blevelType, updateTimeBegin, updateTimeEnd);
        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("CreateTime");
        qw.last("LIMIT " + skip + ", " + pageSize);

        List<CardVoucherRule> dataList = getList(qw);
        return new Tuple<>(dataList, count);
    }

    public String getByMaxRuleNoMall(long mallID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.and(w -> w.and(inner -> inner.eq("MallID", mallID).eq("LevelType", LevelType.Mall.getCode()).eq("CreateLevelType", CreateLevelType.OneSelf.getCode()))
                .or(inner -> inner.eq("MallID", mallID).eq("LevelType", LevelType.Group.getCode()).eq("CreateLevelType", CreateLevelType.Distribution.getCode()))
                .or(inner -> inner.eq("MallID", mallID).eq("LevelType", LevelType.Shop.getCode()).eq("CreateLevelType", CreateLevelType.Distribution.getCode())))
                .orderByDesc("_id");
        CardVoucherRule data = get(qw);
        return data != null ? data.getRuleNo() : null;
    }

    public String getByMaxRuleNoGroup(long groupID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("GroupID", groupID).eq("LevelType", LevelType.Group.getCode()).eq("CreateLevelType", CreateLevelType.OneSelf.getCode())
                .orderByDesc("_id");
        CardVoucherRule data = get(qw);
        return data != null ? data.getRuleNo() : null;
    }

    public String getByMaxRuleNoShop(long mallID, long shopID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).eq("ShopID", shopID)
                .eq("LevelType", LevelType.Shop.getCode()).eq("CreateLevelType", CreateLevelType.OneSelf.getCode())
                .orderByDesc("_id");
        CardVoucherRule data = get(qw);
        return data != null ? data.getRuleNo() : null;
    }

    public List<CardVoucherRule> getListByIDList(List<Long> idList) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.in("_id", idList);
        return getList(qw);
    }

    public CardVoucherRule getByCVRIDAndMallID(long cvrID, long mallID, long groupID, long shopID) {
        QueryWrapper<CardVoucherRule> qw = getCVRByMallIDFilter(List.of(cvrID), mallID, groupID, shopID);
        return get(qw);
    }

    public CardVoucherRule getByCVRIDAndMallID(long cvrID, long mallID) {
        return getByCVRIDAndMallID(cvrID, mallID, 0L, 0L);
    }

    public List<CardVoucherRule> getListByCVRIDAndMallID(List<Long> cvrIDs, long mallID, long groupID, long shopID) {
        QueryWrapper<CardVoucherRule> qw = getCVRByMallIDFilter(cvrIDs, mallID, groupID, shopID);
        return getList(qw);
    }

    private QueryWrapper<CardVoucherRule> getCVRByMallIDFilter(List<Long> cvrIDs, long mallID, long groupID, long shopID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.in("_id", cvrIDs);
        if (BaseNumberUtil.gtZero(mallID)) {
            qw.eq("MallID", mallID);
        } else {
            qw.eq("GroupID", groupID);
        }
        if (BaseNumberUtil.gtZero(shopID)) {
            qw.eq("ShopID", shopID);
        }
        return qw;
    }

    public CardVoucherRule getByRuleNo(long mallID, long groupID, String ruleNO) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("RuleNo", ruleNO);
        if (BaseNumberUtil.gtZero(mallID)) {
            qw.eq("MallID", mallID);
        }
        if (BaseNumberUtil.gtZero(groupID)) {
            qw.eq("GroupID", groupID);
        }
        return get(qw);
    }

    public CardVoucherRule modify(long id, CardVoucherRule cvr, CardVoucherRule contentAfter, boolean isPutIn) {
        if (BaseNumberUtil.gtZero(cvr.getId())) {
            UpdateWrapper<CardVoucherRule> uw = new UpdateWrapper<>();
            uw.eq("_id", cvr.getId())
                    .set("UpdateID", cvr.getUpdateID())
                    .set("UpdateName", cvr.getUpdateName())
                    .set("UpdateTime", cvr.getUpdateTime())
                    .set("BusineServiceList", cvr.getBusineServiceList())
                    .set("ConsumerHotline", cvr.getConsumerHotline())
                    .set("CoverImage", cvr.getCoverImage())
                    .set("DelayEffectiveDays", cvr.getDelayEffectiveDays())
                    .set("DelayEffectiveTime", cvr.getDelayEffectiveTime())
                    .set("EffectiveDays", cvr.getEffectiveDays())
                    .set("EffectiveTime", cvr.getEffectiveTime())
                    .set("DateCycleType", cvr.getDateCycleType())
                    .set("Desc", cvr.getDesc())
                    .set("SingleCosts", cvr.getSingleCosts())
                    .set("Subsidy", cvr.getSubsidy())
                    .set("IsCompensation", cvr.isCompensation())
                    .set("IsCompenScale", cvr.isCompenScale())
                    .set("IsDonation", cvr.getIsDonation())
                    .set("DonationCount", cvr.getDonationCount())
                    .set("Deductible", cvr.getDeductible())
                    .set("EntranceList", cvr.getEntranceList())
                    .set("FixedDateBegin", cvr.getFixedDateBegin())
                    .set("FixedDateEnd", cvr.getFixedDateEnd())
                    .set("GraphicDescList", cvr.getGraphicDescList())
                    .set("InsteadMoney", cvr.getInsteadMoney())
                    .set("InsteadTime", cvr.getInsteadTime())
                    .set("IsDonationUser", cvr.isDonationUser())
                    .set("IsPwdForVerify", cvr.isPwdForVerify())
                    .set("IsShareLQLink", cvr.isShareLQLink())
                    .set("IsThirdVCode", cvr.getIsThirdVCode())
                    .set("JoinMallList", cvr.getJoinMallList())
                    .set("JoinShopList", cvr.getJoinShopList())
                    .set("OperationTips", cvr.getOperationTips())
                    .set("PartTimeList", cvr.getPartTimeList())
                    .set("Subtitle", cvr.getSubtitle())
                    .set("UseDesc", cvr.getUseDesc())
                    .set("DPTList", cvr.getDptList())
                    .set("IsAllApplyBusiness", cvr.isAllApplyBusiness())
                    .set("ApplyChannelList", cvr.getApplyChannelList())
                    .set("IndateType", cvr.getIndateType())
                    .set("ReduceMoney", cvr.getReduceMoney())
                    .set("DiscountAmount", cvr.getDiscountAmount())
                    .set("YouHuiInfo", cvr.getYouHuiInfo())
                    .set("ExchangeInfo", cvr.getExchangeInfo())
                    .set("MallLogo", cvr.getMallLogo())
                    .set("IsUseDist", cvr.getIsUseDist())
                    .set("DistKM", cvr.getDistKM())
                    .set("IsExpireMsg", cvr.isExpireMsg())
                    .set("ExpireMsgTime", cvr.getExpireMsgTime())
                    .set("JumpButton", cvr.getJumpButton());

            if (!isPutIn) {
                uw.set("Name", cvr.getName()).set("Verification", cvr.getVerification());
            }

            if (cvr.getShowType() != CouponShowType.None.getCode()) {
                uw.set("ShowType", cvr.getShowType());
            }

            if (contentAfter == null) {
                return null;
            }

            QueryWrapper<CardVoucherRule> readQw = new QueryWrapper<>();
            readQw.eq("_id", cvr.getId()).eq("Type", cvr.getType()).eq("MallID", cvr.getMallID());

            uw.eq("Type", cvr.getType()).eq("MallID", cvr.getMallID());
            CardVoucherRule newRule = findOneAndUpdate(readQw, uw);
            operatingLogRepository.addLog(cvr.getMallID(), cvr.getGroupID(), cvr.getCreateID(), cvr.getCreateName(),
                    LogType.Update, "newRule", "contentAfter", TABLE_NAME);

            return newRule;
        }
        return null;
    }

    public void changeActive(long id, long mallID, ActiveStatus activeStatus, long updateID, String updateName) {
        UpdateWrapper<CardVoucherRule> uw = new UpdateWrapper<>();
        uw.eq("_id", id).eq("MallID", mallID)
                .set("ActiveStatus", activeStatus.getCode())
                .set("UpdateID", updateID)
                .set("UpdateName", updateName)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    public CardVoucherRule operatingStoreCount(long id, int storeCount, long mallID, long groupID,
                                               long userID, String userName) {
        CardVoucherRule cvr;
        String msg = "";
        try {
            UpdateWrapper<CardVoucherRule> uw = new UpdateWrapper<>();
            uw.eq("_id", id)
                    .setSql("StoreCount = StoreCount + " + storeCount)
                    .setSql("StoreOverCount = StoreOverCount + " + storeCount)
                    .set("UpdateID", userID).set("UpdateName", userName).set("UpdateTime", LocalDateTime.now());
            if (BaseNumberUtil.ltZero(storeCount)) {
                uw.ge("StoreCount", Math.abs(storeCount)).ge("StoreOverCount", Math.abs(storeCount));
            }

            QueryWrapper<CardVoucherRule> readQw = new QueryWrapper<>();
            readQw.eq("_id", id);
            if (BaseNumberUtil.ltZero(storeCount)) {
                readQw.ge("StoreCount", Math.abs(storeCount)).ge("StoreOverCount", Math.abs(storeCount));
            }

            cvr = findOneAndUpdate(readQw, uw);
        } catch (Exception e) {
            msg = "更新失败";
            return null;
        } finally {
            operatingLogRepository.addLog(mallID, groupID, userID, userName, LogType.UpdateStoreCount,
                    "对ID为【" + id + "】的数据更新库存【" + storeCount + "】【更新总库存及剩余库存】", msg, TABLE_NAME);
        }
        return cvr;
    }

    public CardVoucherRule operatingStoreOverGount(long id, int storeOverCount, long mallID, long groupID,
                                                   long userID, String userName) {
        CardVoucherRule cvr;
        String msg = "";
        try {
            UpdateWrapper<CardVoucherRule> uw = new UpdateWrapper<>();
            uw.eq("_id", id)
                    .setSql("StoreOverCount = StoreOverCount + " + storeOverCount)
                    .set("UpdateTime", LocalDateTime.now());
            if (BaseNumberUtil.ltZero(storeOverCount)) {
                uw.ge("StoreOverCount", Math.abs(storeOverCount));
            }

            QueryWrapper<CardVoucherRule> readQw = new QueryWrapper<>();
            readQw.eq("_id", id);
            if (BaseNumberUtil.ltZero(storeOverCount)) {
                readQw.ge("StoreOverCount", Math.abs(storeOverCount));
            }

            cvr = findOneAndUpdate(readQw, uw);
        } catch (Exception e) {
            msg = "更新失败";
            return null;
        } finally {
            operatingLogRepository.addLog(mallID, groupID, userID, userName, LogType.UpdateStoreCount,
                    "对ID为【" + id + "】的数据更新库存【" + storeOverCount + "】【仅更新剩余库存】", msg, TABLE_NAME);
        }
        return cvr;
    }

    public void add(CardVoucherRule cvr) {
        insert(cvr);
        operatingLogRepository.addLog(cvr.getMallID(), cvr.getGroupID(), cvr.getCreateID(), cvr.getCreateName(),
                LogType.Add, "cvr", null, TABLE_NAME);
    }

    private QueryWrapper<CardVoucherRule> getSelectWhere2(CardVoucherRule cvr, List<CardVoucherType> typeList, LocalDateTime createTimeBegin,
                                  LocalDateTime createTimeEnd, CheckState[] checkStatList, Long shopID, boolean isStock) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("MallID", cvr.getMallID());

        if (BaseNumberUtil.gtZero(cvr.getState())) {
            qw.eq("State", cvr.getState());
        }
        if (cvr.getConsumerHotline() != null && !cvr.getConsumerHotline().isEmpty()) {
            qw.eq("ConsumerHotline", cvr.getConsumerHotline());
        }
        if (BaseNumberUtil.gtZero(cvr.getCreateID())) {
            qw.eq("CreateID", cvr.getCreateID());
        }
        if (cvr.getCreateName() != null && !cvr.getCreateName().isEmpty()) {
            qw.eq("CreateName", cvr.getCreateName());
        }

        boolean hasCreateTimeBegin = createTimeBegin != null;
        boolean hasCreateTimeEnd = createTimeEnd != null;
        if (hasCreateTimeBegin && hasCreateTimeEnd && !createTimeEnd.isBefore(createTimeBegin)) {
            qw.ge("CreateTime", createTimeBegin).le("CreateTime", createTimeEnd);
        } else if (hasCreateTimeBegin) {
            qw.ge("CreateTime", createTimeBegin);
        } else if (hasCreateTimeEnd) {
            qw.le("CreateTime", createTimeEnd);
        }

        if (cvr.getName() != null && !cvr.getName().isEmpty()) {
            qw.eq("Name", cvr.getName());
        }
        if (cvr.getRuleNo() != null && !cvr.getRuleNo().isEmpty()) {
            qw.eq("RuleNo", cvr.getRuleNo());
        }

        if (cvr.getType() != CardVoucherType.None.getCode()) {
            qw.eq("Type", cvr.getType());
        } else {
            if (typeList != null && !typeList.isEmpty()) {
                qw.in("Type", typeList.stream().map(CardVoucherType::getCode).toList());
            }
        }

        if (cvr.getVerification() != VerificationType.None.getCode()) {
            qw.eq("Verification", cvr.getVerification());
        }

        if (cvr.getIndateType() == IndateType.Fixed.getCode() && cvr.getFixedDateEnd() != null) {
            qw.and(w -> w.ge("FixedDateEnd", cvr.getFixedDateEnd())
                    .or(inner -> inner.lt("FixedDateEnd", new Date(0))));
        }

        qw.eq("WXCheckState", CheckState.Success.getCode());

        if (checkStatList != null && checkStatList.length > 0) {
            qw.in("WXCheckState", java.util.Arrays.stream(checkStatList).map(CheckState::getCode).toArray());
        }

        if (BaseNumberUtil.gtZero(shopID)) {
            qw.eq("JoinShopList.ID", shopID);
        }

        if (isStock) {
            qw.gt("StoreCount", 0).gt("StoreOverCount", 0);
        }

        List<Integer> okIndateTypeCodeList = List.of(IndateType.Empty.getCode(), IndateType.RelativeDays.getCode(), IndateType.RelativeCycle.getCode());
        qw.in("IndateType", okIndateTypeCodeList)
                .and(w -> w.and(inner -> inner.eq("IndateType", IndateType.Fixed.getCode()).gt("FixedDateEnd", LocalDateTime.now()))
                        .or(inner2 -> inner2.eq("IndateType", IndateType.Empty.getCode())));

        return qw;
    }

    private QueryWrapper<CardVoucherRule> getSelectWhere3(CardVoucherRule cvr, LocalDateTime createTimeBegin, LocalDateTime createTimeEnd,
                                  CheckState[] checkStatList, Long joinShopID, boolean isStock, boolean isPWDVer,
                                  boolean isThirdVCode, int blevelType, LocalDateTime updateTimeBegin,
                                  LocalDateTime updateTimeEnd) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        if (BaseNumberUtil.gtZero(cvr.getMallID())) {
            qw.eq("MallID", cvr.getMallID());
        } else {
            qw.eq("GroupID", cvr.getGroupID());
        }
        if (BaseNumberUtil.gtZero(cvr.getShopID())) {
            qw.eq("ShopID", cvr.getShopID());
        }
        BlevelType blevelType1 = CommonEnum.getEnum(blevelType, BlevelType.class);
        switch (blevelType1) {
            case Group:
                qw.eq("LevelType", LevelType.Group.getCode()).eq("CreateLevelType", CreateLevelType.OneSelf.getCode());
                break;
            case Mall:
                qw.eq("LevelType", LevelType.Mall.getCode()).eq("CreateLevelType", CreateLevelType.OneSelf.getCode());
                break;
            case GroupToMall:
                qw.eq("LevelType", LevelType.Group.getCode()).eq("CreateLevelType", CreateLevelType.Distribution.getCode());
                break;
            case Shop:
                qw.eq("LevelType", LevelType.Shop.getCode()).eq("CreateLevelType", CreateLevelType.OneSelf.getCode());
                break;
            case Shop_And_ShopToMall:
                qw.eq("LevelType", LevelType.Shop.getCode());
                break;
        }

        if (BaseNumberUtil.gtZero(cvr.getState())) {
            qw.eq("State", cvr.getState());
        }
        if (cvr.getConsumerHotline() != null && !cvr.getConsumerHotline().isEmpty()) {
            qw.eq("ConsumerHotline", cvr.getConsumerHotline());
        }
        if (BaseNumberUtil.gtZero(cvr.getCreateID())) {
            qw.eq("CreateID", cvr.getCreateID());
        }
        if (cvr.getCreateName() != null && !cvr.getCreateName().isEmpty()) {
            qw.eq("CreateName", cvr.getCreateName());
        }

        if (createTimeBegin != null && createTimeEnd != null) {
            qw.ge("CreateTime", createTimeBegin).le("CreateTime", createTimeEnd);
        } else if (createTimeBegin != null) {
            qw.ge("CreateTime", createTimeBegin);
        } else if (createTimeEnd != null) {
            qw.le("CreateTime", createTimeEnd);
        }

        if (updateTimeBegin != null && updateTimeEnd != null) {
            qw.ge("UpdateTime", updateTimeBegin).le("UpdateTime", updateTimeEnd);
        } else if (updateTimeBegin != null) {
            qw.ge("UpdateTime", updateTimeBegin);
        } else if (updateTimeEnd != null && updateTimeEnd.isAfter(updateTimeBegin)) {
            qw.le("UpdateTime", updateTimeEnd);
        }

        if (BaseNumberUtil.gtZero(cvr.getId())) {
            qw.eq("_id", cvr.getId());
        } else {
            if (cvr.getName() != null && !cvr.getName().isEmpty()) {
                qw.like("Name", cvr.getName());
            }
            if (cvr.getRuleNo() != null && !cvr.getRuleNo().isEmpty()) {
                qw.like("RuleNo", cvr.getRuleNo());
            }
        }

        if (BaseNumberUtil.gtZero(cvr.getGroupRuleID())) {
            qw.eq("GroupRuleID", cvr.getGroupRuleID());
        }
        if (cvr.getGroupRuleNo() != null && !cvr.getGroupRuleNo().isEmpty()) {
            qw.eq("GroupRuleNo", cvr.getGroupRuleNo());
        }

        if (cvr.getType() != CardVoucherType.None.getCode()) {
            qw.eq("Type", cvr.getType());
        }
        if (cvr.getVerification() != VerificationType.None.getCode()) {
            qw.eq("Verification", cvr.getVerification());
        }

        if (cvr.getFixedDateEnd() != null && !cvr.getFixedDateEnd().equals(TimeUtil.getLocalDateTimeMin())) {
            qw.ge("FixedDateEnd", cvr.getFixedDateEnd());
        }

        if (checkStatList != null && checkStatList.length > 0) {
            qw.in("WXCheckState", java.util.Arrays.stream(checkStatList).map(CheckState::getCode).toArray());
        }

        if (BaseNumberUtil.gtZero(joinShopID)) {
            qw.eq("JoinShopList.ID", joinShopID);
        }

        if (isStock) {
            qw.gt("StoreCount", 0).gt("StoreOverCount", 0);
        }

        if (isPWDVer) {
            qw.eq("IsPwdForVerify", cvr.isPwdForVerify());
        }

        if (isThirdVCode) {
            qw.eq("IsThirdVCode", cvr.getIsThirdVCode());
        }

        if (cvr.getActiveStatus() != (ActiveStatus.None.getCode())) {
            qw.eq("ActiveStatus", cvr.getActiveStatus());
        }

        return qw;
    }

    public void updateVerifyVersionID(long id, long verifiRuleVersionID) {
        UpdateWrapper<CardVoucherRule> uw = new UpdateWrapper<>();
        uw.eq("_id", id).set("VerifiRuleVersionID", verifiRuleVersionID).set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    public List<CardVoucherRule> getCVRByMallIDAndShopIDList(long mallID, List<Long> shopIDList) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
                .eq("State", 3)
                .eq("Verification", 3)
                .and(w -> w.and(inner -> inner.eq("IsFixedDate", true).le("FixedDateBegin", LocalDateTime.now()).ge("FixedDateEnd", LocalDateTime.now()))
                        .or(inner2 -> inner2.eq("IsFixedDate", false)));
        if (shopIDList != null) {
            // TODO(mongo-to-mysql): 原MongoDB elemMatch 查询 JoinShopList 数组内嵌对象，MySQL需用 JSON_CONTAINS 或拆表重写
            qw.in("JoinShopList._id", shopIDList);
        }
        qw.select("_id", "Name", "JoinShopList");
        return getList(qw);
    }

    public List<CardVoucherRule> getAllDistribByGroupRuleID(long groupID, long groupRuleID) {
        QueryWrapper<CardVoucherRule> qw = getAllDistribByGroupRuleIDFilter(groupID, groupRuleID);
        return getList(qw);
    }

    public List<CardVoucherRule> getAllDistribIDByGroupRuleID(long groupID, long groupRuleID) {
        QueryWrapper<CardVoucherRule> qw = getAllDistribByGroupRuleIDFilter(groupID, groupRuleID);
        qw.select("_id");
        return getList(qw);
    }

    private QueryWrapper<CardVoucherRule> getAllDistribByGroupRuleIDFilter(long groupID, long groupRuleID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("GroupID", groupID).gt("MallID", 0).eq("GroupRuleID", groupRuleID)
                .eq("LevelType", LevelType.Group.getCode()).eq("CreateLevelType", CreateLevelType.Distribution.getCode());
        return qw;
    }

    public List<CardVoucherRule> getBelongListPage(RuleBelongListView param) {
        QueryWrapper<CardVoucherRule> qw = getBelongListPageSearchWhere(param);
        qw.select("_id", "RuleNo", "Name", "IsEmptyValidityDate", "IsFixedDate", "IndateType",
                "FixedDateBegin", "FixedDateEnd", "DelayEffectiveDays", "DelayEffectiveTime", "EffectiveDays",
                "EffectiveTime", "DateCycleType", "StoreCount", "StoreOverCount", "MallID", "MallName",
                "UpdateID", "UpdateName", "UpdateTime", "GroupID", "GroupRuleID", "GroupRuleNo");
        qw.orderByDesc("UpdateTime");
        int skipCount = (param.getPageIndex() - 1) * param.getPageSize();
        qw.last("LIMIT " + skipCount + ", " + param.getPageSize());
        return getList(qw);
    }

    public long getBelongListCount(RuleBelongListView param) {
        QueryWrapper<CardVoucherRule> qw = getBelongListPageSearchWhere(param);
        return count(qw);
    }

    private QueryWrapper<CardVoucherRule> getBelongListPageSearchWhere(RuleBelongListView param) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("GroupID", param.getGroupID()).eq("LevelType", LevelType.Group.getCode())
                .eq("CreateLevelType", CreateLevelType.Distribution.getCode());

        if (BaseNumberUtil.gtZero(param.getRuleID())) {
            qw.eq("_id", param.getRuleID());
        }
        if (BaseNumberUtil.gtZero(param.getGroupRuleID())) {
            qw.eq("GroupRuleID", param.getGroupRuleID());
        }
        if (param.getDistributeMallIDList() != null && !param.getDistributeMallIDList().isEmpty()) {
            qw.in("MallID", param.getDistributeMallIDList());
        }

        return qw;
    }

    public List<CardVoucherRule> getStoreListByIDs(List<Long> ids) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.in("_id", ids).select("_id", "StoreCount", "StoreOverCount", "State");
        return getList(qw);
    }

    public List<CardVoucherRule> getDistribStoreByMalls(long groupID, long groupRuleID, List<Long> mallIDs) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("GroupID", groupID).in("MallID", mallIDs).eq("GroupRuleID", groupRuleID)
                .eq("LevelType", LevelType.Group.getCode()).eq("CreateLevelType", CreateLevelType.Distribution.getCode())
                .select("_id", "MallID", "StoreCount", "StoreOverCount");
        return getList(qw);
    }

    public void updateGroupRuleIDByAdd(CardVoucherRule cvr) {
        UpdateWrapper<CardVoucherRule> uw = new UpdateWrapper<>();
        uw.eq("_id", cvr.getId())
                .set("GroupRuleID", cvr.getId()).set("GroupRuleNo", cvr.getRuleNo())
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    public boolean isDistribByMallID(long mallID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).eq("LevelType", LevelType.Group.getCode())
                .eq("CreateLevelType", CreateLevelType.Distribution.getCode())
                .select("_id");
        CardVoucherRule rule = get(qw);
        return rule != null;
    }

    public List<CardVoucherRule> getDistribByIDs(long groupID, List<Long> groupRuleIDs) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("GroupID", groupID).in("GroupRuleID", groupRuleIDs)
                .eq("LevelType", LevelType.Group.getCode()).eq("CreateLevelType", CreateLevelType.Distribution.getCode())
                .select("_id", "GroupRuleID");
        return getList(qw);
    }

    public CardVoucherRule getStoreByID(long groupID, long mallID, long id) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("_id", id);
        if (BaseNumberUtil.gtZero(mallID)) {
            qw.eq("MallID", mallID);
        } else {
            qw.eq("GroupID", groupID);
        }
        qw.select("State", "StoreCount", "StoreOverCount", "IsThirdVCode");
        return get(qw);
    }

    public void deleteByID(long groupID, long mallID, long id, int storeCount, int storeOverCount,
                           long updateID, String updateName) {
        QueryWrapper<CardVoucherRule> readQw = new QueryWrapper<>();
        readQw.eq("_id", id).eq("StoreCount", storeCount).eq("StoreOverCount", storeOverCount);
        if (BaseNumberUtil.gtZero(mallID)) {
            readQw.eq("MallID", mallID);
        } else {
            readQw.eq("GroupID", groupID);
        }

        UpdateWrapper<CardVoucherRule> uw = new UpdateWrapper<>();
        uw.eq("_id", id).eq("StoreCount", storeCount).eq("StoreOverCount", storeOverCount);
        if (BaseNumberUtil.gtZero(mallID)) {
            uw.eq("MallID", mallID);
        } else {
            uw.eq("GroupID", groupID);
        }
        uw.set("State", State.Deleted.getCode())
                .set("UpdateID", updateID)
                .set("UpdateName", updateName)
                .set("UpdateTime", LocalDateTime.now());
        findOneAndUpdate(readQw, uw);
    }

    public List<CardVoucherRule> getBestowalPage(BestowalRulePageRequest request) {
        QueryWrapper<CardVoucherRule> qw = getBestowalPageSearchWhere(request);
        qw.orderByDesc("UpdateTime");
        int skipCount = (request.getPageIndex() - 1) * request.getPageSize();
        qw.last("LIMIT " + skipCount + ", " + request.getPageSize());
        return getList(qw);
    }

    public long getBestowalCount(BestowalRulePageRequest request) {
        QueryWrapper<CardVoucherRule> qw = getBestowalPageSearchWhere(request);
        return count(qw);
    }

    private QueryWrapper<CardVoucherRule> getBestowalPageSearchWhere(BestowalRulePageRequest request) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("MallID", request.getMallID()).eq("ShopID", request.getShopID())
                .eq("LevelType", LevelType.Shop.getCode()).eq("CreateLevelType", CreateLevelType.Distribution.getCode());

        if (request.getName() != null && !request.getName().isBlank()) {
            qw.like("Name", request.getName());
        }
        if (request.getType() != null && !request.getType().equals(CardVoucherType.None.getCode())) {
            qw.eq("Type", request.getType());
        }
        if (Boolean.TRUE.equals(request.getIsStock())) {
            qw.gt("StoreOverCount", 0);
        }

        return qw;
    }

    public List<CardVoucherRule> getBestowalByShopRuleIDs(List<Long> shopRuleIDs, long mallID, long shopID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).eq("ShopID", shopID).in("ShopRuleID", shopRuleIDs)
                .eq("LevelType", LevelType.Shop.getCode()).eq("CreateLevelType", CreateLevelType.Distribution.getCode());
        return getList(qw);
    }

    public void updateToDraft(long mallID, long ruleID, long updateID, String updateName) {
        UpdateWrapper<CardVoucherRule> uw = new UpdateWrapper<>();
        uw.eq("_id", ruleID).eq("MallID", mallID)
                .set("ActiveStatus", ActiveStatus.Draft.getCode())
                .set("UpdateID", updateID)
                .set("UpdateName", updateName)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    public List<CardVoucherRule> getListByFlushActive(long minID, long maxID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.gt("_id", minID).le("_id", maxID).select("_id", "ActiveStatus");
        return getList(qw);
    }

    public void updateBatchActive(List<Long> ids) {
        UpdateWrapper<CardVoucherRule> uw = new UpdateWrapper<>();
        uw.in("_id", ids).set("ActiveStatus", ActiveStatus.Activated.getCode());
        updateMany(uw);
    }

    public CardVoucherRule getByIdAndMallID(Long cardVoucherRuleID, Long mallID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("_id", cardVoucherRuleID).eq("MallID", mallID);
        return get(qw);
    }
}
