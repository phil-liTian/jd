package com.jd.mallcoo.crm.business;

import com.google.common.base.Strings;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticContext;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticFactory;
import com.jd.mallcoo.crm.business.bonus.center.tactic.ConsumeTac;
import com.jd.mallcoo.crm.business.ladder.center.GradeRecordBiz;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.BonusBizCodeEnum;
import com.jd.mallcoo.crm.code.api.ConsumeCodeEnum;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.code.api.RiskCodeEnum;
import com.jd.mallcoo.crm.contract.request.ConsumeActivityBonusOtherConditionRequest;
import com.jd.mallcoo.crm.contract.request.consume.SerialNumberStrong;
import com.jd.mallcoo.crm.contract.request.consume.SerialNumberWeak;
import com.jd.mallcoo.crm.contract.response.dto.ConsumeActivityBonusOtherConditionDTO;
import com.jd.mallcoo.crm.domain.BonusCenterEntity;
import com.jd.mallcoo.crm.domain.GetConsumeBonusEntity;
import com.jd.mallcoo.crm.domain.GetConsumeBonusREntity;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class ConsumeBiz {

    @Autowired
    private ConsumeRepository consumeRepository;
    @Autowired
    private ConsBonusHistoryRepository consBonusHistoryRepo;
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private ShopRepository shopRepository;
    @Autowired
    private UserRepository userRepository;
    @Autowired
    private UserInfoRepository userInfoRepository;
    @Autowired
    private MemberRepository memberRepository;
    @Autowired
    private BonusRepository bonusRepository;
    @Autowired
    private BonusTacticFactory bonusTacticFactory;
    @Autowired
    private BonusTacticContext bonusTacticContext;
    @Autowired
    private BonusConfigRepository bonusConfigRepository;
    @Autowired
    private BonusActivityRuleRepository bonusActivityRuleRepository;
    @Autowired
    private MemberUpDeTaskRepository memberUpDeTaskRepository;
    @Resource
    private ConsumeUserActivityPeriodRepo consumeUserActivityPeriodRepo;
    @Autowired
    private ConsumeTac consumeTac;
    @Autowired
    private CategoryRepository categoryRepository;
    @Autowired
    private GradeRecordBiz gradeRecordBiz;

    public ConsBonusHistory getConsBonusHistory(SerialNumberStrong strong, SerialNumberWeak weak) {
        ConsBonusHistory history = null;
        if (strong != null) {
            if (strong.getProjectId() <= 0 || Strings.isNullOrEmpty(strong.getTradeNo())) {
                return null;
            }
            history = consBonusHistoryRepo.selectConsBonusHistory(strong.getProjectId(), strong.getShopId(), strong.getShopCode(), strong.getTradeNo());
        } else if (weak != null) {
            if (weak.getProjectId() <= 0) {
                return null;
            }
            history = consBonusHistoryRepo.selectConsBonusHistory(weak.getProjectId(), weak.getShopId(), weak.getShopCode(), weak.getAmount(), weak.getTradeTime());
            if (history == null) {
                return null;
            }
            if (StringUtils.isNotEmpty(weak.getDeviceId()) && StringUtils.isNotEmpty(history.getDeviceId()) && !weak.getDeviceId().equals(history.getDeviceId())) {
                ConsBonusHistory historyTemp = consBonusHistoryRepo.selectConsBonusHistory(weak.getProjectId(), weak.getShopId(), weak.getShopCode(), weak.getAmount(), weak.getTradeTime(), weak.getDeviceId());
                if (historyTemp != null) {
                    return historyTemp;
                }
            }
            if (StringUtils.isNotEmpty(weak.getTradeSerialNo()) && StringUtils.isNotEmpty(history.getTradeSerialNo())
                    && !weak.getTradeSerialNo().equals(history.getTradeSerialNo())) {
                history = consBonusHistoryRepo.selectByTradeSerialNo(weak.getProjectId(), weak.getShopId(), weak.getShopCode(), weak.getAmount(), weak.getTradeTime(), weak.getTradeSerialNo());
            }
        }
        return history;
    }

    public Consume GetConsumeHistory(SerialNumberStrong serialNumberStrong, SerialNumberWeak serialNumberWeak, Long userID, Integer consBonusOrigin, String appChannelID) {
        Consume resCons = null;
        if (serialNumberStrong != null) {
            if (!serialNumberStrong.getShopId().equals(0L)) {
                resCons = consumeRepository.GetConsumeByShopId(serialNumberStrong.getProjectId(), serialNumberStrong.getShopId(), serialNumberStrong.getTradeNo());
            } else if (StringUtils.isNotEmpty(serialNumberStrong.getShopCode())) {
                resCons = consumeRepository.GetConsumeByShopCode(serialNumberStrong.getProjectId(), serialNumberStrong.getShopCode(), serialNumberStrong.getTradeNo());
            }
        } else if (serialNumberWeak != null) {
            if (!serialNumberWeak.getShopId().equals(0L)) {
                resCons = consumeRepository.GetConsumeByShopIdAndAmount(serialNumberWeak.getProjectId(), serialNumberWeak.getShopId(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime());
            } else if (StringUtils.isNotEmpty(serialNumberWeak.getShopCode())) {
                resCons = consumeRepository.GetConsumeByShopCodeAndAmount(serialNumberWeak.getProjectId(), serialNumberWeak.getShopCode(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime());
            }
            if (resCons != null) {
                Consume consTemp = null;
                if ((StringUtils.isNotEmpty(serialNumberWeak.getDeviceId()) && StringUtils.isNotEmpty(resCons.getDeviceId()) && !serialNumberWeak.getDeviceId().equals(resCons.getDeviceId()))
                        || (consTemp == null && StringUtils.isNotEmpty(serialNumberWeak.getTradeSerialNo()) && StringUtils.isNotEmpty(resCons.getTradeSerialNo()) && !serialNumberWeak.getTradeSerialNo().equals(resCons.getTradeSerialNo()))) {
                    if (StringUtils.isNotEmpty(serialNumberWeak.getDeviceId()) && StringUtils.isNotEmpty(resCons.getDeviceId()) && !serialNumberWeak.getDeviceId().equals(resCons.getDeviceId())) {
                        consTemp = consumeRepository.GetConsumeByShopIdOrShopCodeAndAmountAndDviceId(serialNumberWeak.getProjectId(), serialNumberWeak.getShopId(), serialNumberWeak.getShopCode(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), serialNumberWeak.getDeviceId());
                        if (!serialNumberWeak.getShopId().equals(0L)) {
                            consTemp = consumeRepository.GetConsumeByShopIdAndAmountAndDviceId(serialNumberWeak.getProjectId(), serialNumberWeak.getShopId(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), serialNumberWeak.getDeviceId());
                        }
                        if (StringUtils.isNotEmpty(serialNumberWeak.getShopCode())) {
                            consTemp = consumeRepository.GetConsumeByShopCodeAndAmountAndDviceId(serialNumberWeak.getProjectId(), serialNumberWeak.getShopCode(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), serialNumberWeak.getDeviceId());
                        }
                    }
                    if (consTemp == null && StringUtils.isNotEmpty(serialNumberWeak.getTradeSerialNo()) && StringUtils.isNotEmpty(resCons.getTradeSerialNo()) && !serialNumberWeak.getTradeSerialNo().equals(resCons.getTradeSerialNo())) {
                        if (!serialNumberWeak.getShopId().equals(0L)) {
                            consTemp = consumeRepository.GetConsumeByShopIdAndAmountAndTradeSerialNo(serialNumberWeak.getProjectId(), serialNumberWeak.getShopId(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), serialNumberWeak.getTradeSerialNo());
                        }
                        if (StringUtils.isNotEmpty(serialNumberWeak.getShopCode())) {
                            consTemp = consumeRepository.GetConsumeByShopCodeAndAmountAndTradeSerialNo(serialNumberWeak.getProjectId(), serialNumberWeak.getShopCode(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), serialNumberWeak.getTradeSerialNo());
                        }
                    }
                    resCons = consTemp;
                }
            }
            //增加同一用户在+-2分钟内判重检查
            if (resCons == null && userID != null && consBonusOrigin != null) {
                if (!serialNumberWeak.getShopId().equals(0L)) {
                    resCons = consumeRepository.GetConsumeByShopIdAndAmountAndConsBonusOriginAndUserId(serialNumberWeak.getProjectId(), serialNumberWeak.getShopId(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), consBonusOrigin, userID);
                }
                if (StringUtils.isNotEmpty(serialNumberWeak.getShopCode())) {
                    resCons = consumeRepository.GetConsumeByShopCodeAndAmountAndConsBonusOriginAndUserId(serialNumberWeak.getProjectId(), serialNumberWeak.getShopCode(), serialNumberWeak.getAmount(), serialNumberWeak.getTradeTime(), consBonusOrigin, userID);
                }
            }
        }
        return resCons;
    }

    /**
     * 消费积分
     *
     * @param request
     * @return
     */
    public BizResult<GetConsumeBonusREntity> GetConsumeBonus(GetConsumeBonusEntity request) {
        BizResult<GetConsumeBonusREntity> res = new BizResult<>();
        res.data = new GetConsumeBonusREntity();
        res.data.setProjectID(request.getProjectID());
        res.data.setShopID(request.getShopID());
        if (request.getProjectID().equals(0L) || request.getUserID().equals(0L) || StringUtils.isEmpty(request.getTradeID()) || request.getTradeTime() == null || (request.getShopID().equals(0L) && StringUtils.isEmpty(request.getShopCode()))) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        var project = projectRepository.selectById(request.getProjectID());
        if (project != null && project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            return new BizResult(BizCodeEnum.PROJECT_NOT_NORMAL.getCode(), BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
        }
        Shop shop = null;
        if (!request.getShopID().equals(0L)) {
            shop = shopRepository.getOne(request.getProjectID(), request.getShopID());
            if (shop == null || shop.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                return new BizResult(BizCodeEnum.SHOP_NOT_NORMAL.getCode(), BizCodeEnum.SHOP_NOT_NORMAL.getDesc());
            }
        }
        var user = userRepository.getUserById(request.getUserID());

        if (user == null || user.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            return new BizResult(BizCodeEnum.USER_NOT_NORMAL.getCode(), BizCodeEnum.USER_NOT_NORMAL.getDesc());
        }
        var member = memberRepository.getNormalMember(project.getGroupId(), project.getMemberPoolId(), request.getUserID());
        if (member == null) {
            return new BizResult(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }

        var consBonusHistory = ConsumeValidate(request.getProjectID(), request.getShopID(), request.getShopCode(), request.getAmount(), request.getTradeTime(), request.getDeviceID(), request.getTradeSerialNo());
        if (consBonusHistory != null) {
            res.data.setCreateTime(consBonusHistory.getCreateTime());

            if (consBonusHistory.getUserId().equals(request.getUserID())) {
                res.setBizCode(ConsumeCodeEnum.CONSUME_HAS_BONUS.getCode());
                res.setMsg(ConsumeCodeEnum.CONSUME_HAS_BONUS.getDesc());
                res.data.setBonus(consBonusHistory.getRealBonus());
                res.data.setTradeID(consBonusHistory.getTradeId());
                var bonus = bonusRepository.getBonus(project.getGroupId(), project.getBonusPoolId(), request.getUserID());
                if (bonus != null) {
                    res.data.setCurBonus(bonus.getBonus());
                    res.data.setTotalBonus(bonus.getTotalBonus());
                }
            } else {
                res.setBizCode(ConsumeCodeEnum.ConsumeHasBonusByOther.getCode());
                res.setMsg(ConsumeCodeEnum.ConsumeHasBonusByOther.getDesc());
            }

            return res;
        }

        // 获取消费时卡等级
        Long cardTypeId = gradeRecordBiz.getPreCardTypeId(member.getMemberPoolId(), member.getUserId(), request.getTradeTime());
        if (cardTypeId == null) {
            cardTypeId = member.getMemberCardConfigId();
        }
        res.data.setCardTypeId(cardTypeId);

        //积分计算
        var superTac = bonusTacticFactory.handlerFactory(request.getProjectID(), BonusActionEnum.getEnum(request.getBonusAction()), false, false);
        bonusTacticContext.initTacticSuper(superTac);
        BonusCenterEntity entity = new BonusCenterEntity();
        entity.setBonus(BigDecimal.ZERO);
        entity.setBonusAction(BonusActionEnum.COST);
        entity.setGroupID(project.getGroupId());
        entity.setMemberPoolID(project.getMemberPoolId());
        entity.setRefId(request.getTradeID());
        entity.setConsumeRefId(request.getRefId());
        entity.setUserID(request.getUserID());
        entity.setProjectID(request.getProjectID());
        entity.setBonusPoolID(project.getBonusPoolId());
        entity.setBusinessSourceData(request.getBusinessSourceData());
        entity.setBusinessSourceID(request.getBusinessSourceID());
        entity.setChannel1(request.getChannel1());
        entity.setChannel2(request.getChannel2());
        entity.setChannel3(request.getChannel3());
        entity.setCost(request.getAmount());
        entity.setCreator(request.getOpreateUserName());
        entity.setCreatorID(request.getOpreateUserID());
        entity.setDeviceID(request.getDeviceID());
        entity.setDicExternalSystemType(request.getDicExternalSystemType());
        entity.setOnlyCheck(false);
        entity.setOther(request.getOther());
        entity.setReason(request.getDesc());
        entity.setShopCode(request.getShopCode());
        entity.setShopID(request.getShopID());
        entity.setTradeSerialNo(request.getTradeSerialNo());
        entity.setRollBackRefID("");
        entity.setBonusTime(request.getTradeTime());
        entity.setConsBonusOrigin(request.getConsBonusOrigin());
        entity.setCardTypeId(cardTypeId);
        entity.setAppChannelId(request.getAppChannelId());
        entity.setAppChannelName(request.getAppChannelName());
        entity.setTradeNo(request.getTradeNo());
        entity.setTradeTime(request.getTradeTime());
        entity.setConsumePhotoList(request.getConsumePhotoList());
        entity.setConsumePay(request.getConsumePay());

        var response = bonusTacticContext.bonusTactic(entity);
        //if (response.getBizCode() == 1 || response.getBizCode() == BonusBizCodeEnum.ABOVE_LIMIT.getCode()) {
        if (response.getBizCode() == 1 || response.getBizCode() == RiskCodeEnum.RISK_REVIEW.getCode()) {
            res.setBizCode(response.getBizCode());
            res.setMsg(response.getMsg());

            res.data.setCurBonus(response.data.getBonus());
            res.data.setTotalBonus(response.data.getTotalBonus());
            res.data.setBonus(response.data.getGetBonus());
            res.data.setTradeID(request.getTradeID());
            res.data.setBasicConsumeBonus(response.data.getBasicConsumeBonus());
            //消费积分记录
            var model = new ConsBonusHistory();
            model.setMemberPoolId(member.getMemberPoolId());
            model.setUserId(request.getUserID());
            model.setAmount(request.getAmount());
            model.setRealAmount(request.getAmount());
            model.setBonus(res.data.getBonus());
            model.setRealBonus(res.data.getBonus());
            model.setBonusCalculateDetail(response.data.getBonusCalculateDetail());
            model.setDeviceId(request.getDeviceID());
            model.setProjectId(request.getProjectID());
            model.setGroupId(project.getGroupId());
            model.setBonusPoolId(project.getBonusPoolId());
            model.setCardNo(member.getCardNo());
            model.setMemberId(member.getId());
            model.setCardTypeId(cardTypeId);
            model.setMobile(user.getMobile());
            model.setTradeId(request.getTradeID());
            model.setTradeSerialNo(request.getTradeSerialNo());
            model.setTradeNo(request.getTradeNo());
            model.setTradeTime(request.getTradeTime());
            model.setCreaterId(request.getOpreateUserID());
            model.setCreater(request.getOpreateUserName());
            model.setUpdater(request.getOpreateUserName());
            model.setUpdaterId(request.getOpreateUserID());
            model.setCbgRemark(request.getDesc());
            model.setOther(request.getOther());
            model.setConsBonusOrigin(request.getConsBonusOrigin());
            model.setBusinessSourceId(request.getBusinessSourceID());
            model.setBusinessSourceData(request.getBusinessSourceData());
            model.setCreateTime(LocalDateTime.now());
            model.setUpdateTime(LocalDateTime.now());

            if (shop != null) {
                model.setShopId(request.getShopID());
                model.setShopName(shop.getName());
                model.setCommericalTypeId(shop.getCommercialTypeId());
                model.setCommericalTypeName(shop.getCommercialTypeName());
            }
            model.setShopCode(request.getShopCode());
//            var bonusConfig = bonusConfigRepository.GetBonusConfig(project.getBonusPoolId());
//            //(bonusConfigRepo.GetListAsync(x => x.SubGroupID == mall.SubGroupID)).FirstOrDefault();
//            if (bonusConfig != null && bonusConfig.getBonusLimitSetting() == 2) {
//                if (response.getBizCode() == BonusBizCodeEnum.ABOVE_LIMIT.getCode()) {
//                    model.setAuditStatus(AuditStatusEnum.UNAUDIT.getCode());
//                }
//            }
            if (response.getBizCode() == RiskCodeEnum.RISK_REVIEW.getCode()) {
                model.setAuditStatus(AuditStatusEnum.UNAUDIT.getCode());
            }

            consBonusHistoryRepo.insertOne(model);
            res.data.setCreateTime(model.getCreateTime());
            res.setMsg(response.getMsg());
            //消费积分发布订阅
            //TODO
            if (response.getBizCode() != BonusBizCodeEnum.ABOVE_LIMIT.getCode()) {
                //触发升降级
                var memberUpDeTask = new MemberUpdeTask();
                memberUpDeTask.setUserId(request.getUserID());
                memberUpDeTask.setGroupId(project.getGroupId());
                memberUpDeTask.setMemberPoolId(project.getMemberPoolId());
                memberUpDeTask.setProjectId(request.getProjectID());
                memberUpDeTask.setUpdeTaskType(UpDeTaskTypeEnum.NORMAL.getCode());
                memberUpDeTask.setOrderTime(LocalDateTime.now());
                // memberUpDeTask.setCalculateTime(LocalDateTime.now());
                memberUpDeTask.setCalculateTime(request.getTradeTime());
                memberUpDeTask.setBonusAction(BonusActionEnum.COST.getCode());
                memberUpDeTask.setRefid(model.getTradeId());
                memberUpDeTaskRepository.insert(memberUpDeTask);
            }
        } else {
            res.setBizCode(response.getBizCode());
            res.setMsg(response.getMsg());
        }
        return res;
    }

    /**
     * 判重验证
     *
     * @param projectID
     * @param shopID
     * @param shopCode
     * @param amount
     * @param tradeTime
     * @param deviceID
     * @param tradeSerialNo
     * @return
     */
    public ConsBonusHistory ConsumeValidate(Long projectID, Long shopID, String shopCode, BigDecimal amount, LocalDateTime tradeTime, String deviceID, String tradeSerialNo) {
        ConsBonusHistory resConsBonusHistory = consBonusHistoryRepo.GetByShopIdOrShopCodeAndAmountAndTradeTime(projectID, shopID, shopCode, amount, tradeTime, deviceID, tradeSerialNo);
        if (resConsBonusHistory != null) {
            if ((StringUtils.isNotEmpty(tradeSerialNo) && StringUtils.isNotEmpty(resConsBonusHistory.getTradeSerialNo()) && !resConsBonusHistory.getTradeSerialNo().equals(tradeSerialNo))
                    || (StringUtils.isNotEmpty(deviceID) && StringUtils.isNotEmpty(resConsBonusHistory.getDeviceId()) && !resConsBonusHistory.getDeviceId().equals(deviceID))) {
                return null;
            } else {
                return resConsBonusHistory;
            }
        }
        return null;
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean removeLimit(Long groupId, Long bonusPoolId, Long userId, Long activityRuleId, BigDecimal bonus, LocalDate time, BigDecimal myAdditionalBonus, int myStatCount) {
        if (myAdditionalBonus == null) {
            myAdditionalBonus = BigDecimal.ZERO;
        }
        ConsumeUserActivityPeriod consumeUserActivityPeriod = consumeUserActivityPeriodRepo.selectOneByQuery(groupId, bonusPoolId, userId, LimitNumTypeEnum.ACTIVITY_PERIOD.getCode(), null, activityRuleId);
        if (consumeUserActivityPeriod != null) {
            ConsumeUserActivityPeriod updateModel = new ConsumeUserActivityPeriod();
            updateModel.setId(consumeUserActivityPeriod.getId());
            updateModel.setStatBonus(consumeUserActivityPeriod.getStatBonus().subtract(bonus));
            updateModel.setUserAdditionalBonus(consumeUserActivityPeriod.getUserAdditionalBonus().subtract(myAdditionalBonus));
            updateModel.setStatCount(consumeUserActivityPeriod.getStatCount() - myStatCount);
            updateModel.setUpdateTime(LocalDateTime.now());
            consumeUserActivityPeriodRepo.updateById(updateModel);
        }

        if (time != null) {
            ConsumeUserActivityPeriod itemDay = consumeUserActivityPeriodRepo.selectOneByQuery(groupId, bonusPoolId, userId, LimitNumTypeEnum.ACTIVITY_PERIOD_DAY.getCode(), time, activityRuleId);
            if (itemDay != null) {
                ConsumeUserActivityPeriod updateModel = new ConsumeUserActivityPeriod();
                updateModel.setId(itemDay.getId());
                updateModel.setStatBonus(itemDay.getStatBonus().subtract(bonus));
                updateModel.setStatCount(itemDay.getStatCount() - myStatCount);
                updateModel.setUpdateTime(LocalDateTime.now());
                consumeUserActivityPeriodRepo.updateById(updateModel);
            }

            LocalDate monthTime = LocalDate.of(time.getYear(), time.getMonthValue(), 1);
            ConsumeUserActivityPeriod itemMonth = consumeUserActivityPeriodRepo.selectOneByQuery(groupId, bonusPoolId, userId, LimitNumTypeEnum.ACTIVITY_PERIOD_MONTH.getCode(), monthTime, activityRuleId);
            if (itemMonth != null) {
                ConsumeUserActivityPeriod updateModel = new ConsumeUserActivityPeriod();
                updateModel.setId(itemMonth.getId());
                updateModel.setStatBonus(itemMonth.getStatBonus().subtract(bonus));
                updateModel.setStatCount(itemMonth.getStatCount() - myStatCount);
                updateModel.setUpdateTime(LocalDateTime.now());
                consumeUserActivityPeriodRepo.updateById(updateModel);
            }

            LocalDate weekTime = dayOfWeekBeginTimeEndTime(time).get(0);
            ConsumeUserActivityPeriod itemWeek = consumeUserActivityPeriodRepo.selectOneByQuery(groupId, bonusPoolId, userId, LimitNumTypeEnum.ACTIVITY_PERIOD_WEEK.getCode(), weekTime, activityRuleId);
            if (itemWeek != null) {
                ConsumeUserActivityPeriod updateModel = new ConsumeUserActivityPeriod();
                updateModel.setId(itemWeek.getId());
                updateModel.setStatBonus(itemWeek.getStatBonus().subtract(bonus));
                updateModel.setStatCount(itemWeek.getStatCount() - myStatCount);
                updateModel.setUpdateTime(LocalDateTime.now());
                consumeUserActivityPeriodRepo.updateById(updateModel);
            }
        }

        return true;
    }

    private List<LocalDate> dayOfWeekBeginTimeEndTime(LocalDate time) {
        List<LocalDate> list = new ArrayList<>();

        LocalDate beginTime = LocalDate.of(time.getYear(), time.getMonthValue(), time.getDayOfMonth());
        LocalDate endTime = LocalDate.of(time.getYear(), time.getMonthValue(), time.getDayOfMonth());

        DayOfWeek dayOfWeek = time.getDayOfWeek();
        switch (dayOfWeek) {
            case SUNDAY:
                beginTime = beginTime.plusDays(-6);
                endTime = endTime.plusDays(1);
                break;
            case SATURDAY:
                beginTime = beginTime.plusDays(-5);
                endTime = endTime.plusDays(2);
                break;
            case FRIDAY:
                beginTime = beginTime.plusDays(-4);
                endTime = endTime.plusDays(3);
                break;
            case THURSDAY:
                beginTime = beginTime.plusDays(-3);
                endTime = endTime.plusDays(4);
                break;
            case WEDNESDAY:
                beginTime = beginTime.plusDays(-2);
                endTime = endTime.plusDays(5);
                break;
            case TUESDAY:
                beginTime = beginTime.plusDays(-1);
                endTime = endTime.plusDays(6);
                break;
            default:
                endTime = endTime.plusDays(7);
                break;
        }

        list.add(beginTime);
        list.add(endTime);

        return list;
    }

    /**
     * 获取消费活动积分的其他条件集合
     *
     * @param request
     * @return
     */
    public BizResult<List<ConsumeActivityBonusOtherConditionDTO>> getConsumeActivityBonusOtherCondition(ConsumeActivityBonusOtherConditionRequest request) {
        var res = new BizResult<List<ConsumeActivityBonusOtherConditionDTO>>();
        res.data = new ArrayList<>();

        // 参数判断，其中shopId和shopCode不能同时都没有值
        if (request == null || request.getProjectId() == null || request.getProjectId() <= 0
                || (request.getShopId() == null || request.getShopId() <= 0) && StringUtils.isEmpty(request.getShopCode())
                || request.getAmount() == null || request.getAmount().compareTo(BigDecimal.ZERO) <= 0
                || request.getUserId() == null || request.getUserId() <= 0) {
            res.bizCode = BizCodeEnum.PARAMS_ERROR.getCode();
            res.msg = BizCodeEnum.PARAMS_ERROR.getDesc();
            return res;
        }

        var project = projectRepository.getMallById(request.getProjectId());
        if (project == null || project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            res.bizCode = BizCodeEnum.PROJECT_NOT_NORMAL.getCode();
            res.msg = BizCodeEnum.PROJECT_NOT_NORMAL.getDesc();
            return res;
        }


        var member = memberRepository.getNormalMember(project.getGroupId(), project.getMemberPoolId(), request.getUserId());
        if (member == null) {
            res.bizCode = MemberCodeEnum.MEMBER_NOT_EXIST.getCode();
            res.msg = MemberCodeEnum.MEMBER_NOT_EXIST.getDesc();
            return res;
        }

        if (member.getMemberCardConfigId() == null || member.getMemberCardConfigId() == 0) {
            return res;
        }

        // request.ShopCode和request.ShopID判断赋值
        // 判重需要
        Shop shop = null;
        if (request.getShopId() != 0) {
            shop = shopRepository.getOne(request.getProjectId(), request.getShopId());
            if (shop == null) {
                res.bizCode = BizCodeEnum.SHOP_NOT_NORMAL.getCode();
                res.msg = BizCodeEnum.SHOP_NOT_NORMAL.getDesc();
                return res;
            }

            request.setShopCode(shop.getShopCode());
        } else if (!StringUtils.isEmpty(request.getShopCode())) {
            shop = shopRepository.GetOneByCode(request.getProjectId(), request.getShopCode());
            if (shop == null) {
                res.bizCode = BizCodeEnum.SHOP_NOT_NORMAL.getCode();
                res.msg = BizCodeEnum.SHOP_NOT_NORMAL.getDesc();
                return res;
            }

            request.setShopId(shop.getId());
        }

        // 获取用户信息
        var userinfo = userInfoRepository.getByUserId(request.getUserId());

        // 消费积分规则匹配
        var firstBonus = consumeTac.getRuleBonus(project.getGroupId(), project.getId(), project.getMemberPoolId(),
                request.getShopId(), request.getAmount(), request.getUserId(), request.getTradeTime(), project.getBonusPoolId(),member);

        if (firstBonus.getmBonusRuleID() != null && firstBonus.getmBonusRuleID() != 0) {
            var bonusActivityRuleList = bonusActivityRuleRepository.getListByCardTypeID(request.getProjectId(), request.getTradeTime());
            // 筛选出与会员的卡等级相关的消费积分规则
            bonusActivityRuleList = bonusActivityRuleList.stream().filter(t -> t.getMccIdList().contains(member.getMemberCardConfigId())).collect(Collectors.toList());

            if (bonusActivityRuleList == null || CollectionUtils.isEmpty(bonusActivityRuleList)) {
                return res;
            }

            // 获取业态
            var category = categoryRepository.getOne(request.getProjectId(), shop.getCommercialTypeId(), 1);

            for (var bonusActivityRule : bonusActivityRuleList) {
                // 规则匹配
                // 1.参与时间判断
                var isBonusActivityJoinTime = consumeTac.isBonusActivityJoinTime(bonusActivityRule, request.getTradeTime());
                if (!isBonusActivityJoinTime) continue;

                // 2.会员属性判断
                var isMemberAttribute = consumeTac.isMemberAttribute(bonusActivityRule, request.getTradeTime(), userinfo);
                if (!isMemberAttribute) continue;

                // 3.限制次数判断
                var isConsumeUserActivityLimit = consumeTac.isConsumeUserActivityLimit(bonusActivityRule, request.getProjectId(), request.getUserId(), request.getTradeTime());
                if (!isConsumeUserActivityLimit) continue;


                // 商户判断,业态，商场判断
                // 1.商户判断
                var isShop = consumeTac.isShop(bonusActivityRule, request.getShopId());
                if (isShop.contains()) {
                    addComsmeActivityBonusOtherConditionResponse(bonusActivityRule, res);
                    continue;
                }

                // 2.业态判断
                var isMallCategory = consumeTac.isCategory(bonusActivityRule, category);
                if (isMallCategory.contains()) {
                    addComsmeActivityBonusOtherConditionResponse(bonusActivityRule, res);
                    continue;
                }

                // 3.商场判断
                if (bonusActivityRule.getMultiple() != null && bonusActivityRule.getMultiple().compareTo(BigDecimal.ZERO) > 0) {
                    addComsmeActivityBonusOtherConditionResponse(bonusActivityRule, res);
                    continue;
                }

            }

        }

        if (!CollectionUtils.isEmpty(res.data)) {
            for (var comsmeActivityBonusOtherConditionResponse : res.data) {
                var distinctExternalTag = comsmeActivityBonusOtherConditionResponse.getExternalTag().stream().distinct().collect(Collectors.toList());
                comsmeActivityBonusOtherConditionResponse.setExternalTag(distinctExternalTag);
            }
        }
        return res;
    }

    private void addComsmeActivityBonusOtherConditionResponse(BonusActivityRule bonusActivityRule, BizResult<List<ConsumeActivityBonusOtherConditionDTO>> res) {
        if (CollectionUtils.isEmpty(bonusActivityRule.getExternalSystemList())) {
            return;
        }

        for (var externalSystem : bonusActivityRule.getExternalSystemList()) {
            if (res.data.stream().anyMatch(t -> t.getExternalSystemType() == externalSystem.getExternalSystemType())) {
                var dto = res.data.stream().filter(t -> t.getExternalSystemType() == externalSystem.getExternalSystemType()).findFirst().orElse(null);
                if (dto != null) {
                    dto.getExternalTag().addAll(externalSystem.getExternalTag());
                }
            } else {
                var dto = new ConsumeActivityBonusOtherConditionDTO();
                dto.setExternalSystemType(externalSystem.getExternalSystemType());
                dto.setExternalTag(externalSystem.getExternalTag());

                res.data.add(dto);
            }
        }
    }

}
