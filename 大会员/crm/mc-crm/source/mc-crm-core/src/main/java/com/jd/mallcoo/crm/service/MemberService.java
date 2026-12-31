package com.jd.mallcoo.crm.service;


import cn.hutool.core.util.StrUtil;
import cn.hutool.crypto.SecureUtil;
import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.TypeReference;
import com.jd.mallcoo.bizlock.aop.annotation.BizLock;
import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.business.UserBiz;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticContext;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticFactory;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticSuper;
import com.jd.mallcoo.crm.client.CrmRiskApi;
import com.jd.mallcoo.crm.client.vo.RiskCheckResult;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.code.api.RiskCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.sequence.AutoIncrementBiz;
import com.jd.mallcoo.crm.common.utils.ResultVOUtil;
import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.domain.BonusCenterEntity;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.objmapping.GradeRecordMapping;
import com.jd.mallcoo.crm.objmapping.MemberCardConfigMapping;
import com.jd.mallcoo.crm.objmapping.MemberMapping;
import com.jd.mallcoo.crm.objmapping.UserInfoMapping;
import com.jd.mallcoo.crm.openapi.contract.MergeMemberRequest;
import com.jd.mallcoo.crm.openapi.contract.RiskCheckRequest;
import com.jd.mallcoo.crm.openapi.contract.UpdateMemberCardLevelRequest;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.crm.repository.dao.ChangeMobileHistoryMapper;
import com.jd.mallcoo.crm.repository.dao.MemberMapper;
import com.jd.mallcoo.crm.repository.dao.UserInfoMapper;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.io.ResourceLoader;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.transaction.interceptor.TransactionAspectSupport;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class MemberService {

    @Autowired
    private GroupRepository groupRepo;
    @Autowired
    private ProjectRepository projectRepo;
    @Resource
    private MemberMapper memberMapper;
    @Resource
    private UserInfoMapper userInfoMapper;
    @Resource
    private ChangeMobileHistoryMapper changeMobileHistoryMapper;
    @Autowired
    private UserRepository userRepo;
    @Autowired
    private UserInfoRepository userInfoRepository;
    @Autowired
    private GradeRecordRepository gradeRecordRepository;
    @Autowired
    private MemberCardConfigRepository memberCardConfigRepo;
    @Autowired
    private MemberRepository memberRepo;
    @Autowired
    private BizStatusHistoryRepository bizStatusHistoryRepository;
    @Autowired
    private BonusRepository bonusRepo;
    @Autowired
    private MemberPoolConfigRepository memberPoolConfigRepository;
    @Autowired
    private UserLogoutHistoryRepository userLogoutHistoryRepos;
    @Autowired
    private UserBiz userBiz;
    @Autowired
    private AutoIncrementBiz autoIncrementBiz;
    @Autowired
    private MessageKeeperContext messageKeeperContext;

    @Autowired
    private ResourceLoader resourceLoader;

    @Autowired
    private BonusTacticFactory bonusTacticFactory;
    @Autowired
    private BonusTacticContext bonusTacticContext;

    @Autowired
    private MemberService self;
    @Autowired
    private MemberPreDeTaskRepository memberPreDeTaskRepository;
    @Autowired
    private CrmRiskApi crmRiskApi;
    @Autowired
    private MemberUpDeTaskRepository memberUpDeTaskRepository;
    @Autowired
    private UserActiveRepository userActiveRepository;
    @Autowired
    private ChangeMobileHistoryRepository changeMobileHistoryRepository;

    private static final Logger logger = LoggerFactory.getLogger(MemberService.class);

    public String getCardNo(int cardNoLength, Long memberPoolId) {
        String result;
        String startNoStr = String.format("{0:%s}", StringUtils.repeat("0", cardNoLength));
        long cardNo = autoIncrementBiz.getCardNo(memberPoolId);
        String cardNoStr = String.valueOf(cardNo);
        if (cardNoStr.length() < startNoStr.length()) {
            String cardFormat = "%0" + cardNoLength + "d";
            result = String.format(cardFormat, cardNo);
        } else {
            result = cardNoStr;
        }
        return result;
    }

    public boolean addBonus(Member member, Project project) {
        if (project.getBonusPoolId() == null || project.getBonusPoolId() <= 0) {
            //fix_20230625: 项目积分业务池未配置情况下，可激活会员，会员可用积分列表展示积分池id=0，出现异常数据问题
            return false;
        }
        var bonushas = bonusRepo.getUserBonus(project.getBonusPoolId(), member.getUserId());
        if (bonushas == null) {
            Bonus bonusEntity = new Bonus();
            bonusEntity.setGroupId(member.getGroupId());
            bonusEntity.setBonusPoolId(project.getBonusPoolId());
            bonusEntity.setUserId(member.getUserId());
            bonusEntity.setBonus(BigDecimal.ZERO);
            bonusEntity.setTotalBonus(BigDecimal.ZERO);
            return bonusRepo.addOne(bonusEntity);
        } else {
            return true;
        }

    }

    //@StopDuplicateSubmitAop(prefix = "register", keys = {"projectId", "mobile"})
    @BizLock(nameTemplate = {"request.projectId", "request.mobile"})
    public MemberDTO register(RegisterRequest request) {
        MemberDTO dto = new MemberDTO();
        Project project = projectRepo.selectById(request.getProjectId());
        if (project == null) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_EXIST);
        }
        if (project.getBonusPoolId() == null || project.getBonusPoolId() <= 0) {
            throw new BizException(BizCodeEnum.BONUS_POOL_NOT_EXIST);
        }

        MemberCardConfig memberCardConfig = null;
        if (request.getMemberCardConfigId() > 0) {
            memberCardConfig = memberCardConfigRepo.getById(request.getMemberCardConfigId());
            if (memberCardConfig == null || !Objects.equals(memberCardConfig.getMemberPoolId(), project.getMemberPoolId())) {
                throw new BizException(MemberCodeEnum.CARD_CONFIG_NOT_EXIST);
            }
        } else {
            List<MemberCardConfig> memberCardConfigs = memberCardConfigRepo.selectByMemberPoolId(project.getMemberPoolId());
            if (CollectionUtils.isEmpty(memberCardConfigs)) {
                throw new BizException(MemberCodeEnum.CARD_CONFIG_NOT_EXIST);
            }
            memberCardConfig = memberCardConfigs.stream().filter(p -> p.getIsDefault() == 1).findFirst().orElse(null);
            if (memberCardConfig == null) {
                memberCardConfig = memberCardConfigs.stream().filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).sorted(Comparator.comparing(MemberCardConfig::getCardLevel)).findFirst().orElseThrow();
            }
        }
        Long dataSource = request.getDataSource() == null ? DataSourceEnum.WEB.getCode() : request.getDataSource();
        List<User> users = userRepo.selectUserByGroupIdAndMobile(project.getGroupId(), request.getMobile());
        User user = users.stream().filter(p -> p != null && p.getBizStatus() != BizStatusEnum.DELETED.getCode()).findFirst().orElse(null);
        Long userId = 0L;

        //region 风控判断
        RiskCheckRequest riskCheckRequest = new RiskCheckRequest();
        riskCheckRequest.setActionTime(LocalDateTime.now());
        riskCheckRequest.setGroupId(project.getGroupId());
        riskCheckRequest.setProjectId(project.getId());
        riskCheckRequest.setUserAction(1);
        riskCheckRequest.setUserId(user == null ? 0 : user.getId());
        riskCheckRequest.setMobile(request.getMobile());
        //调用风控中心异常检查接口
        ResultVO<BizResult<RiskCheckResult>> riskCheckResult = crmRiskApi.riskCheck(riskCheckRequest);
        RiskCheckResult riskCheckResultData = ResultVOUtil.getData(riskCheckResult);
        if (riskCheckResultData != null && !riskCheckResultData.getUserActionPassed()) {
            var errorMsg = "黑名单用户不可以开通会员卡";
            if (!CollectionUtils.isEmpty(riskCheckResultData.getRiskRuleMsg())) {
                errorMsg += StringUtils.join(riskCheckResultData.getRiskRuleMsg(), "");
            }
            throw new BizException(RiskCodeEnum.RISK_ERROR.getCode(), errorMsg);
        }
        //endregion

        if (user == null) {
            User newUser = new User();
            newUser.setProjectId(request.getProjectId());
            newUser.setGroupId(project.getGroupId());
            newUser.setMobile(request.getMobile());
            newUser.setOriginSystem(request.getOriginSystem());
            newUser.setDataSource(dataSource);
            newUser.setBusinessSourceId(request.getBusinessSourceId());
            newUser.setBusinessSourceData(request.getBusinessSourceData());
            newUser.setCreater(request.getOperator());
            newUser.setCreaterId(request.getOperateId());
            newUser.setUpdater(request.getOperator());
            newUser.setUpdaterId(request.getOperateId());
            userRepo.insert(newUser);

            String refId = userRepo.updateRefId(newUser.getId());
            newUser.setRefId(refId);

            user = newUser;
        } else {
            if (user.getBizStatus() == BizStatusEnum.FREEZED.getCode()) {
                throw new BizException(BizCodeEnum.USER_FREEZ);
            }
            userId = user.getId();
        }
        if (user != null && StringUtils.isNotBlank(request.getOpenId())) {
            userBiz.updateUserSNSInfo(project.getGroupId(), project.getMemberPoolId(), user.getId(), request.getOpenId(), request.getSnsType());
        }
        List<Member> members = memberRepo.selectByGroupIdAndMemberPoolIdAndUserId(project.getGroupId(), project.getMemberPoolId(), user.getId());
        Member member = members.stream().filter(p -> p.getBizStatus() != BizStatusEnum.DELETED.getCode()).findFirst().orElse(null);
        Member newMember = null;
        if (member == null && memberCardConfig != null) {
            newMember = new Member();
            newMember.setProjectId(project.getId());
            newMember.setGroupId(project.getGroupId());
            newMember.setMemberPoolId(project.getMemberPoolId());
            newMember.setTitle(memberCardConfig.getTitle());
            newMember.setMemberCardConfigId(memberCardConfig.getId());
            newMember.setCardLevel(memberCardConfig.getCardLevel());
            newMember.setUserId(user.getId());
            newMember.setBusinessSourceId(request.getBusinessSourceId());
            newMember.setBusinessSourceData(request.getBusinessSourceData());
            newMember.setCreateTime(LocalDateTime.now());
            newMember.setMobile(user.getMobile());
            newMember.setDatasource(user.getDataSource());
            newMember.setOriginSystem(user.getOriginSystem());
            newMember.setCreater(request.getOperator());
            newMember.setCreaterId(request.getOperateId());
            newMember.setUpdater(request.getOperator());
            newMember.setUpdaterId(request.getOperateId());

            MemberPoolConfig memberPoolConfig = memberPoolConfigRepository.selectByMemberPoolId(project.getMemberPoolId());
            if (memberPoolConfig != null && memberPoolConfig.getIsCardnoDefault() != 1) {
                newMember.setCardNo(memberPoolConfig.getCardnoPre() + getCardNo(memberPoolConfig.getCardnoLength(), memberPoolConfig.getMemberPoolId()));
            } else {
                newMember.setCardNo(LocalDate.now().getYear() + getCardNo(10, project.getMemberPoolId()));
            }
            if (StringUtils.isNotBlank(request.getCardNo())) {
                checkCardNo(project.getGroupId(), project.getMemberPoolId(), request.getCardNo());
                newMember.setCardNo(request.getCardNo());
            }
            memberRepo.insert(newMember);
            member = newMember;


            addBonus(newMember, project);
            /**
             * 新用户积分奖励
             */
            BonusTacticSuper tacticSuper = bonusTacticFactory.handlerFactory(project.getId(), BonusActionEnum.NEW_USER, false, false);
            bonusTacticContext.initTacticSuper(tacticSuper);
            BonusCenterEntity bonusCenterEntity = new BonusCenterEntity();
            bonusCenterEntity.setGroupID(project.getGroupId());
            bonusCenterEntity.setBonusPoolID(project.getBonusPoolId());
            bonusCenterEntity.setProjectID(project.getId());
            bonusCenterEntity.setUserID(user.getId());
            bonusCenterEntity.setBonusAction(BonusActionEnum.NEW_USER);
            bonusCenterEntity.setRefId(user.getId().toString());
            bonusCenterEntity.setBonus(BigDecimal.ZERO);
            bonusCenterEntity.setCost(BigDecimal.ZERO);
            bonusTacticContext.bonusTactic(bonusCenterEntity);

            GradeRecord gradeRecord = new GradeRecord();
            gradeRecord.setCardNo(newMember.getCardNo());
            gradeRecord.setGradeType(GradeTypeEnum.UPGRADE.getCode());
            gradeRecord.setMemberId(newMember.getId());
            gradeRecord.setMemberPoolId(newMember.getMemberPoolId());
            gradeRecord.setGroupId(newMember.getGroupId());
            gradeRecord.setProjectId(newMember.getProjectId());
            gradeRecord.setMobile(user.getMobile());
            gradeRecord.setTitleBefore("");
            gradeRecord.setCardTypeBeforeId(0L);
            gradeRecord.setCardTypeAfterId(memberCardConfig.getId());
            gradeRecord.setTitleAfter(memberCardConfig.getTitle());
            gradeRecord.setUserId(member.getUserId());
            gradeRecord.setIsCreateCard(1);
            gradeRecord.setBonus(BigDecimal.ZERO);
            gradeRecord.setCreater(request.getOperator());
            gradeRecord.setCreaterId(request.getOperateId());
            gradeRecord.setUpdater(request.getOperator());
            gradeRecord.setUpdaterId(request.getOperateId());
            gradeRecordRepository.insert(gradeRecord, gradeRecord.getRemark());
        } else {
            if (member.getBizStatus() == BizStatusEnum.FREEZED.getCode()) {
                throw new BizException(MemberCodeEnum.MEMBER_FREEZED);
            }
        }
        UserInfo userInfo = null;
        userInfo = userBiz.updateUserInfo(project.getGroupId(), user.getId(), request.getUserInfo(), request.getOperateId(), request.getOperator(), null);
        if (userInfo != null) {
            dto.userInfo = JsonUtil.serialize(UserInfoMapping.INSTANCE.toDTO(userInfo));
        }

        if (newMember != null) {
            messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_REGISTER_EVENT)
                    .save(MessageBuilder.buildMemberRegisterEvent(user, member, userInfo));
        }

        userBiz.saveUserTags(project, user.getId(), request.getTagIdList());

        Bonus bonusEntity = bonusRepo.getBonus(member.getGroupId(), member.getMemberPoolId(), member.getUserId());
        dto.memberId = member.getId();
        dto.projectId = member.getProjectId();
        dto.groupId = member.getGroupId();
        dto.businessPoolId = member.getMemberPoolId();
        dto.userId = member.getUserId();
        dto.refId = user.getRefId();
        dto.cardLevel = member.getCardLevel();
        dto.cardNo = member.getCardNo();
        dto.cardTitle = member.getTitle();
        dto.memberCardConfigId = member.getMemberCardConfigId();
        dto.mobile = user.getMobile();
        dto.createTime = member.getCreateTime();
        if (bonusEntity != null) {
            dto.bonus = bonusEntity.getBonus();
        }
        dto.cardTitle = memberCardConfig.getTitle();
        dto.nickName = user.getNickName();
        dto.businessSourceId = member.getBusinessSourceId();
        dto.businessSourceData = member.getBusinessSourceData();
        dto.userId = user.getId();
        dto.bizStatus = user.getBizStatus();
        return dto;
    }

    private void checkCardNo(Long groupId, Long memberPoolId, String cardNo) {
        if (StringUtils.isEmpty(cardNo)) {
            return;
        }

        Member member = memberRepo.selectByCardNo(groupId, memberPoolId, cardNo);
        if (member != null) {
            throw new BizException(MpBizCodeEnum.CARD_NO_EXISTS_IN_MEMBER_POOL);
        }

        MemberPoolConfig memberPoolConfig = memberPoolConfigRepository.selectByMemberPoolId(memberPoolId);
        if (memberPoolConfig == null) {
            int minNumber = 2000;
            int maxNumber = 2100;
            String yzCardNo = cardNo;
            if (cardNo.length() > 4) {
                yzCardNo = cardNo.substring(0, 4);
            }

            try {
                long cardNoNumber = Long.parseLong(yzCardNo);
                if (cardNoNumber >= minNumber && cardNoNumber <= maxNumber) {
                    throw new BizException(MpBizCodeEnum.CARD_NO_PRE_REPEAT_WITH_SYSTEM);
                }
            } catch (NumberFormatException e) {
                // do nothing
            }
        } else {
            if (memberPoolConfig.getIsCardnoDefault().equals(0)) {
                String cardNoPre = memberPoolConfig.getCardnoPre();
                if (cardNo.length() >= cardNoPre.length() && cardNoPre.equals(cardNo.substring(0, cardNoPre.length()))) {
                    throw new BizException(MpBizCodeEnum.CARD_NO_PRE_REPEAT_WITH_SYSTEM);
                }
            }
        }
    }

    public boolean updateMember(UpdateMemberRequest request) {
        if (request.projectId <= 0 && request.userId <= 0) {
            return false;
        }

        if (request.status != null && request.status != BizStatusEnum.FREEZED.getCode()
                && request.status != BizStatusEnum.NORMAL.getCode()) {
            return false;
        }

        Project project = getProjectById(request.projectId);
        User user = userRepo.selectByIdAndGroupId(request.userId, project.getGroupId());
        user = Optional.ofNullable(user).filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).orElseThrow(() -> {
            throw new BizException(BizCodeEnum.USER_NOT_NORMAL);
        });
        Member member = null;
        BizStatusHistory history = null;
        GradeRecord gradeRecord = null;
        List<Member> members = memberRepo.selectByGroupIdAndMemberPoolIdAndUserId(project.getGroupId(), project.getMemberPoolId(), user.getId());
        member = members.stream().filter(p -> p != null && p.getBizStatus() != BizStatusEnum.DELETED.getCode()).findFirst().orElse(null);

        if (request.memberCardConfigId != null && request.memberCardConfigId > 0) {
            MemberCardConfig memberCardConfig = memberCardConfigRepo.getByIdAndMemberPoolId(request.memberCardConfigId, project.getMemberPoolId());
            memberCardConfig = Optional.ofNullable(memberCardConfig).filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode())
                    .orElseThrow(() -> new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_NOT_EXISTS));
            if (member == null) {
                throw new BizException(MemberCodeEnum.MEMBER_NOT_EXIST);
            }
            MemberCardConfig cardConfig = memberCardConfigRepo.getById(member.getMemberCardConfigId());
            cardConfig = Optional.ofNullable(cardConfig).orElseThrow(() -> new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_NOT_EXISTS));

            Member updateCondition = new Member();
            updateCondition.setId(member.getId());
            updateCondition.setMemberCardConfigId(memberCardConfig.getId());
            updateCondition.setTitle(memberCardConfig.getTitle());

            if (request.status != null && request.status != BizStatusEnum.DELETED.getCode() && request.status.intValue() != member.getBizStatus().intValue()) {
                updateCondition.setBizStatus(request.status);
                updateCondition.setLogicId(request.status == BizStatusEnum.NORMAL.getCode() ? 0L : member.getId());
                history = new BizStatusHistory();
                history.setGroupId(member.getGroupId());
                history.setProjectId(member.getProjectId());
                history.setBusId(member.getId().toString());
                history.setBusStatus(request.status);
                history.setBusType(BusinessTypeEnum.MEMBER.getCode());
                history.setRemark(request.remark);
                history.setCreater(request.operator);
                history.setCreaterId(request.operateId);
                history.setUpdater(request.operator);
                history.setUpdaterId(request.operateId);
                bizStatusHistoryRepository.insert(history);
            }
            memberRepo.updateById(updateCondition);
            if (memberCardConfig.getCardLevel().intValue() != cardConfig.getCardLevel() && memberCardConfig.getId().longValue() != member.getMemberCardConfigId()) {
                if (request.businessType == null || request.businessType == 0) {
                    request.businessType = 7;
                }
                gradeRecord = new GradeRecord();
                if (memberCardConfig.getCardLevel().intValue() > cardConfig.getCardLevel().intValue()) {
                    gradeRecord.setGradeType(GradeTypeEnum.UPGRADE.getCode());
                } else {
                    gradeRecord.setGradeType(GradeTypeEnum.DEGRADE.getCode());
                }

                int myGradeChangeType = GradeChangeTypeEnum.MANUAL_ADJUST.getCode();
                if (request.gradeChangeType == 1) {
                    myGradeChangeType = GradeChangeTypeEnum.AUTO_GRADE.getCode();
                } else if (request.gradeChangeType == 2) {
                    myGradeChangeType = GradeChangeTypeEnum.MANUAL_ADJUST.getCode();
                }
                gradeRecord.setGroupId(project.getGroupId());
                gradeRecord.setProjectId(project.getId());
                gradeRecord.setMemberPoolId(project.getMemberPoolId());
                gradeRecord.setCardNo(member.getCardNo());
                gradeRecord.setMobile(user.getMobile());
                gradeRecord.setIsHandAdjustment(0);
                gradeRecord.setCardTypeBeforeId(member.getMemberCardConfigId());
                gradeRecord.setTitleBefore(member.getTitle());
                gradeRecord.setCardTypeAfterId(memberCardConfig.getId());
                gradeRecord.setTitleAfter(memberCardConfig.getTitle());
                gradeRecord.setUserId(member.getUserId());
                Bonus bonus = bonusRepo.getBonus(member.getGroupId(), member.getMemberPoolId(), member.getUserId());
                if (bonus != null) {
                    gradeRecord.setBonus(bonus.getBonus());
                } else {
                    gradeRecord.setBonus(BigDecimal.ZERO);
                }
                gradeRecord.setMemberId(member.getId());
                gradeRecord.setRemark(request.gradeRecordRemark);
                gradeRecord.setGradeChangeType(myGradeChangeType);
                gradeRecord.setUpdater(request.operator);
                gradeRecord.setCreater(request.operator);
                gradeRecord.setTriggerProjectId(request.projectId);
                gradeRecord.setBusinessType(request.businessType);
                gradeRecord.setBusinessName(request.businessName);
                gradeRecord.setBusinessParameter(request.businessParameter);
                gradeRecordRepository.insert(gradeRecord, gradeRecord.getRemark());
            }
            member.setMemberCardConfigId(memberCardConfig.getId());
            member.setTitle(memberCardConfig.getTitle());
            MemberEntity member1 = MemberMapping.INSTANCE.toMemberEntity(member);
            memberPreDeTaskRepository.insertMallCardPreDeTask(member.getMemberPoolId(), member1, LocalDateTime.now(), LocalDateTime.now());
        } else {
            if (member != null && request.status != null && request.status != BizStatusEnum.DELETED.getCode() && request.status.intValue() != member.getBizStatus()) {
//                List<Member> members = memberRepo.selectByGroupIdAndMemberPoolIdAndUserId(project.getGroupId(), project.getMemberPoolId(), user.getId());
                member = members.stream().findFirst().orElse(null);
                if (member != null) {
                    history = new BizStatusHistory();
                    history.setRemark(request.remark);
                    history.setBusId(member.getId().toString());
                    history.setProjectId(member.getProjectId());
                    history.setBusStatus(request.status);
                    history.setBusType(BusinessTypeEnum.MEMBER.getCode());
                    history.setGroupId(member.getGroupId());
                    history.setCreater(request.operator);
                    history.setCreaterId(request.operateId);
                    history.setUpdater(request.operator);
                    history.setUpdaterId(request.operateId);
                }
                memberRepo.updateStatus(member.getId(), request.status);
                bizStatusHistoryRepository.insert(history);
                member.setBizStatus(request.status);

                messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_STATE_CHANGE_EVENT).save(MessageBuilder.buildMemeberStateChangeEvent(member, request.operateId, request.operator, request.remark));

                MemberEntity member1 = MemberMapping.INSTANCE.toMemberEntity(member);
                memberPreDeTaskRepository.insertMallCardPreDeTask(member.getMemberPoolId(), member1, LocalDateTime.now(), LocalDateTime.now());
            }
        }

        if (member != null) {
            //apiInvokeTaskBiz.addMemberAddOrUpdateMsg(member);
            if (gradeRecord != null) {
                messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_GRADE_CHANGE_EVENT).save(MessageBuilder.buildGradeChangeEvent(member.getUserId(), gradeRecord));
            }
        }

        /**
         * 用户资料维护
         */
        if (StringUtils.isNotBlank(request.userInfo) && !"{}".equals(request.userInfo)) {
            UserInfo userInfo = userBiz.updateUserInfo(user.getGroupId(), user.getId(), request.userInfo, request.operateId, request.operator, request.modifySource);
            if (userInfo != null) {
                messageKeeperContext.getKeeper(MessageTypeEnum.USERINFO_CHANGE_EVENT).save(MessageBuilder.buildUserInfoUpdateEvent(request.projectId, user.getMobile(), userInfo));
            }
        }

        if (StringUtils.isNotBlank(request.openId)) {
            userBiz.updateUserSNSInfo(user.getGroupId(), user.getProjectId(), user.getId(), request.openId, request.snsType);
        }
        userBiz.saveUserTags(project, user.getId(), request.tagIdList);

        return true;
    }

    public boolean updateUserInfo(UpdateUserInfoRequest request) {
        User user = userRepo.getUserById(request.getUserId());
        if (user == null || user.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.USER_NOT_EXISTS);
        }

        /**
         * 用户资料维护
         */
        if (StringUtils.isNotBlank(request.getUserInfo())) {
            UserInfo userInfo = userBiz.updateUserInfo(request.getGroupId(), request.getUserId(), request.getUserInfo(), request.getOperateId(), request.getOperator(), request.getModifySource());
            if (userInfo != null) {
                Long projectId = request.getProjectId() != null ? request.getProjectId() : user.getProjectId();
                messageKeeperContext.getKeeper(MessageTypeEnum.USERINFO_CHANGE_EVENT).save(MessageBuilder.buildUserInfoUpdateEvent(projectId, user.getMobile(), userInfo));
            }
        }

        return true;
    }

    private User findUser(long userId, long groupId, String mobile) {
        User user = null;
        if (userId > 0) {
            user = userRepo.selectByIdAndGroupId(userId, groupId);
        } else {
            List<User> users = userRepo.selectUserByGroupIdAndMobile(groupId, mobile);
            user = users.stream().filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).findFirst().orElse(null);
//            if (!CollectionUtils.isEmpty(users)) {
//                user = users.get(0);
//            }
        }
        if (user == null) {
            throw new BizException(BizCodeEnum.USER_NOT_EXIST);
        }
        if (user.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            throw new BizException(BizCodeEnum.USER_NOT_NORMAL);
        }
        return user;
    }

    public MemberEntity getMemberCore(long userId, long projectId, String mobile) {
        if (userId <= 0 && StringUtils.isBlank(mobile)) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }
        Project project = projectRepo.selectById(projectId);
        if (project == null) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_EXIST);
        }

        User user = findUser(userId, project.getGroupId(), mobile);

        MemberEntity memberEntity = null;
        List<MemberEntity> members = memberMapper.joinSelectByMemberPoolIdAndUserIdAndBonusPoolId(project.getMemberPoolId(), user.getId(), project.getBonusPoolId());
        if (userId > 0) {
            members = members.stream().filter(p -> p.getBizStatus() != BizStatusEnum.DELETED.getCode()).collect(Collectors.toList());
            if (members.size() == 1) {
                memberEntity = members.get(0);
            } else {
                memberEntity = members.stream().filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).findFirst().orElse(null);
            }
        } else {
            memberEntity = members.stream().filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).findFirst().orElse(null);
        }
        if (memberEntity != null) {
            memberEntity.setRefId(user.getRefId());
        }
        return memberEntity;
    }

    public BizResult<MemberDTO> getMember(GetMemberRequest request) {
        BizResult<MemberDTO> res = new BizResult<>();
        if (request.getUserId() <= 0 && StringUtils.isBlank(request.getMobile())) {
            return res;
        }
        MemberEntity memberEntity = getMemberCore(request.getUserId(), request.getProjectId(), request.getMobile());
        if (memberEntity == null) {
            return res;
        }
        MemberDTO memberDTO = MemberMapping.INSTANCE.toDTO(memberEntity);
        res.setData(memberDTO);
        return res;
    }

    public BizResult<MemberWithUserInfoDTO> getMember(GetMemberWithUserInfoRequest request) {
        BizResult<MemberWithUserInfoDTO> result = new BizResult<>();
        MemberEntity memberEntity = getMemberCore(request.getUserId(), request.getProjectId(), request.getMobile());
        if (memberEntity == null) {
            return result;
        }
        MemberWithUserInfoDTO dto = MemberMapping.INSTANCE.toMemberWithUserInfoDTO(memberEntity);
        dto.applyTime = memberEntity.getCreateTime();
        dto.status = memberEntity.getBizStatus();
        result.data = dto;
        UserInfo userInfo = userInfoRepository.getByUserIdAndGroupId(memberEntity.getUserId(), memberEntity.getGroupId());
        if (userInfo != null) {
            setBirthYear(userInfo);
            UserInfoDTO userInfoDTO = UserInfoMapping.INSTANCE.toDTO(userInfo);
            dto.userInfo = JsonUtil.serialize(userInfoDTO);
        }
        return result;
    }

    private void setBirthYear(UserInfo userInfo) {
        if (userInfo != null) {
            Integer birthYear = userInfo.getBirthYear();
            if (birthYear == null) {
                LocalDate birthday = userInfo.getBirthday();
                Integer age = userInfo.getAge();
                if (birthday != null) {
                    userInfo.setBirthYear(birthday.getYear());
                } else if (age != null && age > 0) {
                    userInfo.setBirthYear(LocalDate.now().minusYears(age).getYear());
                }
            }
        }
    }

    public BizResult<Boolean> logOff(LogOffMemberRequest request) {
        BizResult<Boolean> result = new BizResult<>();
        Project project = projectRepo.selectById(request.getProjectId());
        if (project == null || project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_EXIST);
        }
        User user = userRepo.getUserById(request.getUserId());
        user = Optional.ofNullable(user).filter(p -> p != null).orElseThrow(() -> {
            throw new BizException(BizCodeEnum.USER_NOT_EXIST);
        });

        //仅注销会员池下(而不是集团下),logOffType==1表示仅注销项目所属会员池下的所有会员卡，默认是全部注销会员卡
        boolean onlyMemberPool=request.getLogOffType()==1;

        List<Member> members=new ArrayList<>();
        if(onlyMemberPool){
            members = memberRepo.selectByGroupIdAndMemberPoolIdAndUserId(project.getGroupId(),project.getMemberPoolId(), user.getId());
        }else {
            members = memberRepo.getByGroupIdAndUserId(project.getGroupId(), user.getId());
        }
        members = members.stream().filter(p -> p.getBizStatus() != BizStatusEnum.DELETED.getCode()).collect(Collectors.toList());

        //2025-07-23: 会员不存在时，当logOffType==2时，需要注销user数据
        /*if (CollectionUtils.isEmpty(members)) {
            throw new BizException(MemberCodeEnum.MEMBER_NOT_EXIST);
        }*/

        List<Long> memberIds = members.stream().map(p -> p.getId()).collect(Collectors.toList());
        Boolean delFlag;
        UserLogoutHistory history = new UserLogoutHistory();
        //if (request.getLogOffType() == 0) {
        //    delFlag = self.logoutCore(user.getId(), memberIds, project.getGroupId());
        //    history.setLogoutWay(1);
        //} else {
        //2023-04-12 注销时手机号MD5加密
        delFlag = self.deleteCore(user.getId(), memberIds, project.getGroupId(), user.getMobile(),onlyMemberPool);
        history.setLogoutWay(2);
//        try {
//            StringBuilder strAppend = new StringBuilder();
//            Files.readAllLines(Paths.get(resourceLoader.getResource("classpath:user-info.json").getFile().getAbsolutePath())).stream().forEach(p -> strAppend.append(p));
//            UserInfo userInfo = JSON.parseObject(strAppend.toString(), UserInfo.class);
//            userInfo.setUserId(user.getId());
//            userInfo.setGroupId(user.getGroupId());
//            userInfo.setUpdater("接口LogOutMember");
//            userInfo.setBizStatus(BizStatusEnum.DELETED.getCode());
//            LinkedHashMap<String, Object> map = JSON.parseObject(JSON.toJSONString(userInfo), new TypeReference<>() {
//            });
//            userInfoRepository.updateByUserId(user.getId(), map);
//
//        } catch (Exception ex) {
//            logger.error("logOffErr", ex);
//        }
        //}

        history.setGroupId(project.getGroupId());
        history.setProjectId(project.getId());
        history.setUserId(user.getId());
        history.setMobile(user.getMobile());
        history.setLogoutType(request.getLogOffType());
        userLogoutHistoryRepos.insert(history);

        if(members!=null && members.size()>0){
            for (var member : members) {
                MemberEntity member1 = MemberMapping.INSTANCE.toMemberEntity(member);
                memberPreDeTaskRepository.insertMallCardPreDeTask(member.getMemberPoolId(), member1, LocalDateTime.now(), LocalDateTime.now());
            }
        }

        result.data = delFlag;
        return result;
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean logoutCore(Long userId, List<Long> memberIds, Long groupId) {
        try {
            userRepo.deleteUser(userId);
            memberMapper.deleteMemberByIdAndGroupId(memberIds, groupId);
            userInfoMapper.deleteUserInfo(userId, groupId);
            bonusRepo.deleteBonus(userId);
            return true;
        } catch (Exception ex) {
            logger.error("deleteCore", ex);
            TransactionAspectSupport.currentTransactionStatus().setRollbackOnly();
            return false;
        }
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean deleteCore(Long userId, List<Long> memberIds, Long groupId, String mobile,boolean onlyMemberPool) {
        try {
            String md5Mobile = mobile;
            String temoMd5Mobile = SecureUtil.md5(mobile);
            if (StrUtil.isNotEmpty(temoMd5Mobile)) {
                md5Mobile = temoMd5Mobile.toUpperCase().substring(8, 24);
            }

            if(memberIds!=null && memberIds.size()>0) {
                memberMapper.deleteByIdAndGroupIdAndMd5Mobile(memberIds, groupId, md5Mobile);
            }

            if(!onlyMemberPool) {
                userRepo.deleteUserAndMd5Mobile(userId, md5Mobile);
                userInfoMapper.deleteUserInfo(userId, groupId);
                bonusRepo.deleteBonus(userId);
            }
            return true;
        } catch (Exception ex) {
            logger.error("deleteCoreErr", ex);
            TransactionAspectSupport.currentTransactionStatus().setRollbackOnly();
            return false;
        }
    }

    public List<MemberCardConfigDTO> getMemberCardConfigs(GetMemberCardConfigsRequest request) {
        Project project = projectRepo.selectById(request.projectId);
        if (project == null) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_EXIST);
        }
        List<MemberCardConfig> memberCardConfigs = memberCardConfigRepo.selectByMemberPoolId(project.getMemberPoolId());
        List<MemberCardConfigDTO> dtoList = MemberCardConfigMapping.INSTANCE.toDTO(memberCardConfigs);
        return dtoList;
    }

    private Project getProjectById(Long projectId) {
        Project project = projectRepo.selectById(projectId);
        project = Optional.ofNullable(project).filter(p -> p != null && p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).orElseThrow(() -> {
            throw new BizException(BizCodeEnum.PROJECT_NOT_NORMAL);
        });
        return project;
    }

    public boolean changeUserMobile(ChangeUserMobileRequest request) {
        if (request.groupId > 0L) {
            Organize organize = groupRepo.getById(request.groupId);
            organize = Optional.ofNullable(organize).filter(p -> p != null && p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).orElseThrow(() -> {
                throw new BizException(BizCodeEnum.ORGANIZE_NOT_EXIST);
            });
        }
        if (request.projectId > 0L) {
            Project project = projectRepo.selectById(request.projectId);
            project = Optional.ofNullable(project).filter(p -> p.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())).orElseThrow(() -> {
                throw new BizException(BizCodeEnum.PROJECT_NOT_NORMAL);
            });
            request.groupId = project.getGroupId();
        }
        if (request.groupId <= 0L && request.projectId <= 0L) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }
        User oldUser = userRepo.selectByIdAndGroupId(request.userId, request.groupId);
        if (oldUser == null || oldUser.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException(BizCodeEnum.USER_NOT_EXIST);
        }
        List<User> users = userRepo.selectUserByGroupIdAndMobile(request.groupId, request.mobile);
        User user = users.stream().filter(p -> p.getBizStatus() != BizStatusEnum.DELETED.getCode()).findFirst().orElse(null);
        if (user != null) {
            throw new BizException(MemberCodeEnum.MOBILE_IS_REGISTERED);
        }
        boolean updateSuccess = self.updateMobile(request.userId, request.groupId, request.mobile, request.modifyUserId, request.modifyUserName);
        List<Member> members = memberRepo.getByGroupIdAndUserId(request.groupId, request.userId);
        for (Member member : members) {
            messageKeeperContext.getKeeper(MessageTypeEnum.MOBILE_CHANGE_EVENT).save(MessageBuilder.buildMobileChangeEvent(member, oldUser.getMobile()));
            //apiInvokeTaskBiz.addMemberAddOrUpdateMsg(member);
        }
        ChangeMobileHistory history = new ChangeMobileHistory();
        history.setGroupId(request.groupId);
        history.setProjectId(request.projectId);
        history.setUserId(request.userId);
        history.setOldMobile(oldUser.getMobile());
        history.setNewMobile(request.mobile);
        history.setRemark(updateSuccess ? "成功" : "失败");
        history.setCreaterId(request.modifyUserId);
        history.setCreater(request.modifyUserName);
        history.setUpdaterId(request.modifyUserId);
        history.setUpdater(request.modifyUserName);
        changeMobileHistoryMapper.insert(history);
        return updateSuccess;
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean updateMobile(long userId, long groupId, String mobile, Long modifyUserId, String modifyUserName) {
        try {
            userRepo.updateMobile(userId, mobile, modifyUserId, modifyUserName);
            memberRepo.updateMobile(userId, groupId, mobile, modifyUserId, modifyUserName);
            return true;
        } catch (Exception ex) {
            logger.error("updateMobileErr", ex);
            TransactionAspectSupport.currentTransactionStatus().setRollbackOnly();
            return false;
        }
    }

    public List<GradeRecordDTO> getGradeRecordList(GetGradeRecordsRequest request) {
        Project project = getProjectById(request.projectId);
        User user = userRepo.selectByIdAndGroupId(request.userId, project.getGroupId());
        if (user == null || user.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            throw new BizException(BizCodeEnum.USER_NOT_NORMAL);
        }
        List<GradeRecord> gradeRecords = gradeRecordRepository.getByMemberPoolIdAndUserId(project.getMemberPoolId(), user.getId());
        //排除开卡生成的 GradeRecord
        gradeRecords.removeIf(t -> t.getIsCreateCard() == 1);
        List<GradeRecordDTO> dtoList = GradeRecordMapping.INSTANCE.toDTO(gradeRecords);
        return dtoList;
    }

    public boolean changeUserMobileCheck(ChangeUserMobileCheckRequest request) {
        Organize organize = groupRepo.getById(request.groupId);
        Optional.ofNullable(organize).filter(p -> p != null && p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).orElseThrow(() -> {
            throw new BizException(BizCodeEnum.ORGANIZE_NOT_EXIST);
        });
        List<User> users = userRepo.selectUserByGroupIdAndMobile(request.groupId, request.mobile);
        boolean present = users.stream().filter(p -> p.getBizStatus() != BizStatusEnum.DELETED.getCode()).findFirst().isPresent();
        if (present) {
            throw new BizException(MemberCodeEnum.MOBILE_IS_REGISTERED);
        }
        return true;
    }

    /**
     * 调整会员等级
     *
     * @param request
     * @return
     */
    public BizResult changeMemberLevel(ChangeMemberLevelRequest request) {
        // 参数校验
        Organize group = groupRepo.getById(request.getGroupId());
        if (group == null || group.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS);
        }
        Project project = projectRepo.selectById(request.getProjectId());
        if (project == null || project.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
        }
        Member member = memberRepo.getById(request.getMemberId());
        if (member == null || member.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.MEMBER_NOT_EXISTS);
        }
        MemberCardConfig memberCardConfig = memberCardConfigRepo.getById(request.getMemberCardConfigId());
        if (memberCardConfig == null || memberCardConfig.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_NOT_EXISTS);
        }
        if (Objects.equals(member.getMemberCardConfigId(), request.getMemberCardConfigId())) {
            throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_IS_ALREAY);
        }
        Bonus bonus = bonusRepo.getBonus(member.getGroupId(), project.getBonusPoolId(), member.getUserId());
        if (bonus == null || bonus.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.BONUS_NOT_EXISTS);
        }

        GradeRecord gradeRecord = buildGradeRecord(request, member, memberCardConfig, bonus);

        self.changeMemberLevelCore(request, member, memberCardConfig, gradeRecord);

        messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_GRADE_CHANGE_EVENT).save(MessageBuilder.buildGradeChangeEvent(member.getUserId(), gradeRecord));

        return new BizResult();
    }

    @Transactional(rollbackFor = Exception.class)
    public void changeMemberLevelCore(ChangeMemberLevelRequest request, Member member, MemberCardConfig memberCardConfig, GradeRecord gradeRecord) {
        // 生成会员升降级记录
        gradeRecordRepository.insert(gradeRecord, gradeRecord.getRemark());

        // 修改会员等级
        buildMember(request, member, memberCardConfig);
        memberRepo.updateById(member);

        // 插入升级计算任务
        if (request.isTriggerUpDeTask()) {
            MemberUpdeTask memberUpdeTask = buildMemberUpdeTask(request, member);
            memberUpDeTaskRepository.insert(memberUpdeTask);
        }
    }

    private MemberUpdeTask buildMemberUpdeTask(ChangeMemberLevelRequest request, Member member) {
        LocalDateTime now = LocalDateTime.now();
        MemberUpdeTask memberUpdeTask = new MemberUpdeTask();
        memberUpdeTask.setGroupId(request.getGroupId());
        memberUpdeTask.setMemberPoolId(member.getMemberPoolId());
        memberUpdeTask.setProjectId(request.getProjectId());
        memberUpdeTask.setUserId(member.getUserId());
        memberUpdeTask.setConsumeBonusId(0L);
        memberUpdeTask.setUpdeTaskType(UpDeTaskTypeEnum.NORMAL.getCode());
        memberUpdeTask.setOrderTime(now);
        memberUpdeTask.setCalculateTime(now);
        memberUpdeTask.setCreaterId(request.getOperatorId());
        memberUpdeTask.setCreater(request.getOperatorName());
        memberUpdeTask.setUpdaterId(request.getOperatorId());
        memberUpdeTask.setUpdater(request.getOperatorName());
        memberUpdeTask.setRefid("");
        return memberUpdeTask;
    }

    private void buildMember(ChangeMemberLevelRequest request, Member member, MemberCardConfig memberCardConfig) {
        member.setCardLevel(memberCardConfig.getCardLevel());
        member.setTitle(memberCardConfig.getTitle());
        member.setMemberCardConfigId(memberCardConfig.getId());
        member.setUpdaterId(request.getOperatorId());
        member.setUpdater(request.getOperatorName());
    }

    private GradeRecord buildGradeRecord(ChangeMemberLevelRequest request, Member member, MemberCardConfig memberCardConfig, Bonus bonus) {
        int gradeType = GradeTypeEnum.GRADING.getCode();
        if (memberCardConfig.getCardLevel() > member.getCardLevel()) {
            gradeType = GradeTypeEnum.UPGRADE.getCode();
        } else if (memberCardConfig.getCardLevel() < member.getCardLevel()) {
            gradeType = GradeTypeEnum.DEGRADE.getCode();
        }
        GradeRecord gradeRecord = new GradeRecord();
        gradeRecord.setGroupId(request.getGroupId());
        gradeRecord.setProjectId(request.getProjectId());
        gradeRecord.setMemberPoolId(member.getMemberPoolId());
        gradeRecord.setGradeType(gradeType);
        gradeRecord.setCardNo(member.getCardNo());
        gradeRecord.setUserId(member.getUserId());
        gradeRecord.setMemberId(member.getId());
        gradeRecord.setConsumeBonusId(0L);
        gradeRecord.setMobile(member.getMobile());
        gradeRecord.setIsCreateCard(0);
        gradeRecord.setTitleAfter(memberCardConfig.getTitle());
        gradeRecord.setCardTypeAfterId(memberCardConfig.getId());
        gradeRecord.setTitleBefore(member.getTitle());
        gradeRecord.setCardTypeBeforeId(member.getMemberCardConfigId());
        gradeRecord.setIsHandAdjustment(1);
        gradeRecord.setBonus(bonus.getBonus());
        gradeRecord.setIsRecalculateCreate(0);
        gradeRecord.setIsInvalid(0);
        gradeRecord.setRemark(request.getRemark());
        gradeRecord.setGradeChangeRuleId(0L);
        gradeRecord.setGradeChangeType(GradeChangeTypeEnum.MANUAL_ADJUST.getCode());
        gradeRecord.setStartTime(null);
        gradeRecord.setEndTime(null);
        gradeRecord.setCreaterId(request.getOperatorId());
        gradeRecord.setCreater(request.getOperatorName());
        gradeRecord.setUpdaterId(request.getOperatorId());
        gradeRecord.setUpdater(request.getOperatorName());
        gradeRecord.setTriggerProjectId(request.getProjectId());
        gradeRecord.setBusinessType(request.getBusinessType());
        gradeRecord.setBusinessName(request.getBusinessName());
        gradeRecord.setBusinessParameter(request.getBusinessParameter());
        return gradeRecord;
    }

    public BizResult<GradeRecordDTO> getLastGradeRecord(GetGradeRecordsRequest request) {
        Project project = getProjectById(request.projectId);
        User user = userRepo.selectByIdAndGroupId(request.userId, project.getGroupId());
        if (user == null || user.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            return new BizResult(BizCodeEnum.USER_NOT_NORMAL.getCode(), BizCodeEnum.USER_NOT_NORMAL.getDesc());
        }

        GradeRecord gradeRecord = gradeRecordRepository.getLastGradeRecord(project.getMemberPoolId(), user.getId());
        GradeRecordDTO dto = GradeRecordMapping.INSTANCE.toDTO(gradeRecord);
        return new BizResult<>(dto);
    }

    /**
     * 会员工具-调整会员等级
     *
     * @param request
     * @return
     */
    public BizResult<?> updateMemberCardLevel(UpdateMemberCardLevelRequest request) {
        // 检查参数
        Project project = projectRepo.selectById(request.getProjectId());
        if (project == null || project.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return new BizResult<>(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }
        Member member = memberRepo.getByProjectId(request.getProjectId(), request.getUserId());
        if (member == null) {
            return new BizResult<>(MpBizCodeEnum.MEMBER_NOT_EXISTS.getCode(), MpBizCodeEnum.MEMBER_NOT_EXISTS.getDesc());
        }
        MemberCardConfig positionMemberCardConfig = memberCardConfigRepo.getById(request.getPositionMemberCardConfigId());
        if (positionMemberCardConfig == null || positionMemberCardConfig.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return new BizResult<>(MpBizCodeEnum.MEMBER_CARD_CONFIG_NOT_EXISTS.getCode(), "要调整的会员等级不存在");
        }

        MemberCardConfig currentMemberCardConfig = memberCardConfigRepo.getById(member.getMemberCardConfigId());
        if (currentMemberCardConfig == null || currentMemberCardConfig.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return new BizResult<>(MpBizCodeEnum.MEMBER_CARD_CONFIG_NOT_EXISTS.getCode(), "当前会员的会员等级不存在");
        }

        //只升级&当前会员等级高于要调整的目标会员等级，无法调整
        if (request.getType() == 1 & currentMemberCardConfig.getCardLevel() > positionMemberCardConfig.getCardLevel()) {
            return new BizResult<>(MpBizCodeEnum.CHANGE_MEMBER_CARD_LEVEL_FAILED_CURRENT_GREATER.getCode(), MpBizCodeEnum.CHANGE_MEMBER_CARD_LEVEL_FAILED_CURRENT_GREATER.getDesc());
        }
        //只降级&当前会员等级低于要调整的目标会员等级，无法调整
        if (request.getType() == 2 & currentMemberCardConfig.getCardLevel() < positionMemberCardConfig.getCardLevel()) {
            return new BizResult<>(MpBizCodeEnum.CHANGE_MEMBER_CARD_LEVEL_FAILED_CURRENT_LESS.getCode(), MpBizCodeEnum.CHANGE_MEMBER_CARD_LEVEL_FAILED_CURRENT_LESS.getDesc());
        }

        BigDecimal bonusNumber = BigDecimal.ZERO;
        Bonus bonus = bonusRepo.getBonus(member.getGroupId(), member.getMemberPoolId(), member.getUserId());
        if (bonus != null) {
            bonusNumber = bonus.getBonus();
        }
        if (StringUtils.isEmpty(request.getOperator())) {
            request.setOperator("");
        }

        self.updateMemberCardLevelCore(project, member, positionMemberCardConfig, currentMemberCardConfig, bonusNumber, request.getOperateId(), request.getOperator());

        return new BizResult<>();
    }

    @Transactional(rollbackFor = Exception.class)
    public void updateMemberCardLevelCore(Project project, Member member, MemberCardConfig positionMemberCardConfig, MemberCardConfig currentMemberCardConfig, BigDecimal bonus, long updaterId, String updater) {
        // 插入等级变更记录
        GradeRecord gradeRecord = new GradeRecord();
        gradeRecord.setGroupId(project.getGroupId());
        gradeRecord.setProjectId(project.getId());
        gradeRecord.setMemberPoolId(project.getMemberPoolId());
        int gradeType = currentMemberCardConfig.getCardLevel() < positionMemberCardConfig.getCardLevel() ? 1 : 2;
        gradeRecord.setGradeType(gradeType);
        gradeRecord.setCardNo(member.getCardNo());
        gradeRecord.setUserId(member.getUserId());
        gradeRecord.setMemberId(member.getId());
        gradeRecord.setMobile(member.getMobile());
        gradeRecord.setIsCreateCard(0);
        gradeRecord.setTitleAfter(positionMemberCardConfig.getTitle());
        gradeRecord.setCardTypeAfterId(positionMemberCardConfig.getId());
        gradeRecord.setTitleBefore(currentMemberCardConfig.getTitle());
        gradeRecord.setCardTypeBeforeId(currentMemberCardConfig.getId());
        gradeRecord.setIsHandAdjustment(1);
        gradeRecord.setBonus(bonus);
        gradeRecord.setIsRecalculateCreate(0);
        gradeRecord.setIsInvalid(0);
        gradeRecord.setRemark("会员工具-批量调整会员等级");
        gradeRecord.setGradeChangeType(GradeChangeTypeEnum.MANUAL_ADJUST.getCode());
        gradeRecord.setTriggerProjectId(project.getId());
        gradeRecord.setBusinessType(7);
        gradeRecord.setBusinessName("会员工具-批量调整会员等级");
        gradeRecord.setBusinessParameter("");

        if (!StringUtils.isEmpty(updater)) {
            member.setUpdater(updater);
            gradeRecord.setUpdater(updater);
        }
        if (updaterId > 0) {
            member.setUpdaterId(updaterId);
            gradeRecord.setUpdaterId(updaterId);
        }
        gradeRecordRepository.insert(gradeRecord, gradeRecord.getRemark());

        member.setMemberCardConfigId(positionMemberCardConfig.getId());
        member.setCardLevel(positionMemberCardConfig.getCardLevel());
        member.setTitle(positionMemberCardConfig.getTitle());

        memberRepo.updateById(member);

        // 插入升级计算任务
        MemberUpdeTask memberUpdeTask = new MemberUpdeTask();
        LocalDateTime now = LocalDateTime.now();
        memberUpdeTask.setGroupId(project.getGroupId());
        memberUpdeTask.setMemberPoolId(member.getMemberPoolId());
        memberUpdeTask.setProjectId(project.getId());
        memberUpdeTask.setUserId(member.getUserId());
        memberUpdeTask.setConsumeBonusId(0L);
        memberUpdeTask.setUpdeTaskType(UpDeTaskTypeEnum.NORMAL.getCode());
        memberUpdeTask.setOrderTime(now);
        memberUpdeTask.setCalculateTime(now);
        memberUpdeTask.setCreater("会员工具-调整等级");
        memberUpdeTask.setUpdater("会员工具-调整等级");
        memberUpdeTask.setRefid("");
        memberUpDeTaskRepository.insert(memberUpdeTask);
    }

    /**
     * 会员工具-合并会员
     *
     * @param request
     * @return
     */
    public BizResult<MemberWithUserInfoDTO> mergeMember(MergeMemberRequest request) {
        BizResult<MemberWithUserInfoDTO> result = new BizResult<>();
        result.data = new MemberWithUserInfoDTO();

        Project project = projectRepo.getMallById(request.getProjectId());
        if (project == null || project.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return new BizResult<>(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }

        User user = getMergeUser(request, project.getGroupId());
        if (user == null) {
            if (StrUtil.isEmpty(request.getMobile())) {
                return new BizResult<>(CodeEnum.Error.getCode(), "手机号不能为空");
            }
            //用户不存在时，需要新建
            user = new User();
            user.setGroupId(project.getGroupId());
            user.setProjectId(project.getId());
            user.setMobile(request.getMobile());
            user.setDataSource((long) DataSourceEnum.MANAGEMENT_BACKSTAGE.getCode());
            user.setOriginSystem((long) OriginSystemEnum.MALLCOO.getCode());
            userRepo.insert(user);
            userRepo.updateRefId(user.getId());

            //写入后立即查询，建议查主库
            user = userRepo.getById(user.getId());

            UserActive userActive = new UserActive();
            userActive.setUserId(user.getId());
            userActive.setGroupId(project.getGroupId());
            userActive.setProjectId(project.getId());
            userActive.setActiveTime(LocalDateTime.now());
            userActiveRepository.insert(userActive);
        }

        //更新用户资料
        if (StrUtil.isNotBlank(request.getUserInfo()) && !"{}".equals(request.getUserInfo())) {
            UserInfo userInfo = userBiz.updateUserInfo(project.getGroupId(), user.getId(), request.getUserInfo(), 0L, "会员工具批量修改", 1);
            if (userInfo != null) {
                result.data.userInfo = JsonUtil.serialize(UserInfoMapping.INSTANCE.toDTO(userInfo));
            }
        } else {
            UserInfo userInfo = userInfoRepository.getByUserId(user.getId());
            result.data.userInfo = JsonUtil.serialize(UserInfoMapping.INSTANCE.toDTO(userInfo));
        }
        //更新手机号
        if (StrUtil.isNotEmpty(request.getMobile()) && !user.getMobile().equals(request.getMobile())) {
            User userByMobile = userRepo.getByMobile(project.getGroupId(), request.getMobile());
            if (userByMobile != null) {
                return new BizResult<>(MpBizCodeEnum.MEMBER_WITH_MOBILE_ALREADY_EXISTS.getCode(), MpBizCodeEnum.MEMBER_WITH_MOBILE_ALREADY_EXISTS.getDesc());
            }
            String oldMobile = user.getMobile();
            user.setMobile(request.getMobile());
            userRepo.updateById(user);

            ChangeMobileHistory changeMobileHistory = new ChangeMobileHistory();
            changeMobileHistory.setGroupId(project.getGroupId());
            changeMobileHistory.setProjectId(project.getId());
            changeMobileHistory.setUserId(user.getId());
            changeMobileHistory.setOldMobile(oldMobile);
            changeMobileHistory.setNewMobile(request.getMobile());
            changeMobileHistory.setRemark("会员工具-修改手机号");
            changeMobileHistoryMapper.insert(changeMobileHistory);
        }
        //更新状态
        //if (request.getBizStatus() != null && request.getBizStatus() > 0 && !Objects.equals(request.getBizStatus(), user.getBizStatus())) {
        //    user.setBizStatus(request.getBizStatus());
        //    userRepo.updateById(user);
        //    //插入状态变更记录
        //    BizStatusHistory userBizStatusHistory = new BizStatusHistory();
        //    userBizStatusHistory.setGroupId(project.getGroupId());
        //    userBizStatusHistory.setProjectId(project.getId());
        //    userBizStatusHistory.setBusId(user.getId().toString());
        //    userBizStatusHistory.setBusType(BusTypeEnum.USER.getCode());
        //    userBizStatusHistory.setBusStatus(request.getBizStatus());
        //    userBizStatusHistory.setRemark("会员工具-修改会员");
        //    bizStatusHistoryRepository.insert(userBizStatusHistory);
        //}

        Member member = memberRepo.getByProjectId(request.getProjectId(), user.getId());
        if (member == null) {
            member = createMergeMemberCore(request, project, user);
        } else {
            //更新手机号和会员卡号
            if (StrUtil.isNotEmpty(request.getCardNo())) {
                member.setCardNo(request.getCardNo());
            }
            if (StrUtil.isNotEmpty(request.getMobile())) {
                member.setMobile(request.getMobile());
            }
            memberRepo.updateById(member);
        }

        addBonus(member, project);

        //更新状态
        if (request.getBizStatus() != null && request.getBizStatus() > 0 && !Objects.equals(request.getBizStatus(), member.getBizStatus())) {
            member.setBizStatus(request.getBizStatus());
            member.setLogicId(request.getBizStatus() == BizStatusEnum.NORMAL.getCode() ? 0L : member.getId());
            memberRepo.updateById(member);
            //插入状态变更记录
            BizStatusHistory memberBizStatusHistory = new BizStatusHistory();
            memberBizStatusHistory.setGroupId(project.getGroupId());
            memberBizStatusHistory.setProjectId(project.getId());
            memberBizStatusHistory.setBusId(member.getId().toString());
            memberBizStatusHistory.setBusType(BusTypeEnum.MEMBER.getCode());
            memberBizStatusHistory.setBusStatus(request.getBizStatus());
            memberBizStatusHistory.setRemark("会员工具-修改会员");
            bizStatusHistoryRepository.insert(memberBizStatusHistory);
        }

        Bonus bonus = bonusRepo.getUserBonus(project.getBonusPoolId(), member.getUserId());
        result.data.bonus = bonus.getBonus().doubleValue();
        result.data.userId = user.getId();
        result.data.refId = user.getRefId();
        result.data.projectId = member.getProjectId();
        result.data.groupId = member.getGroupId();
        result.data.mobile = user.getMobile();
        result.data.cardTitle = member.getTitle();
        result.data.cardLevel = member.getCardLevel();
        result.data.cardNo = member.getCardNo();
        result.data.memberCardConfigId = member.getMemberCardConfigId();
        result.data.applyTime = user.getCreateTime();
        result.data.status = member.getBizStatus();
        result.data.datasource = user.getDataSource();

        return result;
    }

    private Member createMergeMemberCore(MergeMemberRequest request, Project project, User user) {
        Member member;
        List<MemberCardConfig> memberCardConfigs = memberCardConfigRepo.selectByMemberPoolId(project.getMemberPoolId());
        if (CollectionUtils.isEmpty(memberCardConfigs)) {
            throw new BizException(MemberCodeEnum.CARD_CONFIG_NOT_EXIST);
        }
        MemberCardConfig memberCardConfig = memberCardConfigs.stream().filter(p -> p.getIsDefault() == 1).findFirst().orElse(null);
        if (memberCardConfig == null) {
            memberCardConfig = memberCardConfigs.stream().filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).min(Comparator.comparing(MemberCardConfig::getCardLevel)).orElseThrow();
        }

        member = new Member();
        member.setGroupId(project.getGroupId());
        member.setMemberPoolId(project.getMemberPoolId());
        member.setUserId(user.getId());
        member.setMobile(user.getMobile());
        member.setProjectId(project.getId());
        member.setDatasource(user.getDataSource());
        member.setOriginSystem(user.getOriginSystem());
        member.setMemberCardConfigId(memberCardConfig.getId());
        member.setTitle(memberCardConfig.getTitle());
        member.setCardLevel(memberCardConfig.getCardLevel());

        if (StrUtil.isNotEmpty(request.getCardNo())) {
            member.setCardNo(request.getCardNo());
        } else {
            MemberPoolConfig memberPoolConfig = memberPoolConfigRepository.selectByMemberPoolId(project.getMemberPoolId());
            if (memberPoolConfig != null && memberPoolConfig.getIsCardnoDefault() != 1) {
                member.setCardNo(memberPoolConfig.getCardnoPre() + getCardNo(memberPoolConfig.getCardnoLength(), memberPoolConfig.getMemberPoolId()));
            } else {
                member.setCardNo(LocalDate.now().getYear() + getCardNo(10, project.getMemberPoolId()));
            }
        }

        memberRepo.insert(member);
        //写入后立即查询，建议查主库
        member = memberRepo.getById(member.getId());

        //addBonus(member, project);

        //插入等级变更记录
        GradeRecord gradeRecord = new GradeRecord();
        gradeRecord.setCardNo(member.getCardNo());
        gradeRecord.setGradeType(GradeTypeEnum.UPGRADE.getCode());
        gradeRecord.setMemberId(member.getId());
        gradeRecord.setMemberPoolId(member.getMemberPoolId());
        gradeRecord.setGroupId(member.getGroupId());
        gradeRecord.setProjectId(member.getProjectId());
        gradeRecord.setMobile(user.getMobile());
        gradeRecord.setTitleBefore("");
        gradeRecord.setCardTypeBeforeId(0L);
        gradeRecord.setCardTypeAfterId(memberCardConfig.getId());
        gradeRecord.setTitleAfter(memberCardConfig.getTitle());
        gradeRecord.setUserId(member.getUserId());
        gradeRecord.setIsCreateCard(1);
        gradeRecord.setBonus(BigDecimal.ZERO);
        gradeRecord.setCreater("会员工具");
        gradeRecord.setUpdater("会员工具");
        gradeRecordRepository.insert(gradeRecord,gradeRecord.getRemark());
        return member;
    }

    private User getMergeUser(MergeMemberRequest request, Long groupId) {
        User user;
        if (request.getUserId() != null && request.getUserId() > 0L) {
            user = userRepo.getUserById(request.getUserId());
        } else {
            user = userRepo.getByMobile(groupId, request.getMobile());
        }

        if (user != null && user.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return null;
        }

        return user;
    }

    private Member mergeMemberOfInsertUserMemberCore(MergeMemberRequest request, BizResult<MemberWithUserInfoDTO> result, Project project, User user, MemberPoolConfig memberPoolConfig, List<MemberCardConfig> memberCardConfigs) {
        userRepo.insert(user);

        UserInfo userInfo = userBiz.updateUserInfo(project.getGroupId(), user.getId(), request.getUserInfo(), 0L, "会员工具批量修改", 1);
        if (userInfo != null) {
            result.data.userInfo = JsonUtil.serialize(UserInfoMapping.INSTANCE.toDTO(userInfo));
        }

        UserActive userActive = new UserActive();
        userActive.setUserId(user.getId());
        userActive.setGroupId(project.getGroupId());
        userActive.setProjectId(project.getId());
        userActive.setActiveTime(LocalDateTime.now());
        userActiveRepository.insert(userActive);

        MemberCardConfig memberCardConfig = memberCardConfigs.stream().filter(p -> p.getIsDefault() == 1).findFirst().orElse(null);
        if (memberCardConfig == null) {
            memberCardConfig = memberCardConfigs.stream().filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).min(Comparator.comparing(MemberCardConfig::getCardLevel)).orElseThrow();
        }

        Member member = new Member();
        member.setGroupId(project.getGroupId());
        member.setMemberPoolId(project.getMemberPoolId());
        member.setUserId(user.getId());
        member.setMobile(user.getMobile());
        member.setProjectId(project.getId());
        member.setDatasource(user.getDataSource());
        member.setOriginSystem(user.getOriginSystem());
        member.setMemberCardConfigId(memberCardConfig.getId());
        member.setTitle(memberCardConfig.getTitle());
        member.setCardLevel(memberCardConfig.getCardLevel());

        if (StrUtil.isNotEmpty(request.getCardNo())) {
            member.setCardNo(request.getCardNo());
        } else {
            if (memberPoolConfig != null && memberPoolConfig.getIsCardnoDefault() != 1) {
                member.setCardNo(memberPoolConfig.getCardnoPre() + getCardNo(memberPoolConfig.getCardnoLength(), memberPoolConfig.getMemberPoolId()));
            } else {
                member.setCardNo(LocalDate.now().getYear() + getCardNo(10, project.getMemberPoolId()));
            }
        }

        memberRepo.insert(member);
        //写入后立即查询，读写分离后要改造成查主库
        member = memberRepo.getById(member.getId());
        addBonus(member, project);

        //插入等级变更记录
        GradeRecord gradeRecord = new GradeRecord();
        gradeRecord.setCardNo(member.getCardNo());
        gradeRecord.setGradeType(GradeTypeEnum.UPGRADE.getCode());
        gradeRecord.setMemberId(member.getId());
        gradeRecord.setMemberPoolId(member.getMemberPoolId());
        gradeRecord.setGroupId(member.getGroupId());
        gradeRecord.setProjectId(member.getProjectId());
        gradeRecord.setMobile(user.getMobile());
        gradeRecord.setTitleBefore("");
        gradeRecord.setCardTypeBeforeId(0L);
        gradeRecord.setCardTypeAfterId(memberCardConfig.getId());
        gradeRecord.setTitleAfter(memberCardConfig.getTitle());
        gradeRecord.setUserId(member.getUserId());
        gradeRecord.setIsCreateCard(1);
        gradeRecord.setBonus(BigDecimal.ZERO);
        gradeRecord.setCreater("会员工具");
        gradeRecord.setUpdater("会员工具");
        gradeRecordRepository.insert(gradeRecord,gradeRecord.getRemark());

        return member;
    }

    @Transactional(rollbackFor = Exception.class)
    public void mergeMemberOfUpdateUserMemberCore(User user, Member member, ChangeMobileHistory changeMobileHistory, BizStatusHistory userBizStatusHistory, BizStatusHistory memberBizStatusHistory) {
        if (changeMobileHistory != null) {
            changeMobileHistoryRepository.save(changeMobileHistory);
        }
        if (userBizStatusHistory != null) {
            bizStatusHistoryRepository.insert(userBizStatusHistory);
            // 插入升级计算任务
            MemberUpdeTask memberUpdeTask = new MemberUpdeTask();
            LocalDateTime now = LocalDateTime.now();
            memberUpdeTask.setGroupId(member.getGroupId());
            memberUpdeTask.setMemberPoolId(member.getMemberPoolId());
            memberUpdeTask.setProjectId(member.getProjectId());
            memberUpdeTask.setUserId(member.getUserId());
            memberUpdeTask.setConsumeBonusId(0L);
            memberUpdeTask.setUpdeTaskType(UpDeTaskTypeEnum.NORMAL.getCode());
            memberUpdeTask.setOrderTime(now);
            memberUpdeTask.setCalculateTime(now);
            memberUpdeTask.setCreater("会员工具-合并会员");
            memberUpdeTask.setUpdater("会员工具-合并会员");
            memberUpdeTask.setRefid("");
            memberUpDeTaskRepository.insert(memberUpdeTask);
        }
        userRepo.updateById(user);
        if (memberBizStatusHistory != null) {
            bizStatusHistoryRepository.insert(memberBizStatusHistory);
        }
        memberRepo.updateById(member);
    }
}
