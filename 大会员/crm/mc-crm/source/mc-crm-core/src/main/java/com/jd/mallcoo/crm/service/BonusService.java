package com.jd.mallcoo.crm.service;

import cn.hutool.core.lang.Tuple;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.business.ConsumeBiz;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticContext;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticFactory;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticSuper;
import com.jd.mallcoo.crm.business.bonus.center.tactic.BasicTac;
import com.jd.mallcoo.crm.business.ladder.center.GradeRecordBiz;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.BonusBizCodeEnum;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.sequence.AutoIncrementBiz;
import com.jd.mallcoo.crm.common.utils.DateUtil;
import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.request.consume.ConsumeRequest;
import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.domain.*;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.objmapping.ConsumeSkuMapping;
import com.jd.mallcoo.crm.objmapping.MemberMapping;
import com.jd.mallcoo.crm.openapi.contract.MaxAuditBonusRequest;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.pojo.json.BonusActivityRuleInfo;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.annotation.Nullable;
import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.text.MessageFormat;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class BonusService {

    //region 注入
    @Autowired
    private MemberRepository memberRepository;
    @Autowired
    private BonusRepository bonusRepository;
    @Autowired
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Autowired
    private ConsBonusHistoryRepository consBonusHistoryRepository;
    @Autowired
    private ConsumeRepository consumeRepository;
    @Autowired
    private ConsumeSkuRepository consumeSkuRepository;

    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private UserRepository userRepository;
    @Autowired
    private ProjectExpireBonusRepository projectExpireBonusRepository;
    @Autowired
    private ActiveProduceBonusRepository activeProduceBonusRepository;
    @Autowired
    private BusinessPoolRepository businessPoolRepository;
    @Autowired
    private BonusTacticFactory bonusTacticFactory;
    @Autowired
    private BonusTacticContext bonusTacticContext;
    @Autowired
    private MemberUpDeTaskRepository memberUpDeTaskRepository;
    @Autowired
    private BonusConfigRepository bonusConfigRepository;
    @Autowired
    private MemberPreDeTaskRepository memberPreDeTaskRepository;
    @Value("${crm.riskbonusaudit.url}")
    private String crmRiskBonusAuditUrl;
    @Resource
    private AutoIncrementBiz autoIncrementBiz;
    @Resource
    private BonusClearRuleRepository bonusClearRuleRepository;
    @Resource
    private MemberPoolConfigRepository memberPoolConfigRepository;
    @Resource
    private ConsumeBiz consumeBiz;
    @Resource
    private MessageKeeperContext messageKeeperContext;
    @Resource
    private BasicTac basicTac;
    @Resource
    private GradeRecordBiz gradeRecordBiz;
    @Resource
    private ShopRepository shopRepository;
    @Autowired
    private ConsumeService consumeService;
    //endregion

    /**
     * 修改积分
     *
     * @param request
     * @return
     */
    public BizResult<ModifyMemberBonusDTO> ModifyMemberBonus(ModifyMemberBonusRequest request) {
        BizResult<ModifyMemberBonusDTO> res;
        if (request.getProjectId().equals(0L) || request.getUserId().equals(0L) || StringUtils.isEmpty(request.getRefID())) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        Long groupID = 0L;
        Long bonusPoolID = 0L;
        Long memerPoolID = 0L;
        if (request.getProjectId() != 0L) {
            var project = projectRepository.selectById(request.getProjectId());
            if (project == null || project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                return new BizResult(BizCodeEnum.PROJECT_NOT_NORMAL.getCode(), BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
            }
            bonusPoolID = project.getBonusPoolId();
            memerPoolID = project.getMemberPoolId();
            groupID = project.getGroupId();
        } else if (request.getBonusPoolId() != 0L) {
            var bonusPool = businessPoolRepository.SelectOne(request.getBonusPoolId());
            if (bonusPool == null || bonusPool.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                return new BizResult(BizCodeEnum.BUSINESS_POOL_NOT_EXIST.getCode(), BizCodeEnum.BUSINESS_POOL_NOT_EXIST.getDesc());
            }
            bonusPoolID = bonusPool.getId();
            //memerPoolID=project.getMemberPoolId();
            groupID = bonusPool.getGroupId();
        }
        User user = null;
        if (request.getUserId() != 0L) {
            user = userRepository.selectNormalUserByGroupIdAndUserID(groupID, request.getUserId());
        }
        if (user == null) {
            return new BizResult(BizCodeEnum.USER_NOT_NORMAL.getCode(), BizCodeEnum.USER_NOT_NORMAL.getDesc());
        }

        Member member = memberRepository.selectByMemberPoolIdAndUserId(memerPoolID, user.getId());
        if (member == null) {
            return new BizResult(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }

        // 获取消费时卡等级
        Long cardTypeId = gradeRecordBiz.getPreCardTypeId(member.getMemberPoolId(), member.getUserId(), request.getBonusTime());
        if (cardTypeId == null) {
            cardTypeId = member.getMemberCardConfigId();
        }

        var superTac = bonusTacticFactory.handlerFactory(request.getProjectId(), BonusActionEnum.getEnum(request.getBonusAction()), request.getOnlyCheck(), false);
        bonusTacticContext.initTacticSuper(superTac);
        BonusCenterEntity entity = new BonusCenterEntity();
        entity.setBonus(request.getBonus());
        entity.setBonusAction(BonusActionEnum.getEnum(request.getBonusAction()));
        entity.setGroupID(groupID);
        entity.setMemberPoolID(memerPoolID);
        entity.setRefId(request.getRefID());
        entity.setUserID(request.getUserId());
        entity.setProjectID(request.getProjectId());
        entity.setBonusPoolID(bonusPoolID);
        entity.setBusinessSourceData(request.getBusinessSourceData());
        entity.setBusinessSourceID(request.getBusinessSourceID());
        entity.setChannel1(request.getChannel1());
        entity.setChannel2(request.getChannel2());
        entity.setChannel3(request.getChannel3());
        entity.setCost(BigDecimal.ZERO);
        entity.setCreator(request.getCreator());
        entity.setCreatorID(request.getCreatorID());
        entity.setDeviceID("");
        entity.setDicExternalSystemType(null);
        entity.setOnlyCheck(request.getOnlyCheck());
        entity.setOther(request.getOther());
        entity.setReason(request.getReason());
        entity.setShopCode("");
        entity.setShopID(0L);
        entity.setTradeSerialNo("");
        entity.setRollBackRefID("");
        entity.setCardTypeId(cardTypeId);
        entity.setBonusClearTime(request.getBonusClearTime());
        if (request.getBonusTime() == null) {
            request.setBonusTime(LocalDateTime.now());
        }
        entity.setBonusTime(request.getBonusTime());

        res = bonusTacticContext.bonusTactic(entity);
        if (res.bizCode == BonusBizCodeEnum.NOT_GOON.getCode()) {
            return res;
        }
        //region 触发升降级
//        if (res.getBizCode() == BizCodeEnum.SUCCESS.getCode() && res.data.getBonus().compareTo(BigDecimal.ZERO) == 1 || request.getBonusAction() != BonusActionEnum.COST.getCode()) {
//            var memberUpDeTask = new MemberUpdeTask();
//            memberUpDeTask.setGroupId(groupID);
//            memberUpDeTask.setMemberPoolId(memerPoolID);
//            memberUpDeTask.setProjectId(request.getProjectId());
//            memberUpDeTask.setUserId(request.getUserId());
//            memberUpDeTask.setUpdeTaskType(UpDeTaskTypeEnum.NORMAL.getCode());
//            memberUpDeTask.setOrderTime(LocalDateTime.now());
//            memberUpDeTask.setCalculateTime(LocalDateTime.now());
//            memberUpDeTaskRepository.insert(memberUpDeTask);
//        }
        //

        return res;
    }

    /**
     * 获取用户到期的积分
     *
     * @param request
     * @return
     */
    public BizResult<UserExpiredBounsDTO> GetUserExpiredBouns(UserExpiredBounsRequest request) {
        BizResult<UserExpiredBounsDTO> result = new BizResult<>();
        result.data = new UserExpiredBounsDTO();
        //接口参数验证
        if (request == null || request.getProjectId() == 0 || request.getUserId() == 0) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        Project project = projectRepository.selectById(request.getProjectId());
        if (project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            return new BizResult(BizCodeEnum.PROJECT_NOT_NORMAL.getCode(), BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
        }
        // 获取会员
        Member member = memberRepository.getNormalMember(project.getGroupId(), project.getMemberPoolId(), request.getUserId());
        if (member == null) {
            return new BizResult(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }
        List<ProjectExpireBonus> projectExpireBonusList = null;
        ProjectExpireBonus projectExpireBonus = projectExpireBonusRepository.getOneByPoolIdAndUserIdOrderByExpirTime(project.getBonusPoolId(), member.getUserId());
        LocalDateTime myExpireTime = null;
        if (projectExpireBonus != null) {
            myExpireTime = projectExpireBonus.getExpireTime();
            projectExpireBonusList = projectExpireBonusRepository.getListByPoolIdAndUserIdOrderByExpirTime(project.getBonusPoolId(), member.getUserId(), myExpireTime);
        }
        List<ActiveProduceBonus> activeProduceBonusList = null;
        var activeProduceBonus = activeProduceBonusRepository.getOneByPoolIdAndUserIdOrderByExpirTime(project.getBonusPoolId(), member.getUserId());
        LocalDateTime myActiveExpireTime = null;
        if (activeProduceBonus != null) {
            myActiveExpireTime = activeProduceBonus.getExpireTime();
            activeProduceBonusList = activeProduceBonusRepository.getListByPoolIdAndUserIdOrderByExpirTime(project.getBonusPoolId(), member.getUserId(), myActiveExpireTime);
        }
        var userClearStatisticsList = projectExpireBonusRepository.queryUserClearStatistics(project.getBonusPoolId(), member.getUserId());
        List<UserExpiredBounsDetilDTO> listUserExpiredBounsDetilDTO = new ArrayList<>();
        if (!CollectionUtils.isEmpty(userClearStatisticsList)) {
            for (var myitem : userClearStatisticsList) {
                UserExpiredBounsDetilDTO myUserExpiredBounsDetilDTO = new UserExpiredBounsDetilDTO();
                myUserExpiredBounsDetilDTO.setBonus(myitem.getClearBonus());
                myUserExpiredBounsDetilDTO.setClearTime(DateUtil.localDateTime2Date(myitem.getExpireTime()));
                listUserExpiredBounsDetilDTO.add(myUserExpiredBounsDetilDTO);
            }
        }
        result.data.setExpiredBounsDetails(listUserExpiredBounsDetilDTO);

        if (myExpireTime != null && myActiveExpireTime != null) {
            if (myExpireTime.isEqual(myActiveExpireTime)) {
                BigDecimal projectExpireBonusSum = projectExpireBonusList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                BigDecimal activeProduceBonusSum = activeProduceBonusList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                result.data.setBonus(projectExpireBonusSum.add(activeProduceBonusSum));
                result.data.setClearTime(DateUtil.localDateTime2Date(myExpireTime));
                return result;

            } else if (myExpireTime.isBefore(myActiveExpireTime)) {
                BigDecimal projectExpireBonusSum = projectExpireBonusList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                result.data.setBonus(projectExpireBonusSum);
                result.data.setClearTime(DateUtil.localDateTime2Date(myExpireTime));
                return result;
            } else {
                BigDecimal activeProduceBonusSum = activeProduceBonusList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                result.data.setBonus(activeProduceBonusSum);
                result.data.setClearTime(DateUtil.localDateTime2Date(myActiveExpireTime));
                return result;
            }
        }
        if (myExpireTime != null) {
            BigDecimal projectExpireBonusSum = projectExpireBonusList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
            result.data.setBonus(projectExpireBonusSum);
            result.data.setClearTime(DateUtil.localDateTime2Date(myExpireTime));
            return result;
        }
        if (myActiveExpireTime != null) {
            BigDecimal activeProduceBonusSum = activeProduceBonusList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
            result.data.setBonus(activeProduceBonusSum);
            result.data.setClearTime(DateUtil.localDateTime2Date(myActiveExpireTime));
            return result;
        }
        return result;
    }

    //region crm增加积分清零计划查询接口

    /**
     * crm增加积分清零计划查询接口
     *
     * @param request
     * @return
     */
    public BizResult<List<UserExpiredBasicsActivityBounsDTO>> GetUserExpiredBasicsActivityBouns(UserExpiredBasicsActivityBounsRequest request) {
        BizResult<List<UserExpiredBasicsActivityBounsDTO>> result = new BizResult<>();
        result.setData(new ArrayList<>());

        //接口参数验证
        if (request == null || request.getProjectId() == 0 || request.getUserId() == 0) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        if (request.getClearPlanType() != null) {
            if (request.getClearPlanType() < 0 || request.getClearPlanType() > 2) {
                return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
            }
        }

        Project project = projectRepository.selectById(request.getProjectId());
        if (project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            return new BizResult(BizCodeEnum.PROJECT_NOT_NORMAL.getCode(), BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
        }
        // 获取会员
        Member member = memberRepository.getNormalMember(project.getGroupId(), project.getMemberPoolId(), request.getUserId());
        if (member == null) {
            return new BizResult(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }

        List<UserClearTypeStatistics> userClearStatisticsList = projectExpireBonusRepository.queryUserClearTypeStatistics(project.getBonusPoolId(), member.getUserId(), request.getClearPlanType(), request.getClearTime());

        List<UserExpiredBasicsActivityBounsDTO> resList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(userClearStatisticsList)) {
            for (UserClearTypeStatistics item : userClearStatisticsList) {
                UserExpiredBasicsActivityBounsDTO resDto = new UserExpiredBasicsActivityBounsDTO();
                resDto.setBonus(item.getClearBonus());
                resDto.setClearPlanType(item.getClearPlanType());
                resDto.setClearTime(DateUtil.localDateTime2Date(item.getExpireTime()));
                resList.add(resDto);
            }
        }
        result.setData(resList);
        return result;
    }

    //endregion

    /**
     * 查询用户积分列表
     *
     * @param request
     * @return
     */
    public BizResult<BonusHistoryListDTO> GetBonusHistoryList(GetBonusHistoryListRequest request) {
        BizResult<BonusHistoryListDTO> result = new BizResult<>();
        //region 接口参数验证
        if (request.getProjectId() == 0 || (request.getUserId() == 0 && StringUtils.isNoneBlank(request.getMobile()))) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        //endregion
        Project project = projectRepository.selectById(request.getProjectId());
        if (project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            return new BizResult(BizCodeEnum.PROJECT_NOT_NORMAL.getCode(), BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
        }
        //region 获取用户
        User user = null;
        if (request.getUserId() != 0) {

            user = userRepository.selectNormalUserByGroupIdAndUserID(project.getGroupId(), request.getUserId());
        } else if (!StringUtils.isNoneBlank(request.getMobile())) {

            user = userRepository.selectNormalUserByGroupIdAndMobile(project.getGroupId(), request.getMobile());
        }
        if (user == null) {

            return new BizResult(BizCodeEnum.USER_NOT_NORMAL.getCode(), BizCodeEnum.USER_NOT_NORMAL.getDesc());
        }
        //endregion

        //region 获取业务池
        //BusinessPool memberBusinessPool = businesspoolmapper.selectById(project.getMemberPoolId());
        //BusinessPool bonusBusinessPool = businesspoolmapper.selectById(project.getBonusPoolId());


        //endregion

        //region 获取会员
        Member member = memberRepository.getNormalMember(project.getGroupId(), project.getMemberPoolId(), user.getId());
        if (member == null) {
            return new BizResult(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }
        //endregion

        //region获取积分
        Bonus bonus = bonusRepository.getBonus(project.getGroupId(), project.getBonusPoolId(), user.getId());
        if (bonus == null) {
            return new BizResult(BonusBizCodeEnum.Bonus_NOT_NORMAL.getCode(), BonusBizCodeEnum.Bonus_NOT_NORMAL.getDesc());
        }
        //endregion

        //region 获取剩余活动积分
        var activeProduceBonus = activeProduceBonusRepository.getBonusPoolIdMemberIdList(project.getBonusPoolId(), member.getUserId());

        //endregion

        result.setData(new BonusHistoryListDTO());
        result.data.setBonusHistoryList(new ArrayList<>());
        result.data.bonus = bonus.getBonus();
        result.data.activeBonus = BigDecimal.ZERO;
        if (activeProduceBonus != null && activeProduceBonus.size() > 0) {
            result.data.activeBonus = activeProduceBonus.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
        }

        IPage<BonusHistoryUser> bonusHistoryUserIPage = bonusHistoryUserRepository.selectBonusHistoryList(
                project.getBonusPoolId(), user.getId(), request.getBonusTimeStart(), request.getBonusTimeEnd(), request.getAuditStatus(), request.getPageIndex(), request.getPageSize());
        List<BonusHistoryUser> bonuslist = bonusHistoryUserIPage.getRecords();
        if (!CollectionUtils.isEmpty(bonuslist)) {
            List<ConsBonusHistory> consBonusHistoryList = new ArrayList<>();
            List<Consume> consumeList = new ArrayList<>();
            List<ConsumeSku> consumeSkus = new ArrayList<>();
            List<Long> projectIdList = bonuslist.stream().map(t -> t.getProjectId()).distinct().collect(Collectors.toList());
            for (var mid : projectIdList) {
                var consumerefidlist = bonuslist.stream().filter(t -> t.getBonusAction() == BonusActionEnum.COST.getCode() && t.getProjectId() == mid.longValue()).map(t -> t.getRefid()).collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(consumerefidlist)) {
                    //consBonusHistoryMapper.selectList()
                    var clist = consBonusHistoryRepository.getListByTradeIds(mid, consumerefidlist);
                    if (!CollectionUtils.isEmpty(clist)) {
                        consBonusHistoryList.addAll(clist);
                    }
                    var cSkuList = consumeSkuRepository.getListByTradeIDs(mid, consumerefidlist);
                    if (!CollectionUtils.isEmpty(cSkuList)) {
                        consumeSkus.addAll(cSkuList);
                    }
                    var cslist = consumeRepository.getListByTradeIDs(mid, consumerefidlist);
                    if (!CollectionUtils.isEmpty(cslist)) {
                        consumeList.addAll(cslist);
                    }
                }
            }
            var projectlist = projectRepository.getMallListByIds(projectIdList);
            for (var bhu : bonuslist) {
                ConsBonusHistory consbonush = null;
                if (!consBonusHistoryList.isEmpty() && bhu.getBonusAction() == BonusActionEnum.COST.getCode()) {
                    consbonush = consBonusHistoryList.stream().filter(t -> t.getTradeId().equals(bhu.getRefid())).findFirst().orElse(null);
                }
                String myDesc = bhu.getBhuDesc();
                if (bhu.getAuditStatus() == AuditStatusEnum.CLOSED.getCode()) {
                    myDesc += "-积分超上限增加失败";
                } else if (bhu.getAuditStatus() == AuditStatusEnum.UNAUDIT.getCode()) {
                    myDesc += "-积分超上限待审核";
                }
                Consume myConsume = null;
                if (!CollectionUtils.isEmpty(consumeList)) {
                    myConsume = consumeList.stream().filter(t -> t.getTradeId().equals(bhu.getRefid())).findFirst().orElse(null);
                }

                var myconsumeSkuList = consumeSkus.stream().filter(t -> t.getTradeId().equals(bhu.getRefid())).collect(Collectors.toList());
                var proObj = bhu.getProjectId() == 0 ? null : projectlist.stream().filter(f -> f.getId().longValue() == bhu.getProjectId()).findFirst().orElse(null);

                var bht = new BonusHistoryDTO();
                bht.setBonusTime(bhu.getBonusTime());
                bht.setBonus(bhu.getBonus());
                bht.setBonusType(BonusActionEnum.getEnum(bhu.getBonusAction()).getDesc());
                bht.setDesc(myDesc);
                bht.setBonusHistoryID(bhu.getId().toString());
                bht.setProjectID(proObj == null ? 0 : proObj.getId());
                bht.setProjectName(proObj == null ? "" : proObj.getPjName());
                bht.setTransactionNo(myConsume == null ? "" : myConsume.getTradeSerialNo());
                bht.setTradeTime(consbonush == null ? null : DateUtil.localDateTime2Date(consbonush.getTradeTime()));
                bht.setShopName(consbonush == null ? "" : consbonush.getShopName());
                bht.setAmount(consbonush == null ? new BigDecimal(0) : consbonush.getAmount());
                bht.setPromotionAmount(myConsume == null ? new BigDecimal(0) : myConsume.getPromotionAmount());
                bht.setTotalAmount(myConsume == null ? new BigDecimal(0) : myConsume.getTotalAmount());
                bht.setConsumeSku(ConsumeSkuMapping.INSTANCE.toDTO(myconsumeSkuList));

                //对于因为数据配平而产生的描述为‘系统升级’的积分记录，对外不予展示
                if (bht.getDesc().equals("系统升级")) {
                    continue;
                }
                result.data.bonusHistoryList.add(bht);
            }
        }
        //result.set
        return result;
    }

    /**
     * 积分超上限接口查询
     *
     * @param request
     * @return
     */
    public BizResult<BonusLimitDTO> GetBonusLimit(BonusLimitRequest request) {
        BizResult<BonusLimitDTO> result = new BizResult<>();
        //#region 接口参数验证
        if (request == null || request.getProjectId() == 0) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        //#endregion
        var project = projectRepository.selectById(request.getProjectId());
        if (project == null || project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            return new BizResult(BizCodeEnum.PROJECT_NOT_NORMAL.getCode(), BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
        }
        result.setData(new BonusLimitDTO());
        if (StringUtils.isNoneBlank(crmRiskBonusAuditUrl)) {
            String url = MessageFormat.format(crmRiskBonusAuditUrl, project.getId());
            result.data.setRedirectUrl(url);
        }
        int bonusLimitSetting = 0;
        var bonusConfigList = bonusConfigRepository.GetBonusConfigList(project.getBonusPoolId());
        if (!CollectionUtils.isEmpty(bonusConfigList)) {
            bonusLimitSetting = bonusConfigList.get(0).getBonusLimitSetting();
        }
        result.data.setBonusLimitSetting(bonusLimitSetting);
        //产品要求注释该段代码
//        if (bonusLimitSetting == 0) {
//            result.data.setBonusLimitCount(0);
//            return result;
//        }

        var count = bonusHistoryUserRepository.getUnauditCount(project.getBonusPoolId(), project.getId(), BizStatusEnum.NORMAL, AuditStatusEnum.UNAUDIT);
        result.data.setBonusLimitCount(count);
        return result;
    }

    /**
     * 积分回滚
     *
     * @param request
     * @return
     */
    public BizResult<BonusRollBackDTO> BonusRollBack(BonusRollBackRequest request) {
        BizResult<BonusRollBackDTO> result = new BizResult<BonusRollBackDTO>();
        //#region 接口参数验证
        if (request.getProjectID() == 0 || request.getUserID() == 0 || StringUtils.isEmpty(request.getRefID()) || StringUtils.isEmpty(request.getRollBackRefID())) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        //#endregion

        //region参数判断
        Long groupID = Long.valueOf(0);
        Long bonusPoolID = Long.valueOf(0);
        Long memerPoolID = Long.valueOf(0);
        if (request.getProjectID() != 0) {
            var project = projectRepository.selectById(request.getProjectID());
            if (project == null || project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                return new BizResult(BizCodeEnum.PROJECT_NOT_NORMAL.getCode(), BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
            }
            bonusPoolID = project.getBonusPoolId();
            memerPoolID = project.getMemberPoolId();
            groupID = project.getGroupId();
        }

        User user = null;
        if (request.getUserID() != 0) {
            user = userRepository.selectNormalUserByGroupIdAndUserID(groupID, request.getUserID());
        }
        if (user == null) {
            return new BizResult(BizCodeEnum.USER_NOT_NORMAL.getCode(), BizCodeEnum.USER_NOT_NORMAL.getDesc());
        }
        var member = memberRepository.getNormalMember(groupID, memerPoolID, request.getUserID());
        //endregion

        var superTac = bonusTacticFactory.handlerFactory(request.getProjectID(), BonusActionEnum.getEnum(request.getBonusAction()), false, true);
        bonusTacticContext.initTacticSuper(superTac);
        BonusCenterEntity entity = new BonusCenterEntity();
        entity.setBonus(request.getBonus());
        entity.setBonusAction(BonusActionEnum.getEnum(request.getBonusAction()));
        entity.setGroupID(groupID);
        entity.setMemberPoolID(memerPoolID);
        entity.setRefId(request.getRollBackRefID());
        entity.setUserID(request.getUserID());
        entity.setProjectID(request.getProjectID());
        entity.setBonusPoolID(bonusPoolID);
        entity.setBusinessSourceData(request.getBusinessSourceData());
        entity.setBusinessSourceID(request.getBusinessSourceID());
        entity.setChannel1(request.getChannel1());
        entity.setChannel2(request.getChannel2());
        entity.setChannel3(request.getChannel3());
        entity.setCost(BigDecimal.ZERO);
        entity.setCreator("");
        entity.setCreatorID(Long.valueOf(0));
        entity.setDeviceID("");
        entity.setDicExternalSystemType(null);
        entity.setOnlyCheck(false);
        entity.setOther("");
        entity.setReason(request.getReason());
        entity.setShopCode("");
        entity.setShopID(Long.valueOf(0));
        entity.setTradeSerialNo("");
        entity.setRollBackRefID(request.getRefID());
        entity.setCardTypeId(member.getMemberCardConfigId());

        var res = bonusTacticContext.bonusTactic(entity);
        result.bizCode = res.bizCode;
        result.msg = res.msg;
        result.setData(new BonusRollBackDTO());
        result.data.setBonus(res.data != null ? res.data.bonus : BigDecimal.ZERO);
        result.data.setCardNO(member != null ? member.getCardNo() : "");
        result.data.setMobile(member != null ? member.getMobile() : "");
        result.data.setGetBonus(res.data != null ? res.data.getBonus : BigDecimal.ZERO);
        result.data.setCardTypeId(entity.getCardTypeId());

        return result;
    }

    /**
     * 异常积分审核
     *
     * @param request
     * @return
     */
    //@Transactional(rollbackFor = Exception.class)
    public BizResult auditBonus(AuditBonusRequest request) {
        BonusHistoryUser bonusHistoryUser = bonusHistoryUserRepository.getById(request.getBonusHistoryUserId());
        if (bonusHistoryUser == null || !bonusHistoryUser.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            throw new BizException(MpBizCodeEnum.BONUS_HISTORY_USER_NOT_EXISTS);
        }

        String refId = getRefId(bonusHistoryUser);

        if (isEndAuditStatus(bonusHistoryUser)) {
            throw new BizException(MpBizCodeEnum.BONUS_HISTORY_USER_IS_FINISHED);
        }

        Long incId = autoIncrementBiz.getBonusHistoryAuditIndex(bonusHistoryUser.getBonusPoolId());//.getMaxIdFromDB("BonusHistoryUser", "AuditIndex", , IdTypeEnum.PROJECT);

        Member member = memberRepository.getById(bonusHistoryUser.getMemberId());
        if (member == null || member.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.MEMBER_NOT_EXISTS);
        }

        Bonus originBonus = bonusRepository.selectBonusByUserIdBonusPoolId(member.getGroupId(), bonusHistoryUser.getBonusPoolId(), member.getUserId());
        BigDecimal curBonus = new BigDecimal('0');
        /// 审核通过
        if (request.getAuditStatus().equals(AuditStatusEnum.VERIFIED.getCode())) {
            BigDecimal updatedBonus = request.getHandle() ? request.getBonus() : bonusHistoryUser.getBonus();
            //BigDecimal limiteChange = updatedBonus.subtract(bonusHistoryUser.getBonus());
            List<BonusActivityRuleInfo> ruleInfoList = bonusHistoryUser.getBonusActivityRuleInfoList();
            if (request.getHandle() && !CollectionUtils.isEmpty(ruleInfoList)) {

                // 按清零时间排序计算myMBonusActivityRule2InfoList
                LocalDateTime now = LocalDateTime.now();
                // 查询积分清零规则
                List<BonusClearRuleWrapper> bonusClearRules = bonusClearRuleRepository.selectListBybusinessPoolId(bonusHistoryUser.getGroupId(), bonusHistoryUser.getProjectId(), bonusHistoryUser.getBonusPoolId());
                if (!CollectionUtils.isEmpty(bonusClearRules)) {
                    bonusClearRules = bonusClearRules.stream().filter((t -> !t.getClearEndTime().isBefore(now))).sorted(Comparator.comparing(BonusClearRuleWrapper::getClearTime)).collect(Collectors.toList());
                }

                List<BonusActivityRuleInfo> newRuleInfos = new ArrayList<>();
                for (BonusActivityRuleInfo item : ruleInfoList) {
                    BonusActivityRuleInfo info = new BonusActivityRuleInfo();
                    info.setMultiple(item.getMultiple());
                    info.setBonus(item.getBonus());
                    info.setmBonusActivityRuleId(item.getmBonusActivityRuleId());
                    info.setRuleName(item.getRuleName());
                    info.setEnjoyAlone(item.getEnjoyAlone());
                    info.setActivityClearTimeType(item.getActivityClearTimeType());
                    info.setBonusClearTime(item.getBonusClearTime());
                    info.setAdditionalGiveBonusMax((item.getAdditionalGiveBonusMax() == null ? BigDecimal.ZERO : item.getAdditionalGiveBonusMax()));
                    info.setBasicsBonus((item.getBasicsBonus() == null ? BigDecimal.ZERO : item.getBasicsBonus()));
                    info.setAdditionalBonus((item.getAdditionalBonus() == null ? BigDecimal.ZERO : item.getAdditionalBonus()));
                    info.setBonusType(item.getBonusType() == null ? 2 : item.getBonusType());

                    if (item.getActivityClearTimeType().equals(ActivityClearTimeTypeEnum.NOALONECLEAR.getCode())) {
                        if (!CollectionUtils.isEmpty(bonusClearRules)) {
                            item.setBonusClearTime(bonusClearRules.get(0).getClearTime());
                        } else {
                            item.setBonusClearTime(LocalDateTime.now().plusYears(100));
                        }
                    }
                    newRuleInfos.add(info);
                }
                newRuleInfos = newRuleInfos.stream().sorted(Comparator.comparing(BonusActivityRuleInfo::getBonusClearTime)).collect(Collectors.toList());
                BigDecimal noBonus = bonusHistoryUser.getBonus().subtract(updatedBonus);

                for (BonusActivityRuleInfo newRuleInfo : newRuleInfos) {
                    // 大于
                    if (noBonus.compareTo(newRuleInfo.getBonus()) == 1) {
                        consumeBiz.removeLimit(bonusHistoryUser.getGroupId(), bonusHistoryUser.getBonusPoolId(), bonusHistoryUser.getUserId(), newRuleInfo.getmBonusActivityRuleId(), newRuleInfo.getBonus(), bonusHistoryUser.getBonusTime().toLocalDate(), newRuleInfo.getAdditionalBonus(), 1);
                        noBonus = noBonus.subtract(newRuleInfo.getBonus());
                        newRuleInfo.setBonus(BigDecimal.ZERO);
                        newRuleInfo.setAdditionalBonus(BigDecimal.ZERO);
                    } else {
                        newRuleInfo.setBonus(newRuleInfo.getBonus().subtract(noBonus));
                        BigDecimal myAdditionalBonus = newRuleInfo.getBonus().subtract(newRuleInfo.getBasicsBonus()); //(decimal)selected2.Bonus - (decimal)selected2.BasicsBonus;
                        //myAdditionalBonus>0
                        if (myAdditionalBonus.compareTo(new BigDecimal("0.00")) == 1) {
                            //查看扣减了多少
                            BigDecimal myKj = newRuleInfo.getAdditionalBonus().subtract(myAdditionalBonus); //((decimal)selected2.AdditionalBonus) - myAdditionalBonus;
                            consumeBiz.removeLimit(bonusHistoryUser.getGroupId(), bonusHistoryUser.getBonusPoolId(), bonusHistoryUser.getUserId(), newRuleInfo.getmBonusActivityRuleId(), newRuleInfo.getBonus(), bonusHistoryUser.getBonusTime().toLocalDate(), myKj, 0);

                            newRuleInfo.setAdditionalBonus(myAdditionalBonus);
                        } else {
                            BigDecimal myKj = (newRuleInfo.getBonus().add(noBonus)).subtract(newRuleInfo.getBonus());
                            consumeBiz.removeLimit(bonusHistoryUser.getGroupId(), bonusHistoryUser.getBonusPoolId(), bonusHistoryUser.getUserId(), newRuleInfo.getmBonusActivityRuleId(), myKj, bonusHistoryUser.getBonusTime().toLocalDate(), newRuleInfo.getAdditionalBonus(), 0);
                            newRuleInfo.setAdditionalBonus(BigDecimal.ZERO);
                        }
                        break;
                    }
                }


                bonusHistoryUser.setBonusActivityRuleInfoList(newRuleInfos);
            }

            updateBonusHistoryUserModel(request.getAuditStatus(), updatedBonus, bonusHistoryUser, incId, request.getRemark(), request.getOperatorId(), request.getOperatorName());
            bonusHistoryUserRepository.updateById(bonusHistoryUser);

            // 更新消费积分记录
            ConsBonusUpdateByTradeIdParam param = buildConsBonusUpdateByTradeIdParam(request.getAuditStatus(), updatedBonus, bonusHistoryUser, request.getOperatorId(), request.getOperatorName());
            consBonusHistoryRepository.updateByTradeId(param);
            ConsBonusHistory consBonusHistory = consBonusHistoryRepository.getByProjectIdUserIdTradeId(param.getProjectId(), param.getUserId(), param.getTradeId());

            LocalDateTime calculateTime = consBonusHistory == null ? bonusHistoryUser.getCreateTime() : consBonusHistory.getTradeTime();
            Long shopId = consBonusHistory == null ? 0L : consBonusHistory.getShopId();
            basicTac.updateBonusHistoryLimit(bonusHistoryUser.getBonusPoolId(), bonusHistoryUser.getGroupId(), bonusHistoryUser.getProjectId(), bonusHistoryUser.getUserId(), BonusActionEnum.getEnum(bonusHistoryUser.getBonusAction()), updatedBonus, calculateTime, shopId, true, false);

            if (consBonusHistory != null) {
                var shopItem = shopRepository.getShopById(shopId);
                basicTac.updateConsBonusLimit(consBonusHistory.getGroupId(), consBonusHistory.getBonusPoolId(), consBonusHistory.getProjectId(), consBonusHistory.getUserId(), calculateTime, updatedBonus, consBonusHistory.getAmount(), shopItem);
            }

            if (originBonus != null) {
                originBonus.setBonus(originBonus.getBonus().add(updatedBonus));
                if (updatedBonus.compareTo(BigDecimal.ZERO) == 1) {
                    originBonus.setTotalBonus(originBonus.getTotalBonus().add(updatedBonus));
                    bonusRepository.updateBonusAndTotalBonus(originBonus.getId(), updatedBonus, updatedBonus, null);
                } else {
                    bonusRepository.updateBonus(originBonus.getId(), updatedBonus, null);
                }
            }

            MemberPoolConfig memberPoolConfig = memberPoolConfigRepository.selectByMemberPoolId(member.getMemberPoolId());
            if (memberPoolConfig != null && memberPoolConfig.getIsAutoUpgrade().equals(1)) {
                MemberUpdeTask memberUpdeTask = buildMemberUpdeTask(bonusHistoryUser, calculateTime, request.getOperatorId(), request.getOperatorName());
                memberUpDeTaskRepository.insert(memberUpdeTask);
            } else if (memberPoolConfig != null && memberPoolConfig.getIsDegradeCalculate().equals(1)) {
                MemberEntity member1 = MemberMapping.INSTANCE.toMemberEntity(member);
                memberPreDeTaskRepository.insertMallCardPreDeTask(member.getMemberPoolId(), member1, LocalDateTime.now(), LocalDateTime.now());
            }

            if (originBonus != null) {
                curBonus = originBonus.getBonus();
            }

            //消费积分审核通过，发送消费积分事件。
            if (bonusHistoryUser.getBonusAction() == BonusActionEnum.COST.getCode()) {
                Consume consume = consumeRepository.selectByProjectIdTradeId(bonusHistoryUser.getGroupId(), bonusHistoryUser.getProjectId(), bonusHistoryUser.getRefid());
                if (consume == null) {
                    throw new BizException(MpBizCodeEnum.CONSUME_NOT_EXIST);
                }
                messageKeeperContext.getKeeper(MessageTypeEnum.CONSUME_BONUS_EVENT)
                        .save(MessageBuilder.buildConsumeBonusEvent(bonusHistoryUser, consume, curBonus));
            } else {
                messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_CHANGE_EVENT)
                        .save(MessageBuilder.buildBonusChangeEvent(bonusHistoryUser.getGroupId(), bonusHistoryUser.getProjectId(), bonusHistoryUser.getUserId(),
                                refId, bonusHistoryUser.getBonusAction(), LocalDateTime.now(), request.getRemark(), bonusHistoryUser.getRealBonus(), curBonus,
                                bonusHistoryUser.getBusinessSourceId(), bonusHistoryUser.getBusinessSourceData(), bonusHistoryUser.getCardTypeId()));
            }

            messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_AUDIT_EVENT)
                    .save(MessageBuilder.buildBonusAuditEvent(bonusHistoryUser, refId, curBonus));

            return new BizResult();
        }

        /// 审核拒绝
        updateBonusHistoryUserModel(request.getAuditStatus(), BigDecimal.ZERO, bonusHistoryUser, incId, request.getRemark(), request.getOperatorId(), request.getOperatorName());
        bonusHistoryUserRepository.updateById(bonusHistoryUser);

        // 更新消费积分记录
        ConsBonusHistory consBonusHistory = consBonusHistoryRepository.selectOnByTradeId(bonusHistoryUser.getGroupId(), bonusHistoryUser.getRefid());
        if (consBonusHistory != null) {
            ConsBonusUpdateByTradeIdParam param = buildConsBonusUpdateByTradeIdParam(request.getAuditStatus(), new BigDecimal("0"), bonusHistoryUser, request.getOperatorId(), request.getOperatorName());
            consBonusHistoryRepository.updateByTradeId(param);
        }

        // 消费活动规则 参与次数限制判断减除
        if (!CollectionUtils.isEmpty(bonusHistoryUser.getBonusActivityRuleInfoList())) {
            LocalDate date = consBonusHistory != null && consBonusHistory.getTradeTime() != null ? consBonusHistory.getTradeTime().toLocalDate() : bonusHistoryUser.getBonusTime().toLocalDate();

            List<BonusActivityRuleInfo> rules = bonusHistoryUser.getBonusActivityRuleInfoList();
            for (BonusActivityRuleInfo rule : rules) {
                consumeBiz.removeLimit(bonusHistoryUser.getGroupId(), bonusHistoryUser.getBonusPoolId(), bonusHistoryUser.getUserId(), rule.getmBonusActivityRuleId(), rule.getBonus(), date, rule.getAdditionalBonus(), 1);
            }
        }

        if (originBonus != null) {
            curBonus = originBonus.getBonus();
        }

        messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_AUDIT_EVENT)
                .save(MessageBuilder.buildBonusAuditEvent(bonusHistoryUser, refId, curBonus));

        return new BizResult();
    }

    private String getRefId(BonusHistoryUser bonusHistoryUser) {
        String refId = null;
        if (bonusHistoryUser.getBonusAction() == BonusActionEnum.COST.getCode()) {
            Consume consume = consumeRepository.getConsumeByProjectIDAndTradeID(bonusHistoryUser.getProjectId(), bonusHistoryUser.getRefid(), BizStatusEnum.NORMAL);
            if (consume != null) {
                refId = consume.getRefId();
            }
        } else {
            refId = bonusHistoryUser.getRefid();
        }

        return refId;
    }

    private boolean isEndAuditStatus(BonusHistoryUser bonusHistoryUser) {
        return bonusHistoryUser.getAuditStatus().equals(AuditStatusEnum.CLOSED.getCode()) || bonusHistoryUser.getAuditStatus().equals(AuditStatusEnum.VERIFIED.getCode());
    }

    private void updateBonusHistoryUserModel(Integer auditStatus, BigDecimal bonus, BonusHistoryUser bonusHistoryUser, Long incId, String remark, Long operatorId, String operatorName) {
        bonusHistoryUser.setUpdateTime(LocalDateTime.now());
        bonusHistoryUser.setBonus(bonus);
        // 更新时，不修改应得积分
//        bonusHistoryUser.setDesiredBonus(bonus);
        bonusHistoryUser.setRealBonus(bonus);
        bonusHistoryUser.setAuditorId(operatorId);
        bonusHistoryUser.setAuditor(operatorName);
        bonusHistoryUser.setAuditStatus(auditStatus);
        bonusHistoryUser.setAuditIndex(incId);
        bonusHistoryUser.setAuditRemark(remark);
        bonusHistoryUser.setAuditTime(LocalDateTime.now());
        bonusHistoryUser.setUpdaterId(operatorId);
        bonusHistoryUser.setUpdater(operatorName);
    }

    private ConsBonusUpdateByTradeIdParam buildConsBonusUpdateByTradeIdParam(Integer auditStatus, BigDecimal bonus, BonusHistoryUser bonusHistoryUser, Long operatorId, String operatorName) {
        ConsBonusUpdateByTradeIdParam param = new ConsBonusUpdateByTradeIdParam();
        param.setProjectId(bonusHistoryUser.getProjectId());
        param.setUserId(bonusHistoryUser.getUserId());
        param.setTradeId(bonusHistoryUser.getRefid());
        param.setBonus(bonus);
        param.setUpdaterId(operatorId);
        param.setUpdater(operatorName);
        param.setUpdateTime(LocalDateTime.now());
        param.setAuditStatus(auditStatus);
        return param;
    }

    private MemberUpdeTask buildMemberUpdeTask(BonusHistoryUser bonusHistoryUser, LocalDateTime calculateTime, Long operatorId, String operatorName) {
        MemberUpdeTask memberUpdeTask = new MemberUpdeTask();
        memberUpdeTask.setGroupId(bonusHistoryUser.getGroupId());
        memberUpdeTask.setMemberPoolId(bonusHistoryUser.getMemberPoolId());
        memberUpdeTask.setProjectId(bonusHistoryUser.getProjectId());
        memberUpdeTask.setUserId(bonusHistoryUser.getUserId());
        memberUpdeTask.setConsumeBonusId(0L);
        memberUpdeTask.setUpdeTaskType(UpDeTaskTypeEnum.NORMAL.getCode());
        memberUpdeTask.setSyncState(SyncStateEnum.PROCESSING.getCode());
        memberUpdeTask.setRunNumber(0);
        memberUpdeTask.setErrMessage("");
        memberUpdeTask.setOrderTime(LocalDateTime.now());
        memberUpdeTask.setCalculateTime(calculateTime);
        memberUpdeTask.setIsUpdeRetry(false);
        memberUpdeTask.setIsUpLimit(false);
        memberUpdeTask.setBonusAction(bonusHistoryUser.getBonusAction());
        memberUpdeTask.setCreaterId(operatorId);
        memberUpdeTask.setCreater(operatorName);
        memberUpdeTask.setUpdaterId(operatorId);
        memberUpdeTask.setUpdater(operatorName);
        memberUpdeTask.setRefid(bonusHistoryUser.getRefid());
        return memberUpdeTask;
    }

    public BigDecimal getMaxAuditBonus(MaxAuditBonusRequest request) {
        BonusHistoryUser bonusHistoryUser = bonusHistoryUserRepository.getById(request.getBonusHistoryUserId());
        if (bonusHistoryUser == null || bonusHistoryUser.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.BONUS_HISTORY_USER_NOT_EXISTS);
        }
        if (bonusHistoryUser.getBonus().compareTo(BigDecimal.ZERO) == 0) {
            return BigDecimal.ZERO;
        }

        BonusTacticSuper bonusTacticSuper = bonusTacticFactory.handlerFactory(request.getProjectId(), BonusActionEnum.getEnum(request.getBonusAction()), false, false);

        BonusCenterEntity entity = new BonusCenterEntity();
        entity.setGroupID(request.getGroupId());
        entity.setProjectID(request.getProjectId());
        entity.setBonus(request.getBonus());
        entity.setBonusTime(request.getTradeTime());
        entity.setBonusAction(BonusActionEnum.getEnum(request.getBonusAction()));
        entity.setShopID(request.getShopId());
        entity.setUserID(request.getUserId());
        entity.setRefId(bonusHistoryUser.getRefid());

        ConsBonusHistory consBonusHistory = null;
        if (request.getBonusAction() == BonusActionEnum.COST.getCode()) {
            consBonusHistory = consBonusHistoryRepository.getByProjectIdUserIdTradeId(bonusHistoryUser.getProjectId(), bonusHistoryUser.getUserId(), bonusHistoryUser.getRefid());
            if (consBonusHistory != null) {
                entity.setShopID(consBonusHistory.getShopId());
                entity.setCost(consBonusHistory.getAmount());
                entity.setBonusPoolID(consBonusHistory.getBonusPoolId());
                entity.setMemberPoolID(consBonusHistory.getMemberPoolId());
                entity.setBonusTime(consBonusHistory.getTradeTime());
                entity.setTradeTime(consBonusHistory.getTradeTime());
            }
        }

        List<BigDecimal> listBonusType = new ArrayList<>();
        boolean isBonusHistoryChek = bonusTacticSuper.BonusHistoryLimitCheck(entity, new StringBuilder(), listBonusType);
        if (!isBonusHistoryChek) {
            return listBonusType.isEmpty() ? request.getBonus() : listBonusType.get(1);
        } else {
            if (request.getBonusAction() == BonusActionEnum.COST.getCode()) {
                if (consBonusHistory != null) {
                    var shopItem = shopRepository.getShopById(consBonusHistory.getShopId());
                    if (shopItem != null) {
                        entity.setShopID(shopItem.getId());
                        entity.setCost(consBonusHistory.getAmount());

                        entity.setBonusPoolID(consBonusHistory.getBonusPoolId());
                        entity.setMemberPoolID(consBonusHistory.getMemberPoolId());
                        List<BigDecimal> listConsumeType = new ArrayList<>();
                        Member memberItem = memberRepository.getById(bonusHistoryUser.getMemberId());
                        if (memberItem == null) {
                            return BigDecimal.ZERO;
                        }
                        entity.setCardTypeId(memberItem.getMemberCardConfigId());
                        entity.setBonusTime(consBonusHistory.getTradeTime());
                        entity.setTradeTime(consBonusHistory.getTradeTime());

                        Tuple isBonusHistoryChek_Cons2 = bonusTacticSuper.ConsBonusLimitCheck(entity, memberItem.getMemberCardConfigId(), shopItem, new StringBuilder(), null, listConsumeType);
                        Boolean isBonusHistoryChek_Cons = isBonusHistoryChek_Cons2.get(0);
                        if (!isBonusHistoryChek_Cons) {
                            if (!listConsumeType.isEmpty()) {
                                if (listConsumeType.get(1).compareTo(BigDecimal.ZERO) == 0 && listConsumeType.get(2).compareTo(BigDecimal.ZERO) == 0) {
                                    return BigDecimal.ZERO;
                                } else if (listConsumeType.get(1).compareTo(BigDecimal.ZERO) == 1) {
                                    return listConsumeType.get(1);
                                } else if (listConsumeType.get(2).compareTo(BigDecimal.ZERO) == 1) {
                                    ConsumeRequest request1 = new ConsumeRequest();

                                    //region request1
                                    request1.setRefID(UUID.randomUUID().toString().replace("-", ""));
                                    request1.setChannel1("");
                                    request1.setChannel2("");
                                    request1.setChannel3("");
                                    request1.setExpand("");
                                    request1.setProjectId(request.getProjectId());
                                    request1.setUserId(request.getUserId());
                                    request1.setUserRefId("");
                                    request1.setShopID(shopItem.getId());
                                    request1.setShopCode(shopItem.getShopCode());
                                    request1.setAmount(listConsumeType.get(2));
                                    request1.setConsBonusOrigin(ConsBonusOriginEnum.CRM.getCode());
                                    request1.setTradeSerialNo(UUID.randomUUID().toString().replace("-", ""));
                                    request1.setTradeNO(UUID.randomUUID().toString().replace("-", ""));
                                    request1.setDeviceID("");
                                    request1.setTradeTime(request.getTradeTime());
                                    request1.setComplate(true);
                                    request1.setDesc("验证积分");
                                    request1.setOther("");
                                    request1.setOpreateUserID(0L);
                                    request1.setOpreateUserName("");
                                    request1.setConsumeSku(new ArrayList<>());
                                    request1.setConsumePromotion(new ArrayList<>());
                                    request1.setConsumePay(new ArrayList<>());
                                    request1.setTotalAmount(listConsumeType.get(2));
                                    request1.setPromotionAmount(BigDecimal.ZERO);
                                    request1.setExternalSystemDetailList(new ArrayList<>());
                                    request1.setBusinessSourceID("");
                                    request1.setBusinessSourceData("");
                                    request1.setAppChannelID("");
                                    request1.setAppChannelName("");
                                    request1.setConsumePhotoList(new ArrayList<>());
                                    //endregion

                                    var res = consumeService.consumeBonusCheck(request1);
                                    if (res.bizCode == 1) {
                                        if (res.data != null) {
                                            return res.data.bonus;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            } else {
                return listBonusType.isEmpty() ? request.getBonus() : listBonusType.get(1);
            }
        }
        return request.getBonus();
    }

    /**
     * 异常积分待审核数量（风控中心调用）
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    public long getUnAuditBonusCount(Long groupId, Long projectId) {
        if (groupId == null && projectId == null) {
            throw new BizException(CodeEnum.ParamsError.getCode(), "集团id和项目id不能同时为空");
        }
        return bonusHistoryUserRepository.getUnAuditBonusCount(groupId, projectId);
    }

    /**
     * 查询用户积分清零明细
     *
     * @param userId      用户id
     * @param projectId   项目id，与积分池id两者必填其一
     * @param bonusPoolId 积分池id，与项目id两者必填其一
     * @param count       查询的明细数量
     * @return
     */
    public BonusClearPlanDTO getBonusClearPlan(@NotNull long userId, @Nullable Long projectId, @Nullable Long bonusPoolId,
                                               @Nullable Integer count) {
        User user = userRepository.getUserById(userId);
        if (user == null || user.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(BizCodeEnum.USER_NOT_EXIST);
        }

        // 查询积分清零明细，以积分池id为准。
        if (projectId == null && bonusPoolId == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "项目Id和积分池Id不能同时为空");
        }
        if (bonusPoolId == null) {
            Project project = projectRepository.selectById(projectId);
            if (project == null || project.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
                throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
            }
            bonusPoolId = project.getBonusPoolId();
        }

        BonusClearPlanDTO dto = new BonusClearPlanDTO();
        dto.setUserId(userId);
        List<BonusClearPlanDetail> list = new ArrayList<>();
        dto.setList(list);

        // 查询用户剩余可用总积分
        Bonus bonus = bonusRepository.getBonus(user.getGroupId(), bonusPoolId, userId);
        if (bonus != null) {
            dto.setTotalUsableBonus(bonus.getBonus());
        }

        List<UserClearStatistics> userClearStatisticsList = projectExpireBonusRepository.queryUserClearStatistics(bonusPoolId, userId, count);
        if (CollectionUtils.isEmpty(userClearStatisticsList)) {
            return dto;
        }

        List<Long> projectIds = userClearStatisticsList.stream()
                .map(UserClearStatistics::getProjectId)
                .filter(Objects::nonNull)
                .distinct().collect(Collectors.toList());
        List<Project> projects;
        if (CollectionUtils.isEmpty(projectIds)) {
            projects = new ArrayList<>();
        } else {
            projects = projectRepository.getMallListByIds(projectIds);
        }

        userClearStatisticsList.forEach(t -> {
            BonusClearPlanDetail detail = new BonusClearPlanDetail();
            detail.setClearTime(t.getExpireTime());
            detail.setProjectId(t.getProjectId());
            Optional<Project> first = projects.stream().filter(p -> p.getId().equals(t.getProjectId())).findFirst();
            detail.setProjectName(first.isPresent() ? first.get().getPjName() : "");
            detail.setBonus(t.getClearBonus());
            list.add(detail);
        });

        return dto;
    }
}
