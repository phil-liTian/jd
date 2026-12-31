package com.jd.mallcoo.crm.service;

import com.jd.mallcoo.crm.business.ladder.center.MallCardUpDeManager;
import com.jd.mallcoo.crm.business.ladder.center.degrade.MallCardDeSuper;
import com.jd.mallcoo.crm.business.ladder.center.upgrade.MallCardUpSuper;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.contract.request.GetCardUpConditionRequest;
import com.jd.mallcoo.crm.contract.request.GetGradeCommentConfigRequest;
import com.jd.mallcoo.crm.contract.request.MallCardUpDeRequest;
import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.domain.GradeChangeRuleEntity;
import com.jd.mallcoo.crm.domain.GradeChangeRuleUPEntity;
import com.jd.mallcoo.crm.domain.GradeConditionUPEntity;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.objmapping.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.crm.repository.dao.GradeChangeRuleMapper;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ExecutorService;
import java.util.function.Function;
import java.util.stream.Collectors;

/**
 * @author zzc
 * 升降级规则业务类
 */
@Service
public class MemberUpgradeDowngradeService {
    @Resource
    private GradeChangeRuleMapper gradeChangeRuleMapper;
    @Autowired
    private ExecutorService coreThreadPool;
    @Autowired
    private ProjectRepository projectRepository;
    @Resource
    private ConsBonusHistoryRepository consBonusHistoryRepository;
    @Resource
    private GradeRecordRepository gradeRecordRepository;
    @Autowired
    private MemberCardConfigRepository memberCardConfigRepo;
    @Autowired
    private GradeChangeRuleRepository gradeChangeRuleRepo;
    @Autowired
    private MemberRepository memberRepo;
    @Resource
    private MallCardUpDeManager mallCardUpDeManager;
    @Autowired
    private MallCardUpSuper memberUpSuper;
    @Resource
    private MemberPoolConfigRepository memberPoolConfigRepository;
    @Resource
    private MemberPreDeRepository memberPreDeRepository;
    @Resource
    private MallCardDeSuper mallCardDeSuper;
    @Resource
    private MemberPreDeTaskRepository memberPreDeTaskRepository;
    @Resource
    private UserRepository userRepo;

    @Resource
    private GradeConditionShopRepository gradeConditionShopRepository;

    @Resource
    private GradeCommentConfigRepository gradeCommentConfigRepository;

    //region 获取升降级规则列表

    /**
     * 获取升降级规则列表
     *
     * @param projectId
     * @return
     */
    public BizResult<List<GradeChangeRuleDTO>> getGradeChangeRule(long projectId) {
        BizResult<List<GradeChangeRuleDTO>> result = new BizResult<>();
        List<GradeChangeRuleDTO> dtoList = new ArrayList<>();
        Project project = projectRepository.selectById(projectId);
        if (project == null) {
            return result;
        }

        List<MemberCardConfig> cardConfigs= memberCardConfigRepo.selectByMemberPoolIdFromCache(project.getMemberPoolId());
        List<GradeChangeRuleEntity> rules= gradeChangeRuleRepo.selectByBusinessPoolIdFromCache(project.getMemberPoolId());

        Map<Long, MemberCardConfig> cardConfigMap = cardConfigs.stream()
                .collect(Collectors.toMap(p -> p.getId(), Function.identity(), (p1, p2) -> p1));
        if (CollectionUtils.isEmpty(rules)) {
            return result;
        }
        for (GradeChangeRuleEntity rule : rules) {
            MemberCardConfig currentCard = cardConfigMap.get(rule.getCurrentMccId());
            MemberCardConfig targetCard = cardConfigMap.get(rule.getPositionMccId());
            GradeChangeRuleDTO dto = GradeChangeRuleMapping.toDTO(rule, projectId, currentCard, targetCard, 1, gradeConditionShopRepository);
            dtoList.add(dto);
        }
        result.setData(dtoList);
        return result;
    }
    //endregion

    //region 获取升降级规则列表V2

    /**
     * 获取升降级规则列表V2
     *
     * @param projectId
     * @return
     */
    public BizResult<List<GradeChangeRuleDTO>> getGradeChangeRuleV2(long projectId) {
        BizResult<List<GradeChangeRuleDTO>> result = new BizResult<>();
        List<GradeChangeRuleDTO> dtoList = new ArrayList<>();
        Project project = projectRepository.selectById(projectId);
        if (project == null) {
            return result;
        }

        List<MemberCardConfig> cardConfigs = memberCardConfigRepo.selectByMemberPoolIdFromCache(project.getMemberPoolId());
        List<GradeChangeRuleEntity> rules = gradeChangeRuleRepo.selectByBusinessPoolIdFromCache(project.getMemberPoolId());

        Map<Long, MemberCardConfig> cardConfigMap = cardConfigs.stream()
                .collect(Collectors.toMap(p -> p.getId(), Function.identity(), (p1, p2) -> p1));
        if (CollectionUtils.isEmpty(rules)) {
            return result;
        }
        for (GradeChangeRuleEntity rule : rules) {
            MemberCardConfig currentCard = cardConfigMap.get(rule.getCurrentMccId());
            MemberCardConfig targetCard = cardConfigMap.get(rule.getPositionMccId());
            GradeChangeRuleDTO dto = GradeChangeRuleMapping.toDTO(rule, projectId, currentCard, targetCard, 2, gradeConditionShopRepository);
            if (rule.getGradeType() == GradeTypeEnum.UPGRADE.getCode()) {
                if (!CollectionUtils.isEmpty(dto.getGradeConditionList())) {
                    dtoList.add(dto);
                }
            } else {
                dtoList.add(dto);
            }


        }
        result.setData(dtoList);
        return result;
    }
    //endregion

    //region 退货退积分升降级重算

    /**
     * 退货退积分升降级重算
     *
     * @param request
     * @return
     */
    public BizResult<MallCardUpDeDTO> mallCardUpDeGradeRecalculate(MallCardUpDeRequest request) {
        BizResult<MallCardUpDeDTO> res = new BizResult<MallCardUpDeDTO>(new MallCardUpDeDTO());
        MallCardUpDeDTO model = new MallCardUpDeDTO();
        if (request == null || request.getBonusPoolId() == 0 || request.getMemberPoolId() == 0 || request.getUserId() == 0) {
            res.setBizCode(CodeEnum.ParamsError.getCode());
            res.setMsg(CodeEnum.ParamsError.getDesc());
            return res;
        }
        List<ConsBonusHistory> consBonusHitsoryList = consBonusHistoryRepository.getReturnSalesReturnBonus(request.getBonusPoolId(), request.getUserId(), request.getChangeDateTime());
        if (CollectionUtils.isEmpty(consBonusHitsoryList)) {
            res.setBizCode(CodeEnum.ParamsError.getCode());
            res.setMsg("用户消费信息不存在");
            return res;
        }
        //临时等级变更记录集合
        List<GradeRecord> gradeRecordList = new ArrayList<>();
        for (int i = 0; i < consBonusHitsoryList.size(); i++) {
            //最后一条消费记录标识
            var isLast = false;
            if (i == consBonusHitsoryList.size() - 1) {
                isLast = true;
            }

            var consBonusHistory = consBonusHitsoryList.get(i);
            GradeRecord gradeRecord = null;

            //第一笔消费积分记录
            if (i == 0) {
                //获取变更记录(获取第一笔消费积分之前的等级变更记录)
                gradeRecord = gradeRecordRepository.getGradeRecord(request.getMemberPoolId(), request.getUserId(), null, consBonusHistory.getCreateTime());
                if (gradeRecord != null) {
                    gradeRecordList.add(gradeRecord);
                }
            } else {
                //不是第一笔消费记录则在临时缓存中获取最后一条变更记录
                //获取变更记录(最后一条临时等级变更记录)
                gradeRecord = gradeRecordList.get(gradeRecordList.size() - 1);
            }

            if (gradeRecord == null) {
                res.setBizCode(CodeEnum.ParamsError.getCode());
                res.setMsg("用户等级变更记录信息不存在");
                return res;
            }
            //获取手动调整的变更记录
            var manualGradeRecord = gradeRecordRepository.getGradeRecord(request.getMemberPoolId(), request.getUserId(), consBonusHistory.getCreateTime());
            if (manualGradeRecord != null) {
                res.setBizCode(CodeEnum.ParamsError.getCode());
                res.setMsg("用户手动调整过等级变更记录信息");
                return res;
            }
            MemberCardConfig memberCardConfig = memberCardConfigRepo.getByIdAndMemberPoolId(gradeRecord.getCardTypeAfterId(), request.getMemberPoolId());
            if (memberCardConfig == null || memberCardConfig.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                res.setBizCode(CodeEnum.ParamsError.getCode());
                res.setMsg("/商家会员卡配置信息不存在");
                return res;
            }
            Long cardTypeId = memberCardConfig.getId();
            String cardTitle = memberCardConfig.getTitle();

            List<GradeChangeRuleEntity> gradeChangeRuleEntities = gradeChangeRuleMapper.selectByBusinessPoolId(request.getMemberPoolId());
            if (CollectionUtils.isEmpty(gradeChangeRuleEntities)) {
                gradeChangeRuleEntities = new ArrayList<>();
            }
            var gradechangerulelist_up = gradeChangeRuleEntities.stream().filter(f -> f.getGradeType() == GradeTypeEnum.UPGRADE.getCode()).collect(Collectors.toList());
            List<GradeChangeRuleUPEntity> GradeChangeRuleUPList = GradeChangeRuleDeEntityMapping.ToGradeChangeRuleUPEntity(gradechangerulelist_up, gradeConditionShopRepository);
            res = mallCardUpDeManager.mallCardUp(request.getMemberPoolId(), request.getProjectId(), request.getProjectName(), request.getUserId(), consBonusHistory.getCreateTime(), consBonusHistory.getTradeTime(), cardTypeId, cardTitle, true, isLast, consBonusHistory.getCreateTime(), consBonusHistory.getBonusId(), null, false, false, null, gradeRecordList, request.getProjectId(), cardTypeId, "", 1, "消费", GradeChangeRuleUPList);
        }
        return res;
    }

    //endregion

    //region 升级目标卡条件

    /**
     * 升级目标卡条件
     *
     * @param request
     * @return
     */
    public GradeMarginConditionDTO getCardUpCondition(GetCardUpConditionRequest request) {
        GradeMarginConditionDTO dto = new GradeMarginConditionDTO();
        Project project = projectRepository.selectById(request.getProjectId());
        project = Optional.ofNullable(project).filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).orElseThrow();
        Member member = memberRepo.getNormalMember(project.getGroupId(), project.getMemberPoolId(), request.getUserId());
        if (member == null) {
            throw new BizException(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }

        //未开启“升级执行开关”，则不返回数据。
        MemberPoolConfig memberPoolConfig = memberPoolConfigRepository.selectByMemberPoolId(member.getMemberPoolId());
        if (memberPoolConfig != null || memberPoolConfig.getIsAutoUpgrade() != 1) {
            return null;
        }

        List<MemberCardConfig> memberCardConfigList = memberCardConfigRepo.getMemberCardConfigList(project.getMemberPoolId());
        memberCardConfigList = memberCardConfigList.stream().sorted(Comparator.comparing(MemberCardConfig::getCardLevel)).collect(Collectors.toList());
        if (CollectionUtils.isEmpty(memberCardConfigList)) {
            throw new BizException(MemberCodeEnum.CARD_CONFIG_NOT_EXIST.getCode(), MemberCodeEnum.CARD_CONFIG_NOT_EXIST.getDesc());
        }
        String cardName = "";
        String curCardName = "";
        long curCardId = 0;
        List<GradeChangeRuleEntity> gList;
        List<GradeChangeRuleEntity> gradeList = gradeChangeRuleRepo.getGradeChangeRules(project.getMemberPoolId(), member.getMemberCardConfigId());
        MemberCardConfig curMemberCard = memberCardConfigList.stream().filter(p -> p.getId().equals(member.getMemberCardConfigId())).findFirst().orElseThrow();
        curCardId = curMemberCard.getId();
        curCardName = curMemberCard.getTitle();
        dto.currentMemberCardId = curMemberCard.getId();
        dto.currentMemberCardName = curMemberCard.getTitle();

        do {
            MemberCardConfig finalCurMemberCard = curMemberCard;
            MemberCardConfig nextMemberCard = memberCardConfigList.stream().filter(p -> p.getCardLevel().intValue() > finalCurMemberCard.getCardLevel().intValue())
                    .findFirst().orElse(null);
            if (nextMemberCard == null) {
                return dto;
            }
            gList = gradeList.stream().filter(p -> p.getPositionMccId().equals(nextMemberCard.getId())).collect(Collectors.toList());
            curMemberCard = nextMemberCard;
        } while (CollectionUtils.isEmpty(gList));
        cardName = curMemberCard.getTitle();
        if (!CollectionUtils.isEmpty(gList)) {
            GradeMarginConditionDTO gradeMarginCondition = getGradeMarginCondition(project, member, gList, member.getMemberPoolId(), member.getUserId(), project.getId(), "", 1, "");
            gradeMarginCondition.memberCardName = cardName;
            gradeMarginCondition.memberCardId = curMemberCard.getId();
            gradeMarginCondition.currentMemberCardName = curCardName;
            gradeMarginCondition.currentMemberCardId = curCardId;
            return gradeMarginCondition;
        }
        return dto;
    }

    private static final BigDecimal D_360 = new BigDecimal(360);

    private GradeMarginConditionDTO getGradeMarginCondition(Project project, Member member, List<GradeChangeRuleEntity> gradeList, long memberPoolId, long userId, long triggerMallID, String strRefId, int businessType, String businessName) {
        GradeMarginConditionDTO dto = new GradeMarginConditionDTO();
        BigDecimal totalValue = BigDecimal.ZERO;
        for (GradeChangeRuleEntity grade : gradeList) {
            if (CollectionUtils.isEmpty(grade.getGradeConditions())) {
                continue;
            }
            if (grade.getConditionType() == 2 && grade.getGradeConditions().size() > 1) {
                List<GradeConditionUPEntity> gradeConditions = new ArrayList<>();
                for (GradeCondition item : grade.getGradeConditions()) {
                    List<GradeConditionShop> gradeConditionShops = gradeConditionShopRepository.GetGradeConditionShopList(item.getId());
//                    List<Long> shopIds = new ArrayList<>();
//                    if (!CollectionUtils.isEmpty(gradeConditionShops)) {
//                        shopIds = gradeConditionShops.stream().map(m -> m.getShopId()).distinct().collect(Collectors.toList());
//                    }
//                    GradeConditionUPEntity myItem = GradeConditionMapping.INSTANCE.toGradeConditionUPEntity(item);
//                    myItem.setShopIds(shopIds);
                    List<Long> shopIds = new ArrayList<>();
                    List<Long> noshopIds = new ArrayList<>();
                    List<Long> projectIds = new ArrayList<>();
                    List<Long> notProjectIds = new ArrayList<>();
                    if (!CollectionUtils.isEmpty(gradeConditionShops)) {
                        shopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                        noshopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                        projectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                        notProjectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                    }
                    var myItem = GradeConditionMapping.INSTANCE.toGradeConditionUPEntity(item);
                    myItem.setShopIds(shopIds);
                    myItem.setNotShopIds(noshopIds);
                    myItem.setProjectIds(projectIds);
                    myItem.setNotProjectIds(notProjectIds);
                    gradeConditions.add(myItem);
                }


                MallCardUpDeDTO model = memberUpSuper.mallCardUpByBonus(memberPoolId, project.getId(), project.getPjName(), userId, grade.getCurrentMccId(),
                        grade.getPositionMccId(), grade.getId(),
                        gradeConditions,
//                            UpGradeTimeConditionEnum.getEnum(item.getUpgradeTimeCondition()),
//                            GradeYearConditionEnum.getEnum(item.getGradetimeYearCondition()),
//                            UpGradeConditionEnum.getEnum(item.getUpgradeCondition()),
//                            item.getConditionValue(),
                        false, null, LocalDateTime.now(), LocalDateTime.now(),
                        false, false, false, null, null,
                        null, triggerMallID, member.getMemberCardConfigId(), strRefId, businessType, businessName);

                //List<GradeConditionDTO> gradeConditionDTOList = new ArrayList<>();
                for (var item : gradeConditions) {
                    //if (model != null && model.getTotalNumber() != null) {
                    if (model != null) {
                        //totalValue = model.getTotalNumber();
                        totalValue = item.getMemberTotalValue();
                    }
                    GradeConditionDTO conditionDTO = new GradeConditionDTO();
                    conditionDTO.setUpGradeTimeCondition(item.getUpgradeTimeCondition());
                    conditionDTO.setUpGradeCondition(item.getUpgradeCondition());
                    BigDecimal conditionValue = item.getConditionValue().subtract(totalValue);
                    conditionDTO.setConditionValue(conditionValue.compareTo(BigDecimal.ZERO) < 0 ? BigDecimal.ZERO : conditionValue);
                    conditionDTO.setGradeTimeYearCondition(item.getGradetimeYearCondition());
                    double progressRate = 0;

                    if (conditionDTO.getConditionValue().compareTo(BigDecimal.ZERO) <= 0) {
                        progressRate = 360;
                    } else {
                        if (item.getConditionValue().compareTo(BigDecimal.ZERO) == 0) {
                            progressRate = 360;
                        } else {
                            BigDecimal rate = D_360.divide(item.getConditionValue(), 2, RoundingMode.HALF_UP).multiply(totalValue);
                            if (rate.compareTo(D_360) > 0) {
                                progressRate = 360;
                            } else {
                                progressRate = rate.doubleValue();
                            }
                        }
                    }

                    conditionDTO.setProgressRate(progressRate);
                    conditionDTO.setConditionSumValue(item.getConditionValue());
                    conditionDTO.setCurrentConditionValue(totalValue);
                    //gradeConditionDTOList.add(conditionDTO);
                    dto.gradeConditionList.add(conditionDTO);
                }
//                dto.gradeConditionList.clear();
//                if (!CollectionUtils.isEmpty(gradeConditionDTOList)) {
//                    dto.gradeConditionList.addAll(gradeConditionDTOList);
//                }


            } else {
                for (GradeCondition item : grade.getGradeConditions()) {
                    List<GradeConditionUPEntity> gradeConditions = new ArrayList<>();
                    List<GradeConditionShop> gradeConditionShops = gradeConditionShopRepository.GetGradeConditionShopList(item.getId());
                    List<Long> shopIds = new ArrayList<>();
                    List<Long> noshopIds = new ArrayList<>();
                    List<Long> projectIds = new ArrayList<>();
                    List<Long> notProjectIds = new ArrayList<>();
                    if (!CollectionUtils.isEmpty(gradeConditionShops)) {
                        shopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                        noshopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                        projectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                        notProjectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                    }
                    var myItem = GradeConditionMapping.INSTANCE.toGradeConditionUPEntity(item);
                    myItem.setShopIds(shopIds);
                    myItem.setNotShopIds(noshopIds);
                    myItem.setProjectIds(projectIds);
                    myItem.setNotProjectIds(notProjectIds);
                    gradeConditions.add(myItem);


                    MallCardUpDeDTO model = memberUpSuper.mallCardUpByBonus(memberPoolId, project.getId(), project.getPjName(), userId, grade.getCurrentMccId(),
                            grade.getPositionMccId(), grade.getId(),
                            gradeConditions,
//                            UpGradeTimeConditionEnum.getEnum(item.getUpgradeTimeCondition()),
//                            GradeYearConditionEnum.getEnum(item.getGradetimeYearCondition()),
//                            UpGradeConditionEnum.getEnum(item.getUpgradeCondition()),
//                            item.getConditionValue(),
                            false, null, LocalDateTime.now(), LocalDateTime.now(),
                            false, false, false, null, null,
                            null, triggerMallID, member.getMemberCardConfigId(), strRefId, businessType, businessName);
                    //if (model != null && model.getTotalNumber() != null) {
                    if (model != null) {
                        //totalValue = model.getTotalNumber();
                        totalValue = gradeConditions.get(0).getMemberTotalValue();
                    }
                    GradeConditionDTO conditionDTO = new GradeConditionDTO();
                    conditionDTO.setUpGradeTimeCondition(item.getUpgradeTimeCondition());
                    conditionDTO.setUpGradeCondition(item.getUpgradeCondition());
                    BigDecimal conditionValue = item.getConditionValue().subtract(totalValue);
                    conditionDTO.setConditionValue(conditionValue.compareTo(BigDecimal.ZERO) < 0 ? BigDecimal.ZERO : conditionValue);
                    conditionDTO.setGradeTimeYearCondition(item.getGradetimeYearCondition());
                    double progressRate = 0;

                    if (conditionDTO.getConditionValue().compareTo(BigDecimal.ZERO) <= 0) {
                        progressRate = 360;
                    } else {
                        if (item.getConditionValue().compareTo(BigDecimal.ZERO) == 0) {
                            progressRate = 360;
                        } else {
                            BigDecimal rate = D_360.divide(item.getConditionValue(), 2, RoundingMode.HALF_UP).multiply(totalValue);
                            if (rate.compareTo(D_360) > 0) {
                                progressRate = 360;
                            } else {
                                progressRate = rate.doubleValue();
                            }
                        }
                    }

                    conditionDTO.setProgressRate(progressRate);
                    conditionDTO.setConditionSumValue(item.getConditionValue());
                    conditionDTO.setCurrentConditionValue(totalValue);
                    dto.gradeConditionList.add(conditionDTO);
                }
            }

        }
        return dto;
    }

    //endregion

    //region 升级目标卡条件V2

    public List<GradeMarginConditionDTOV2> getCardUpConditionV2(GetCardUpConditionRequest request) {
        Project project = projectRepository.selectById(request.getProjectId());
        project = Optional.ofNullable(project).filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).orElseThrow();
        Member member = memberRepo.getNormalMember(project.getGroupId(), project.getMemberPoolId(), request.getUserId());
        if (member == null) {
            throw new BizException(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }

        //未开启“升级执行开关”，则不返回数据。
        MemberPoolConfig memberPoolConfig = memberPoolConfigRepository.selectByMemberPoolId(member.getMemberPoolId());
        if (memberPoolConfig == null || memberPoolConfig.getIsAutoUpgrade() != 1) {
            return null;
        }

        List<MemberCardConfig> memberCardConfigList = memberCardConfigRepo.getMemberCardConfigList(project.getMemberPoolId());
        memberCardConfigList = memberCardConfigList.stream().sorted(Comparator.comparing(MemberCardConfig::getCardLevel)).collect(Collectors.toList());
        if (CollectionUtils.isEmpty(memberCardConfigList)) {
            throw new BizException(MemberCodeEnum.CARD_CONFIG_NOT_EXIST.getCode(), MemberCodeEnum.CARD_CONFIG_NOT_EXIST.getDesc());
        }
        String cardName = "";
        String curCardName = "";

        List<GradeChangeRuleEntity> gList;
        List<GradeChangeRuleEntity> gradeList = gradeChangeRuleRepo.getGradeChangeRules(project.getMemberPoolId(), member.getMemberCardConfigId());
        MemberCardConfig curMemberCard = memberCardConfigList.stream().filter(p -> p.getId().equals(member.getMemberCardConfigId())).findFirst().orElseThrow();
        curCardName = curMemberCard.getTitle();

        List<GradeMarginConditionDTOV2> res = new ArrayList<>();
//        do {
//            MemberCardConfig finalCurMemberCard = curMemberCard;
//            MemberCardConfig nextMemberCard = memberCardConfigList.stream().filter(p -> p.getCardLevel().intValue() > finalCurMemberCard.getCardLevel().intValue())
//                    .findFirst().orElse(null);
//            if (nextMemberCard == null) {
//                return res;
//            }
//            gList = gradeList.stream().filter(p -> p.getPositionMccId().equals(nextMemberCard.getId())).collect(Collectors.toList());
//            curMemberCard = nextMemberCard;
//        } while (CollectionUtils.isEmpty(gList));

        if (!CollectionUtils.isEmpty(gradeList)) {
            for (int i = 0; i < gradeList.size(); i++) {
                MemberCardConfig finalCurMemberCard = curMemberCard;
                MemberCardConfig nextMemberCard = memberCardConfigList.stream().filter(p -> p.getCardLevel().intValue() > finalCurMemberCard.getCardLevel().intValue())
                        .findFirst().orElse(null);
                if (nextMemberCard == null) {
                    return res;
                }
                gList = gradeList.stream().filter(p -> p.getPositionMccId().equals(nextMemberCard.getId())).collect(Collectors.toList());
                curMemberCard = nextMemberCard;
                if (!CollectionUtils.isEmpty(gList)) {
                    cardName = curMemberCard.getTitle();
                    if (!CollectionUtils.isEmpty(gList)) {
                        List<GradeMarginConditionDTOV2> gradeMarginCondition = getGradeMarginConditionV2(project, member, cardName, curCardName, gList, member.getMemberPoolId(), member.getUserId(), project.getId(), "", 1, "");
                        if (!CollectionUtils.isEmpty(gradeMarginCondition)) {
                            return gradeMarginCondition;
                        }
                    }
                }
            }
        }

//        cardName = curMemberCard.getTitle();
//        if (!CollectionUtils.isEmpty(gList)) {
//            List<GradeMarginConditionDTOV2> gradeMarginCondition = getGradeMarginConditionV2(project, member, cardName, curCardName, gList, member.getMemberPoolId(), member.getUserId(), project.getId(), "", 1, "");
//            return gradeMarginCondition;
//        }
        return res;
    }

    private List<GradeMarginConditionDTOV2> getGradeMarginConditionV2(Project project, Member member, String cardName, String curCardName, List<GradeChangeRuleEntity> gradeList, long memberPoolId, long userId, long triggerMallID, String strRefId, int businessType, String businessName) {
        //GradeMarginConditionDTO dto = new GradeMarginConditionDTO();
        List<GradeMarginConditionDTOV2> res = new ArrayList<>();
        BigDecimal totalValue = BigDecimal.ZERO;
        GradeMarginConditionDTOV2 res_type1 = null;
        for (GradeChangeRuleEntity grade : gradeList) {
            if (CollectionUtils.isEmpty(grade.getGradeConditions())) {
                continue;
            }
            if (grade.getConditionType() == 2 && grade.getGradeConditions().size() > 1) {
                //region 且的时候
                GradeMarginConditionDTOV2 res_type2 = new GradeMarginConditionDTOV2();
                res_type2.memberCardName = cardName;
                res_type2.memberCardId = grade.getPositionMccId();
                res_type2.currentMemberCardName = curCardName;
                res_type2.currentMemberCardId = member.getMemberCardConfigId();
                res_type2.conditionType = 2;


                List<GradeConditionUPEntity> gradeConditions = new ArrayList<>();
                List<Boolean> listNotProjectId = new ArrayList<>();
                List<Boolean> listProjectId_ShopId = new ArrayList<>();

                for (GradeCondition item : grade.getGradeConditions()) {
//                    var gradeConditionShops = gradeConditionShopRepository.GradeConditionShopList2(item.getId());
//                    List<Long> shopIds = new ArrayList<>();
//                    if (!CollectionUtils.isEmpty(gradeConditionShops)) {
//                        //shopIds = gradeConditionShops.stream().map(m -> m.getShopId()).distinct().collect(Collectors.toList());
//                        var gradeConditionShops2 = gradeConditionShops.stream().filter(f -> f.getProjectId().equals(project.getId())).collect(Collectors.toList());
//                        if (CollectionUtils.isEmpty(gradeConditionShops2)) {
//                            continue;
//                        }
//                        shopIds = gradeConditionShops2.stream().map(m -> m.getShopId()).distinct().collect(Collectors.toList());
//                    }
//                    GradeConditionUPEntity myItem = GradeConditionMapping.INSTANCE.toGradeConditionUPEntity(item);
//                    myItem.setShopIds(shopIds);

                    List<GradeConditionShop> gradeConditionShops = gradeConditionShopRepository.GetGradeConditionShopList(item.getId());
                    List<Long> shopIds = new ArrayList<>();
                    List<Long> noshopIds = new ArrayList<>();
                    List<Long> projectIds = new ArrayList<>();
                    List<Long> notProjectIds = new ArrayList<>();
                    if (!CollectionUtils.isEmpty(gradeConditionShops)) {
                        shopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                        noshopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                        projectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                        notProjectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());

                        boolean isupjs_notproject = true;
                        if (!CollectionUtils.isEmpty(notProjectIds)) {
                            if (notProjectIds.contains(project.getId())) {
                                isupjs_notproject = false;
                            }
                        }
                        listNotProjectId.add(isupjs_notproject);
//
//                        boolean isupjs_shop = true;
//                        if (!CollectionUtils.isEmpty(shopIds)) {
//                            var gradeConditionShops0 = gradeConditionShopRepository.GradeConditionShopList(item.getId());
//                            var gradeConditionShops2 = gradeConditionShops0.stream().filter(f -> f.getProjectId().equals(project.getId())).collect(Collectors.toList());
//                            if (CollectionUtils.isEmpty(gradeConditionShops2)) {
//                                isupjs_shop = false;
//                            }
//                        }
//                        listShopId.add(isupjs_shop);

                        boolean isupjs_shop_project = true;
                        if (!CollectionUtils.isEmpty(shopIds) || !CollectionUtils.isEmpty(projectIds)) {
                            isupjs_shop_project = false;
                            if (!CollectionUtils.isEmpty(shopIds)) {
                                var gradeConditionShops0 = gradeConditionShopRepository.GradeConditionShopList(item.getId());
                                var gradeConditionShops2 = gradeConditionShops0.stream().filter(f -> f.getProjectId().equals(project.getId())).collect(Collectors.toList());
                                if (!CollectionUtils.isEmpty(gradeConditionShops2)) {
                                    isupjs_shop_project = true;
                                }
                            }
                            if (!CollectionUtils.isEmpty(projectIds)) {
                                if (projectIds.contains(project.getId())) {
                                    isupjs_shop_project = true;
                                }
                            }
                        }
                        listProjectId_ShopId.add(isupjs_shop_project);

//                        boolean isupjs_projet = true;
//                        if (!CollectionUtils.isEmpty(projectIds)) {
//                            if (!projectIds.contains(project.getId())) {
//                                isupjs_projet = false;
//                            }
//                        }
//                        listProjectId.add(isupjs_projet);

                    }
                    GradeConditionUPEntity myItem = GradeConditionMapping.INSTANCE.toGradeConditionUPEntity(item);
                    myItem.setShopIds(shopIds);
                    myItem.setNotShopIds(noshopIds);
                    myItem.setProjectIds(projectIds);
                    myItem.setNotProjectIds(notProjectIds);
                    gradeConditions.add(myItem);
                }
                if (CollectionUtils.isEmpty(gradeConditions)) {
                    continue;
                }
//                if (!CollectionUtils.isEmpty(listNotProjectId)) {
//                    if (!listNotProjectId.contains(true)) {
//                        continue;
//                    }
//                }
//                if (!CollectionUtils.isEmpty(listProjectId_ShopId)) {
//                    if (!listProjectId_ShopId.contains(true)) {
//                        continue;
//                    }
//                }

                MallCardUpDeDTO model = memberUpSuper.mallCardUpByBonus(memberPoolId, project.getId(), project.getPjName(), userId, grade.getCurrentMccId(),
                        grade.getPositionMccId(), grade.getId(),
                        gradeConditions,
//                            UpGradeTimeConditionEnum.getEnum(item.getUpgradeTimeCondition()),
//                            GradeYearConditionEnum.getEnum(item.getGradetimeYearCondition()),
//                            UpGradeConditionEnum.getEnum(item.getUpgradeCondition()),
//                            item.getConditionValue(),
                        false, null, LocalDateTime.now(), LocalDateTime.now(),
                        false, false, false, null, null,
                        null, triggerMallID, member.getMemberCardConfigId(), strRefId, businessType, businessName);

                for (var item : gradeConditions) {
                    //if (model != null && model.getTotalNumber() != null) {
                    if (model != null) {
                        //totalValue = model.getTotalNumber();
                        totalValue = item.getMemberTotalValue();
                    }
                    GradeConditionDTO conditionDTO = new GradeConditionDTO();
                    conditionDTO.setUpGradeTimeCondition(item.getUpgradeTimeCondition());
                    conditionDTO.setUpGradeCondition(item.getUpgradeCondition());
                    BigDecimal conditionValue = item.getConditionValue().subtract(totalValue);
                    conditionDTO.setConditionValue(conditionValue.compareTo(BigDecimal.ZERO) < 0 ? BigDecimal.ZERO : conditionValue);
                    conditionDTO.setGradeTimeYearCondition(item.getGradetimeYearCondition());
                    double progressRate = 0;

                    if (conditionDTO.getConditionValue().compareTo(BigDecimal.ZERO) <= 0) {
                        progressRate = 360;
                    } else {
                        if (item.getConditionValue().compareTo(BigDecimal.ZERO) == 0) {
                            progressRate = 360;
                        } else {
                            BigDecimal rate = D_360.divide(item.getConditionValue(), 2, RoundingMode.HALF_UP).multiply(totalValue);
                            if (rate.compareTo(D_360) > 0) {
                                progressRate = 360;
                            } else {
                                progressRate = rate.doubleValue();
                            }
                        }
                    }

                    conditionDTO.setProgressRate(progressRate);
                    conditionDTO.setConditionSumValue(item.getConditionValue());
                    conditionDTO.setCurrentConditionValue(totalValue);
                    res_type2.gradeConditionList.add(conditionDTO);
                }
                res.add(res_type2);
                //endregion
            } else {
                //region 或的时候
                if (res_type1 == null) {
                    res_type1 = new GradeMarginConditionDTOV2();
                    res_type1.memberCardName = cardName;
                    res_type1.memberCardId = grade.getPositionMccId();
                    res_type1.currentMemberCardName = curCardName;
                    res_type1.currentMemberCardId = member.getMemberCardConfigId();
                    res_type1.conditionType = 1;
                }

                for (GradeCondition item : grade.getGradeConditions()) {

                    List<GradeConditionUPEntity> gradeConditions = new ArrayList<>();

                    //var gradeConditionShops = gradeConditionShopRepository.GradeConditionShopList(item.getId());
                    List<GradeConditionShop> gradeConditionShops = gradeConditionShopRepository.GetGradeConditionShopList(item.getId());
                    List<Long> shopIds = new ArrayList<>();
                    List<Long> noshopIds = new ArrayList<>();
                    List<Long> projectIds = new ArrayList<>();
                    List<Long> notProjectIds = new ArrayList<>();
                    if (!CollectionUtils.isEmpty(gradeConditionShops)) {
                        shopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                        noshopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                        projectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                        notProjectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                        if (!CollectionUtils.isEmpty(notProjectIds)) {
                            if (notProjectIds.contains(project.getId())) {
                                continue;
                            }
                        }
                        boolean isupjs_shop_project = true;
                        if (!CollectionUtils.isEmpty(shopIds) || !CollectionUtils.isEmpty(projectIds)) {
                            isupjs_shop_project = false;
                            if (!CollectionUtils.isEmpty(shopIds)) {
                                var gradeConditionShops0 = gradeConditionShopRepository.GradeConditionShopList(item.getId());
                                var gradeConditionShops2 = gradeConditionShops0.stream().filter(f -> f.getProjectId().equals(project.getId())).collect(Collectors.toList());
                                if (!CollectionUtils.isEmpty(gradeConditionShops2)) {
                                    isupjs_shop_project = true;
                                }
                            }
                            if (!CollectionUtils.isEmpty(projectIds)) {
                                if (projectIds.contains(project.getId())) {
                                    isupjs_shop_project = true;
                                }
                            }
                        }
                        if (!isupjs_shop_project) {
                            continue;
                        }
                    }
//                    if (!CollectionUtils.isEmpty(gradeConditionShops)) {
//                        //shopIds = gradeConditionShops.stream().map(m -> m.getShopId()).distinct().collect(Collectors.toList());
//                        var gradeConditionShops2 = gradeConditionShops.stream().filter(f -> f.getProjectId().equals(project.getId())).collect(Collectors.toList());
//                        if (CollectionUtils.isEmpty(gradeConditionShops2)) {
//                            continue;
//                        }
//                        shopIds = gradeConditionShops2.stream().map(m -> m.getShopId()).distinct().collect(Collectors.toList());
//                    }
                    var myItem = GradeConditionMapping.INSTANCE.toGradeConditionUPEntity(item);
                    myItem.setShopIds(shopIds);
                    myItem.setNotShopIds(noshopIds);
                    myItem.setProjectIds(projectIds);
                    myItem.setNotProjectIds(notProjectIds);
                    gradeConditions.add(myItem);


                    MallCardUpDeDTO model = memberUpSuper.mallCardUpByBonus(memberPoolId, project.getId(), project.getPjName(), userId, grade.getCurrentMccId(),
                            grade.getPositionMccId(), grade.getId(),
                            gradeConditions,
//                            UpGradeTimeConditionEnum.getEnum(item.getUpgradeTimeCondition()),
//                            GradeYearConditionEnum.getEnum(item.getGradetimeYearCondition()),
//                            UpGradeConditionEnum.getEnum(item.getUpgradeCondition()),
//                            item.getConditionValue(),
                            false, null, LocalDateTime.now(), LocalDateTime.now(),
                            false, false, false, null, null,
                            null, triggerMallID, member.getMemberCardConfigId(), strRefId, businessType, businessName);
                    //if (model != null && model.getTotalNumber() != null) {
                    if (model != null) {
                        //totalValue = model.getTotalNumber();
                        totalValue = gradeConditions.get(0).getMemberTotalValue();
                    }
                    GradeConditionDTO conditionDTO = new GradeConditionDTO();
                    conditionDTO.setUpGradeTimeCondition(item.getUpgradeTimeCondition());
                    conditionDTO.setUpGradeCondition(item.getUpgradeCondition());
                    BigDecimal conditionValue = item.getConditionValue().subtract(totalValue);
                    conditionDTO.setConditionValue(conditionValue.compareTo(BigDecimal.ZERO) < 0 ? BigDecimal.ZERO : conditionValue);
                    conditionDTO.setGradeTimeYearCondition(item.getGradetimeYearCondition());
                    double progressRate = 0;

                    if (conditionDTO.getConditionValue().compareTo(BigDecimal.ZERO) <= 0) {
                        progressRate = 360;
                    } else {
                        if (item.getConditionValue().compareTo(BigDecimal.ZERO) == 0) {
                            progressRate = 360;
                        } else {
                            BigDecimal rate = D_360.divide(item.getConditionValue(), 2, RoundingMode.HALF_UP).multiply(totalValue);
                            if (rate.compareTo(D_360) > 0) {
                                progressRate = 360;
                            } else {
                                progressRate = rate.doubleValue();
                            }
                        }
                    }

                    conditionDTO.setProgressRate(progressRate);
                    conditionDTO.setConditionSumValue(item.getConditionValue());
                    conditionDTO.setCurrentConditionValue(totalValue);
                    res_type1.gradeConditionList.add(conditionDTO);
                }
                //endregion
            }
        }
        if (res_type1 != null) {
            if (!CollectionUtils.isEmpty(res_type1.gradeConditionList)) {
                res.add(res_type1);
            }

        }
        return res;
    }

    //endregion

    //region 获取会员预降级记录

    /**
     * 获取会员预降级记录
     *
     * @param request
     * @return
     */
    public GetMemberPreDeConditionDTO getMemberPreDeCondition(GetCardUpConditionRequest request) {
        Project project = projectRepository.selectById(request.getProjectId());
        project = Optional.ofNullable(project).filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).orElseThrow();
        Member member = memberRepo.getNormalMember(project.getGroupId(), project.getMemberPoolId(), request.getUserId());
        if (member == null) {
            throw new BizException(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }
        var user = userRepo.getUserById(member.getUserId());

        List<MemberCardConfig> memberCardConfigList = memberCardConfigRepo.getMemberCardConfigList(project.getMemberPoolId());
        if (CollectionUtils.isEmpty(memberCardConfigList)) {
            throw new BizException(MemberCodeEnum.CARD_CONFIG_NOT_EXIST.getCode(), MemberCodeEnum.CARD_CONFIG_NOT_EXIST.getDesc());
        }
        MemberPoolConfig mallcardsetting = memberPoolConfigRepository.selectByMemberPoolId(project.getMemberPoolId());

        if (mallcardsetting == null || mallcardsetting.getBizStatus() != BizStatusEnum.NORMAL.getCode() || mallcardsetting.getIsAutoDegrade() != 1) {
            throw new BizException(MpBizCodeEnum.AUTO_DEGRADE_IS_FALSE.getCode(), MpBizCodeEnum.AUTO_DEGRADE_IS_FALSE.getDesc());
        }

        MemberPreDe mallCardPreDe = memberPreDeRepository.getUserMemberPreDeList(project.getMemberPoolId(), member.getUserId(), member.getId());
        if (mallCardPreDe == null) {
            throw new BizException(MpBizCodeEnum.DATA_IS_NULL.getCode(), MpBizCodeEnum.DATA_IS_NULL.getDesc());
        }
        GetMemberPreDeConditionDTO dto = new GetMemberPreDeConditionDTO();

        //endregion
        List<GetMemberPreDeDetailModelDTO> mallCardPreDeDetailModelsList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(mallCardPreDe.getPreDeDetailList())) {
            for (var item : mallCardPreDe.getPreDeDetailList()) {
                if (item.getConditionType() == null) {
                    item.setConditionType(1);
                } else {
                    if (item.getConditionType().intValue() == 0) {
                        item.setConditionType(1);
                    }
                }
                GetMemberPreDeDetailModelDTO mallCardPreDeDetailModel = new GetMemberPreDeDetailModelDTO();
                mallCardPreDeDetailModel.setConditionType(item.getConditionType());
                mallCardPreDeDetailModel.setGradeChangeRuleID(item.getGradeChangeRuleId());
                mallCardPreDeDetailModel.setConditionValue(item.getConditionValue());
                mallCardPreDeDetailModel.setMallCardConditionValue(item.getCurrentConditionValue());
                mallCardPreDeDetailModel.setDeGradeTimeCondition(item.getDeGradeTimeCondition());
                mallCardPreDeDetailModel.setDeGradeCondition(item.getDeGradeCondition());
                mallCardPreDeDetailModel.setGradeTimeYearCondition(item.getGradeTimeYearCondition());
                mallCardPreDeDetailModel.setStartTime(item.getStartTime());
                mallCardPreDeDetailModel.setEndTime(item.getEndTime());
                mallCardPreDeDetailModel.setRunTime(item.getRunTime());
                mallCardPreDeDetailModel.setCardTypeBeforeID(item.getCardTypeBeforeId());
                mallCardPreDeDetailModel.setTitleBefore(item.getTitleBefore());
                if (item.isDe()) {
                    mallCardPreDeDetailModel.setIsDe(1);
                    mallCardPreDeDetailModel.setCardTypeAfterID(item.getCardTypeAfterId());
                    mallCardPreDeDetailModel.setTitleAfter(item.getTitleAfter());
                    mallCardPreDeDetailModel.setRemark(item.getRemark());
                } else {
                    mallCardPreDeDetailModel.setIsDe(0);
                    mallCardPreDeDetailModel.setCardTypeAfterID(item.getCardTypeBeforeId());
                    mallCardPreDeDetailModel.setTitleAfter(item.getTitleBefore());
                    mallCardPreDeDetailModel.setRemark("保级");
                }
                mallCardPreDeDetailModel.setGradingPlannedSpeed("" + item.getCurrentConditionValue().longValue() + "/" + item.getConditionValue().longValue() + " " + getGradingPlannedSpeedStr(item.getDeGradeCondition()) + "");
                //mallCardPreDeDetailModelsList.add(mallCardPreDeDetailModel);
                if (item.getGradeTimeYearCondition() == GradeYearConditionEnum.CUSTOM_YEAR.getCode()) {
                    if (item.getCustomNumber() == 1) {
                        mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.ONE_YEAR.getCode());
                        mallCardPreDeDetailModelsList.add(mallCardPreDeDetailModel);
                    } else if (item.getCustomNumber() == 2) {
                        mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.TWO_YEAR.getCode());
                        mallCardPreDeDetailModelsList.add(mallCardPreDeDetailModel);
                    } else if (item.getCustomNumber() == 3) {
                        mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.THREE_YEAR.getCode());
                        mallCardPreDeDetailModelsList.add(mallCardPreDeDetailModel);
                    } else if (item.getCustomNumber() == 4) {
                        mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.FOUR_YEAR.getCode());
                        mallCardPreDeDetailModelsList.add(mallCardPreDeDetailModel);
                    } else if (item.getCustomNumber() == 5) {
                        mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.FIVE_YEAR.getCode());
                        mallCardPreDeDetailModelsList.add(mallCardPreDeDetailModel);
                    }
                } else if (item.getGradeTimeYearCondition() == GradeYearConditionEnum.CUSTOM_MONTH.getCode()) {
                    if (item.getCustomNumber() == 3) {
                        mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.THREE_MONTH.getCode());
                        mallCardPreDeDetailModelsList.add(mallCardPreDeDetailModel);
                    } else if (item.getCustomNumber() == 6) {
                        mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.SIX_MONTH.getCode());
                        mallCardPreDeDetailModelsList.add(mallCardPreDeDetailModel);
                    } else if (item.getCustomNumber() == 9) {
                        mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.NINE_MONTH.getCode());
                        mallCardPreDeDetailModelsList.add(mallCardPreDeDetailModel);
                    }
                } else if (item.getGradeTimeYearCondition() == GradeYearConditionEnum.CUSTOM_DAY.getCode()) {

                } else {
                    mallCardPreDeDetailModelsList.add(mallCardPreDeDetailModel);
                }
            }
        }
        if (CollectionUtils.isEmpty(mallCardPreDeDetailModelsList)) {
            throw new BizException(MpBizCodeEnum.DATA_IS_NULL.getCode(), MpBizCodeEnum.DATA_IS_NULL.getDesc());
        }

        dto.setMallCardPreDeDetailList(mallCardPreDeDetailModelsList);

        //region res.Data 数据填充
        dto.setUserId(member.getUserId());
        dto.setRefId(user.getRefId());
        dto.setCardNo(member.getCardNo());
        dto.setMobile(member.getMobile());
        dto.setStartTime(mallCardPreDe.getStartTime());
        dto.setEndTime(mallCardPreDe.getEndTime());
        dto.setRunTime(mallCardPreDe.getRunTime());
        if (mallCardPreDe.getIsDe() == 1) {
            dto.setCardTypeAfterId(mallCardPreDe.getCardTypeAfterId());
            dto.setTitleAfter(mallCardPreDe.getTitleAfter());
            dto.setRemark(mallCardPreDe.getBizRemark());
        } else {
            dto.setCardTypeAfterId(mallCardPreDe.getCardTypeBeforeId());
            dto.setTitleAfter(mallCardPreDe.getTitleBefore());
            dto.setRemark("保级");
        }
        dto.setCardTypeBeforeId(mallCardPreDe.getCardTypeBeforeId());
        dto.setTitleBefore(mallCardPreDe.getTitleBefore());
        dto.setIsDe(mallCardPreDe.getIsDe());
        dto.setGradeChangeRuleId(mallCardPreDe.getGradeChangeRuleId());
        dto.setConditionValue(mallCardPreDe.getConditionValue());
        dto.setMallCardConditionValue(mallCardPreDe.getCurrentConditionValue());
        dto.setDeGradeCondition(mallCardPreDe.getDeGradeCondition());
        dto.setGradingPlannedSpeed("" + mallCardPreDe.getCurrentConditionValue().longValue() + "/" + mallCardPreDe.getConditionValue().longValue() + " " + getGradingPlannedSpeedStr(mallCardPreDe.getDeGradeCondition()) + "");


        return dto;
    }

    private String getGradingPlannedSpeedStr(int deGradeCondition) {
        String dw = "";
        if (deGradeCondition == DeGradeConditionEnum.BONUSLESS.getCode()) {
            dw = "积分";
        } else if (deGradeCondition == DeGradeConditionEnum.CONSUMEBONUSLESS.getCode()) {
            dw = "消费积分";
        } else if (deGradeCondition == DeGradeConditionEnum.CONSUMETIMELESS.getCode()) {
            dw = "消费次数";
        } else if (deGradeCondition == DeGradeConditionEnum.MONEYLESS.getCode()) {
            dw = "消费金额（元）";
        } else if (deGradeCondition == DeGradeConditionEnum.DAYCONSUMELESS.getCode()) {
            dw = "每日消费金额小于（元）";
        }
        return dw;
    }
    //endregion

    /**
     * 获取会员预降级记录
     *
     * @param request
     * @return
     */
    public GetMemberPreDeConditionDTO getMemberPreDeConditionV2(GetCardUpConditionRequest request) {
        Project project = projectRepository.selectById(request.getProjectId());
        project = Optional.ofNullable(project).filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).orElseThrow();
        Member member = memberRepo.getNormalMember(project.getGroupId(), project.getMemberPoolId(), request.getUserId());
        if (member == null) {
            throw new BizException(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }
        var user = userRepo.getUserById(member.getUserId());

        List<MemberCardConfig> memberCardConfigList = memberCardConfigRepo.getMemberCardConfigList(project.getMemberPoolId());
        if (CollectionUtils.isEmpty(memberCardConfigList)) {
            throw new BizException(MemberCodeEnum.CARD_CONFIG_NOT_EXIST.getCode(), MemberCodeEnum.CARD_CONFIG_NOT_EXIST.getDesc());
        }
        MemberPoolConfig mallcardsetting = memberPoolConfigRepository.selectByMemberPoolId(project.getMemberPoolId());

        if (mallcardsetting == null || mallcardsetting.getBizStatus() != BizStatusEnum.NORMAL.getCode() || mallcardsetting.getIsAutoDegrade() != 1) {
            throw new BizException(MpBizCodeEnum.AUTO_DEGRADE_IS_FALSE.getCode(), MpBizCodeEnum.AUTO_DEGRADE_IS_FALSE.getDesc());
        }

        MemberPreDe mallCardPreDe = memberPreDeRepository.getUserMemberPreDeList(project.getMemberPoolId(), member.getUserId(), member.getId());
        if (mallCardPreDe == null) {
            throw new BizException(MpBizCodeEnum.DATA_IS_NULL.getCode(), MpBizCodeEnum.DATA_IS_NULL.getDesc());
        }
        GetMemberPreDeConditionDTO dto = new GetMemberPreDeConditionDTO();

        //endregion
        List<GetMemberPreDeDetailModelDTO> mallCardPreDeDetailModelsList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(mallCardPreDe.getPreDeDetailList())) {
            for (var item : mallCardPreDe.getPreDeDetailList()) {
                if (item.getConditionType() == null) {
                    item.setConditionType(1);
                } else {
                    if (item.getConditionType().intValue() == 0) {
                        item.setConditionType(1);
                    }
                }

                GetMemberPreDeDetailModelDTO mallCardPreDeDetailModel = new GetMemberPreDeDetailModelDTO();
                mallCardPreDeDetailModel.setConditionType(item.getConditionType());
                mallCardPreDeDetailModel.setGradeChangeRuleID(item.getGradeChangeRuleId());
                mallCardPreDeDetailModel.setConditionValue(item.getConditionValue());
                mallCardPreDeDetailModel.setMallCardConditionValue(item.getCurrentConditionValue());
                mallCardPreDeDetailModel.setDeGradeTimeCondition(item.getDeGradeTimeCondition());
                mallCardPreDeDetailModel.setDeGradeCondition(item.getDeGradeCondition());
                mallCardPreDeDetailModel.setGradeTimeYearCondition(item.getGradeTimeYearCondition());
                mallCardPreDeDetailModel.setStartTime(item.getStartTime());
                mallCardPreDeDetailModel.setEndTime(item.getEndTime());
                mallCardPreDeDetailModel.setRunTime(item.getRunTime());
                mallCardPreDeDetailModel.setCardTypeBeforeID(item.getCardTypeBeforeId());
                mallCardPreDeDetailModel.setTitleBefore(item.getTitleBefore());
                if (item.isDe()) {
                    mallCardPreDeDetailModel.setIsDe(1);
                    mallCardPreDeDetailModel.setCardTypeAfterID(item.getCardTypeAfterId());
                    mallCardPreDeDetailModel.setTitleAfter(item.getTitleAfter());
                    mallCardPreDeDetailModel.setRemark(item.getRemark());
                } else {
                    mallCardPreDeDetailModel.setIsDe(0);
                    mallCardPreDeDetailModel.setCardTypeAfterID(item.getCardTypeBeforeId());
                    mallCardPreDeDetailModel.setTitleAfter(item.getTitleBefore());
                    mallCardPreDeDetailModel.setRemark("保级");
                }
                mallCardPreDeDetailModel.setGradingPlannedSpeed("" + item.getCurrentConditionValue().longValue() + "/" + item.getConditionValue().longValue() + " " + getGradingPlannedSpeedStr(item.getDeGradeCondition()) + "");

                mallCardPreDeDetailModel.setCustomNumber(item.getCustomNumber());

                if (item.getGradeTimeYearCondition() == GradeYearConditionEnum.ONE_YEAR.getCode()) {
                    mallCardPreDeDetailModel.setCustomNumber(1);
                    mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.CUSTOM_YEAR.getCode());
                } else if (item.getGradeTimeYearCondition() == GradeYearConditionEnum.TWO_YEAR.getCode()) {
                    mallCardPreDeDetailModel.setCustomNumber(2);
                    mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.CUSTOM_YEAR.getCode());
                } else if (item.getGradeTimeYearCondition() == GradeYearConditionEnum.THREE_YEAR.getCode()) {
                    mallCardPreDeDetailModel.setCustomNumber(3);
                    mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.CUSTOM_YEAR.getCode());
                } else if (item.getGradeTimeYearCondition() == GradeYearConditionEnum.FOUR_YEAR.getCode()) {
                    mallCardPreDeDetailModel.setCustomNumber(4);
                    mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.CUSTOM_YEAR.getCode());
                } else if (item.getGradeTimeYearCondition() == GradeYearConditionEnum.FIVE_YEAR.getCode()) {
                    mallCardPreDeDetailModel.setCustomNumber(5);
                    mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.CUSTOM_YEAR.getCode());
                } else if (item.getGradeTimeYearCondition() == GradeYearConditionEnum.THREE_MONTH.getCode()) {
                    mallCardPreDeDetailModel.setCustomNumber(3);
                    mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.CUSTOM_MONTH.getCode());
                } else if (item.getGradeTimeYearCondition() == GradeYearConditionEnum.SIX_MONTH.getCode()) {
                    mallCardPreDeDetailModel.setCustomNumber(6);
                    mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.CUSTOM_MONTH.getCode());
                } else if (item.getGradeTimeYearCondition() == GradeYearConditionEnum.NINE_MONTH.getCode()) {
                    mallCardPreDeDetailModel.setCustomNumber(9);
                    mallCardPreDeDetailModel.setGradeTimeYearCondition(GradeYearConditionEnum.CUSTOM_MONTH.getCode());
                }

                mallCardPreDeDetailModelsList.add(mallCardPreDeDetailModel);
            }
        }
        if (CollectionUtils.isEmpty(mallCardPreDeDetailModelsList)) {
            throw new BizException(MpBizCodeEnum.DATA_IS_NULL.getCode(), MpBizCodeEnum.DATA_IS_NULL.getDesc());
        }

        dto.setMallCardPreDeDetailList(mallCardPreDeDetailModelsList);

        //region res.Data 数据填充

        dto.setUserId(member.getUserId());
        dto.setRefId(user.getRefId());
        dto.setCardNo(member.getCardNo());
        dto.setMobile(member.getMobile());
        dto.setStartTime(mallCardPreDe.getStartTime());
        dto.setEndTime(mallCardPreDe.getEndTime());
        dto.setRunTime(mallCardPreDe.getRunTime());
        if (mallCardPreDe.getIsDe() == 1) {
            dto.setCardTypeAfterId(mallCardPreDe.getCardTypeAfterId());
            dto.setTitleAfter(mallCardPreDe.getTitleAfter());
            dto.setRemark(mallCardPreDe.getBizRemark());
        } else {
            dto.setCardTypeAfterId(mallCardPreDe.getCardTypeBeforeId());
            dto.setTitleAfter(mallCardPreDe.getTitleBefore());
            dto.setRemark("保级");
        }
        dto.setCardTypeBeforeId(mallCardPreDe.getCardTypeBeforeId());
        dto.setTitleBefore(mallCardPreDe.getTitleBefore());
        dto.setIsDe(mallCardPreDe.getIsDe());
        dto.setGradeChangeRuleId(mallCardPreDe.getGradeChangeRuleId());
        dto.setConditionValue(mallCardPreDe.getConditionValue());
        dto.setMallCardConditionValue(mallCardPreDe.getCurrentConditionValue());
        dto.setDeGradeCondition(mallCardPreDe.getDeGradeCondition());
        dto.setGradingPlannedSpeed("" + mallCardPreDe.getCurrentConditionValue().longValue() + "/" + mallCardPreDe.getConditionValue().longValue() + " " + getGradingPlannedSpeedStr(mallCardPreDe.getDeGradeCondition()) + "");


        return dto;
    }

    //region 添加保级记录

    /**
     * 添加保级记录
     *
     * @param request
     * @return
     */
    public BizResult addProtectionRecord(GetCardUpConditionRequest request) {
        BizResult bizResult = new BizResult();
        Project project = projectRepository.selectById(request.getProjectId());
        project = Optional.ofNullable(project).filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).orElseThrow();
        Member member = memberRepo.getNormalMember(project.getGroupId(), project.getMemberPoolId(), request.getUserId());
        if (member == null) {
            throw new BizException(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }
        List<MemberCardConfig> memberCardConfigList = memberCardConfigRepo.getMemberCardConfigList(project.getMemberPoolId());
        if (CollectionUtils.isEmpty(memberCardConfigList)) {
            throw new BizException(MemberCodeEnum.CARD_CONFIG_NOT_EXIST.getCode(), MemberCodeEnum.CARD_CONFIG_NOT_EXIST.getDesc());
        }
        MemberCardConfig memberCardConfig = memberCardConfigList.stream().filter(f -> f.getId().equals(member.getMemberCardConfigId())).findFirst().orElse(null);
        if (memberCardConfig == null) {
            throw new BizException(MemberCodeEnum.CARD_CONFIG_NOT_EXIST.getCode(), MemberCodeEnum.CARD_CONFIG_NOT_EXIST.getDesc());
        }
        LocalDateTime currentTime = LocalDateTime.now();
        mallCardDeSuper.addGradingGradeRecord(null, currentTime, memberCardConfig, member, "保级", false, 1, "", GradeChangeTypeEnum.MANUAL_ADJUST);
        MemberEntity member1 = MemberMapping.INSTANCE.toMemberEntity(member);
        memberPreDeTaskRepository.insertMallCardPreDeTask(member.getMemberPoolId(), member1, LocalDateTime.now(), LocalDateTime.now());
        return bizResult;
    }
    //endregion

    //region 获取升降级备注配置

    /**
     * 获取升降级备注配置
     *
     * @param request
     * @return
     */
    public BizResult<GradeCommentConfigDTO> getGradeCommentConfig(GetGradeCommentConfigRequest request) {
        Project project = projectRepository.getMallById(request.getProjectId());
        if (project == null || project.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return new BizResult(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }

        GradeCommentConfigDTO gradeCommentConfigDTO = new GradeCommentConfigDTO();

        MemberPoolConfig memberPoolConfig = memberPoolConfigRepository.selectByMemberPoolId(project.getMemberPoolId());
        if (memberPoolConfig == null) {
            gradeCommentConfigDTO.setIsOpenGradeComment(0);
            return new BizResult<>(gradeCommentConfigDTO);

        }
        //表示开启了升降级备注配置
        gradeCommentConfigDTO.setIsOpenGradeComment(memberPoolConfig.getIsOpenGradeComment());
        if (memberPoolConfig.getIsOpenGradeComment() != null && memberPoolConfig.getIsOpenGradeComment() == 1) {
            var commentList = gradeCommentConfigRepository.getMainList(project.getGroupId(), project.getMemberPoolId());
            if (commentList.size() == 0) {
                //虽然开启了开关，但是未正确配置备注内容，也应该支持用户手动去填写备注
                gradeCommentConfigDTO.setIsOpenGradeComment(0);
                return new BizResult<>(gradeCommentConfigDTO);

            }
            var list = GradeCommentMapping.INSTANCE.toDTOList(commentList);
            gradeCommentConfigDTO.setGradeCommentConfigItemDTOS(list);
        }


        return new BizResult<>(gradeCommentConfigDTO);
    }


    //endregion
}
