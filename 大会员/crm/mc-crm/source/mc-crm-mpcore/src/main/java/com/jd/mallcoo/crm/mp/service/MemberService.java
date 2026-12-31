package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.collection.CollectionUtil;
import com.alibaba.fastjson.JSONObject;
import com.alibaba.fastjson.serializer.SerializerFeature;
import com.google.common.collect.Lists;
import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.sequence.AutoIncrementBiz;
import com.jd.mallcoo.crm.contract.request.RegisterRequest;
import com.jd.mallcoo.crm.contract.request.UpdateUserInfoRequest;
import com.jd.mallcoo.crm.contract.response.dto.MemberDTO;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.client.CrmServiceApi;
import com.jd.mallcoo.crm.mp.contract.request.MemberUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeCheckUtils;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.es.context.MemberRepoContext;
import com.jd.mallcoo.crm.mp.objmapping.MemberMapping;
import com.jd.mallcoo.crm.mp.objmapping.UserInfoMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.transaction.interceptor.TransactionAspectSupport;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * 会员服务
 *
 * @author YUANCHENGMAN
 * @date 2020-08-31
 */
@Service
public class MemberService {

    @Resource
    private MemberService self;

    @Resource
    private MemberRepository memberRepository;

    @Resource
    private OrganizeRepository organizeRepository;

    @Resource
    private BonusRepository bonusRepository;

    @Resource
    private UserRepository userRepository;

    @Resource
    private UserActiveRepository userActiveRepository;

    @Resource
    private UserInfoRepository userInfoRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;

    @Resource
    private MemberPoolConfigRepository memberPoolConfigRepository;

    @Resource
    private GradeRecordRepository gradeRecordRepository;

    @Resource
    private BizStatusHistoryRepository bizStatusHistoryRepository;

    @Resource
    private MemberPreDeTaskRepository memberPreDeTaskRepository;

    @Resource
    private BusinessPoolRepository businessPoolRepository;

    @Resource
    private CrmServiceApi crmServiceApi;

    @Autowired
    private MessageKeeperContext messageKeeperContext;

    private static final Logger logger = LoggerFactory.getLogger(MemberService.class);

    @Resource
    private ExportTaskMpRepository exportTaskMpRepository;
    @Autowired
    private MemberRepoContext memberRepoContext;

    @Autowired
    AutoIncrementBiz autoIncrementBiz;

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

    /**
     * 分页查询集团层的会员列表
     *
     * @param param 查询参数
     * @return
     */
    public Page<MemberWrapper> listWrapperMembers(MemberPageQueryParam param) {
        MemberRepository memberRepo = memberRepoContext.getInstance(param);

        long totalCount = memberRepo.countMembers(param);
        if (totalCount == 0) {
            return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, new ArrayList<>());
        }

        List<MemberWrapper> list = memberRepo.listMembers(param);

        // 填充用户可用积分
        fillUserBonus(param, list);
//        fillProjectName(list);

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 分页查询集团层的会员列表 [新鸿基]
     *
     * @param param 查询参数
     * @return
     */
    public Page<MemberWrapper> listWrapperMembersV2(MemberPageQueryParamV2 param) {
        long totalCount = memberRepository.countMembersV2(param);
        if (totalCount == 0) {
            return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, new ArrayList<>());
        }

        List<MemberWrapper> list = memberRepository.listMembersV2(param);

        // 填充用户可用积分
        fillUserBonus(param, list);

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 分页查询项目层的会员列表（项目层）
     *
     * @param param 查询参数
     * @return
     */
    public Page<MemberWrapper> listWrapperMembersOfProjectLevel(MemberPageQueryParam param) {
        MemberRepository memberRepo = memberRepoContext.getInstance(param);

        Project project = projectRepository.selectById(param.getProjectId());
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }

        param.setBonusPoolId(project.getBonusPoolId());
        param.setMemberPoolId(project.getMemberPoolId());

        List<MemberWrapper> list = new ArrayList<>();
        long totalCount = memberRepo.countMembersOfProjectLevel(param);
        if (totalCount > 0) {
            list = memberRepo.listMembersOfProjectLevel(param);
            fillProjectName(list);
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 分页查询项目层的会员列表（项目层）
     *
     * @param param 查询参数
     * @return
     */
    public Page<MemberWrapper> listWrapperMembersOfProjectLevel(MemberPageQueryParamV2 param) {
        Project project = projectRepository.selectById(param.getProjectId());
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }

        param.setBonusPoolId(project.getBonusPoolId());
        param.setMemberPoolId(project.getMemberPoolId());

        List<MemberWrapper> list = new ArrayList<>();
        long totalCount = memberRepository.countMembersOfProjectLevelV2(param);
        if (totalCount > 0) {
            list = memberRepository.listMembersOfProjectLevelV2(param);
            fillProjectName(list);
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 判断会员是否存在
     *
     * @param memberPoolId 会员池id
     * @param mobile       会员手机号
     * @return
     */
    public boolean isExistByMemberPoolIdAndMobile(@NotNull Long memberPoolId, @NotNull String mobile) {
        return memberRepository.isExistByMemberPoolIdAndMobile(memberPoolId, mobile);
    }

    /**
     * 判断会员是否存在
     *
     * @param projectId 项目id
     * @param mobile    会员手机号
     * @return
     */
    public boolean isExistByProjectIdAndMobile(@NotNull Long projectId, @NotNull String mobile) {
        Project project = projectRepository.selectById(projectId);
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
        }
        return this.isExistByMemberPoolIdAndMobile(project.getMemberPoolId(), mobile);
    }

    /**
     * 新增会员
     *
     * @param param 新增参数
     * @return
     */
    public boolean insert(@NotNull MemberInsertParam param) {
        boolean isExist = this.isExistByProjectIdAndMobile(param.getProjectId(), param.getMobile());
        if (isExist) {
            throw new BizException(MpBizCodeEnum.MEMBER_WITH_MOBILE_ALREADY_EXISTS);
        }

        // 项目、集团校验
        Project project = projectRepository.selectById(param.getProjectId());
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
        }
        if (!param.getGroupId().equals(project.getGroupId())) {
            throw new BizException(MpBizCodeEnum.GROUP_ID_INVALID);
        }
        if (project.getMemberPoolId().equals(0L)) {
            throw new BizException(MpBizCodeEnum.PROJECT_MEMBER_POOL_NOT_EXISTS);
        }

        checkCardNo(project.getGroupId(), project.getMemberPoolId(), param.getCardNo());

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();

        RegisterRequest request = new RegisterRequest();
        request.setProjectId(param.getProjectId());
        request.setPassword("");
        request.setMobile(param.getMobile());
        request.setUserInfo(JsonUtil.serialize(param));
        request.setOpenId("");
        request.setSnsType(0);
        request.setDeviceType(OSTypeEnum.Web.getCode());
        request.setOriginSystem(OriginSystemEnum.MALLCOO.getCode());
        request.setDataSource(Long.valueOf(param.getDataSource())); // 本来是代码写死“管理后台”，产品让前端固定传“管理后台”
        request.setTagIdList(Lists.newArrayList());
        request.setMemberCardConfigId(0L);
        request.setBusinessSourceId("");
        request.setBusinessSourceData("");
        request.setCardNo(param.getCardNo());
        request.setOperateId(currentUser.getId());
        request.setOperator(currentUser.getName());

        ResultVO<BizResult<MemberDTO>> registerResult = crmServiceApi.register(request);
        if (registerResult.code != 1) {
            throw new BizException(registerResult.code, registerResult.msg);
        }
        if (registerResult.data.getBizCode() != 1) {
            throw new BizException(registerResult.data.getBizCode(), registerResult.data.getMsg());
        }

        return true;
    }

    /**
     * 更新会员
     *
     * @param request 更新参数
     * @return
     */
    public BizResult update(@NotNull MemberUpdateRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();

        UpdateUserInfoRequest updateRequest = new UpdateUserInfoRequest();
        updateRequest.setGroupId(request.getGroupId());
        updateRequest.setProjectId(request.getProjectId());
        updateRequest.setUserId(request.getUserId());
        updateRequest.setUserInfo(JSONObject.toJSONString(request, SerializerFeature.WriteMapNullValue));
        updateRequest.setOperateId(currentUser.getId());
        updateRequest.setOperator(currentUser.getName());
        updateRequest.setModifySource(1);

        ResultVO<BizResult<Boolean>> updateResult = crmServiceApi.updateUserInfo(updateRequest);
        if (updateResult.code != 1) {
            return new BizResult(updateResult.code, updateResult.msg);
        }
        if (updateResult.data.getBizCode() != 1) {
            return new BizResult(updateResult.data.getBizCode(), updateResult.data.getMsg());
        }
        return new BizResult();
    }

    /**
     * 冻结会员
     *
     * @param id     会员id
     * @param remark 冻结备注
     * @return
     */
    @Transactional(rollbackFor = Exception.class)
    public boolean disable(@NotNull Long id, String remark) {
        try {
            Member member = memberRepository.selectById(id);
            if (member == null) {
                throw new BizException(MpBizCodeEnum.MEMBER_IS_NULL);
            }

            member.setBizStatus(BizStatusEnum.FREEZED.getCode());
            member.setLogicId(member.getId());
            memberRepository.updateById(member);

            User user = userRepository.selectById(member.getUserId());

            // 添加会员冻结记录
            BizStatusHistory bizStatusHistory = buildBizStatusHistory(member, BizStatusEnum.FREEZED, remark);
            bizStatusHistoryRepository.insert(bizStatusHistory);

            // 添加降级Task
            MemberPreDeTask preDeTask = buildMemberPreDeTask(member, user);
            memberPreDeTaskRepository.insert(preDeTask);

            // 发送事件
            CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
            messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_STATE_CHANGE_EVENT)
                    .save(MessageBuilder.buildMemberStateChangeEvent(member, currentUser.getName(), currentUser.getId(), remark));

            return true;
        } catch (Exception e) {
            logger.error("disableError", e);
            TransactionAspectSupport.currentTransactionStatus().setRollbackOnly();
            throw new BizException(MpBizCodeEnum.MEMBER_DISABLE_ERROR);
        }
    }

    /**
     * 解冻会员
     *
     * @param id           会员id
     * @param userId       用户id
     * @param memberPoolId 会员池id
     * @param remark       解冻备注
     * @return
     */
    @Transactional(rollbackFor = Exception.class)
    public BizResult enable(@NotNull Long id, @NotNull Long userId, @NotNull Long memberPoolId, String remark) {
        // 判断会员是否存在
        Member member = memberRepository.selectOneByMemberPoolIdUserId(userId, memberPoolId);
        if (member != null && member.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            throw new BizException(MpBizCodeEnum.MEMBER_ENABLE_ERROR_ALREADY_EXISTS_MEMBER);
        }

        Member existMember = memberRepository.selectById(id);
        if (existMember == null) {
            throw new BizException(MpBizCodeEnum.MEMBER_IS_NULL);
        }
        existMember.setBizStatus(BizStatusEnum.NORMAL.getCode());
        existMember.setLogicId(0L);
        memberRepository.updateById(existMember);

        User user = userRepository.selectById(existMember.getUserId());

        // 添加会员解冻记录
        BizStatusHistory bizStatusHistory = buildBizStatusHistory(existMember, BizStatusEnum.NORMAL, remark);
        bizStatusHistoryRepository.insert(bizStatusHistory);

        // 添加降级Task
        MemberPreDeTask preDeTask = buildMemberPreDeTask(existMember, user);
        memberPreDeTaskRepository.insert(preDeTask);

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_STATE_CHANGE_EVENT)
                .save(MessageBuilder.buildMemberStateChangeEvent(existMember, currentUser.getName(), currentUser.getId(), remark));
        //apiInvokeTaskBiz.addMemberAddOrUpdateMsg(member);
        //crmMsgUtil.sendMemberUpdateMsg(existMember, existMember.getProjectId(), new BigDecimal(0), new BigDecimal(0));

        return new BizResult();
    }

    /**
     * 调整会员等级
     *
     * @param id                 会员id
     * @param memberCardConfigId 会员卡等级配置id
     * @param remark             备注
     * @return
     */
    public boolean changeMemberCardLevel(@NotNull Long id, @NotNull Long memberCardConfigId, Long projectId, String remark) {
        Member member = memberRepository.selectById(id);
        if (member == null || member.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.MEMBER_IS_NULL_OR_DELETED);
        }

        User user = userRepository.selectById(member.getUserId());
        if (user == null) {
            throw new BizException(MpBizCodeEnum.USER_IS_FREEZED.getCode(), MpBizCodeEnum.USER_IS_FREEZED.getDesc());
        }

        MemberCardConfig memberCardConfig = memberCardConfigRepository.selectById(memberCardConfigId);
        if (memberCardConfig == null) {
            throw new BizException(MpBizCodeEnum.MEMBER_CARD_CONFIG_NOT_EXISTS);
        }

        MemberCardConfig originMemberCardConfig = memberCardConfigRepository.selectById(member.getMemberCardConfigId());
        if (originMemberCardConfig != null) {
            if (originMemberCardConfig.getCardLevel().equals(memberCardConfig.getCardLevel())) {
                throw new BizException(MpBizCodeEnum.CHANGE_MEMBER_CARD_LEVEL_FAILED_EQUAL_TARGET_LEVEL);
            }
        }

        Long realProject = projectId == null ? member.getProjectId() : projectId;

        Project project = projectRepository.selectById(realProject);
        if (project == null || project.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
        }

        return self.doChangeMemberCardLevel(realProject, memberCardConfigId, remark, member, user, memberCardConfig, originMemberCardConfig);
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean doChangeMemberCardLevel(@NotNull Long projectId, @NotNull Long memberCardConfigId, String remark, Member member, User user, MemberCardConfig memberCardConfig, MemberCardConfig originMemberCardConfig) {
        // 更新会员等级
        Member updateMember = new Member();
        updateMember.setId(member.getId());
        updateMember.setMemberCardConfigId(memberCardConfigId);
        updateMember.setTitle(memberCardConfig.getTitle());
        updateMember.setCardLevel(memberCardConfig.getCardLevel());

        memberRepository.updateById(updateMember);

        // 添加等级变更记录
        int gradeType = originMemberCardConfig == null || originMemberCardConfig.getCardLevel() < memberCardConfig.getCardLevel() ? GradeTypeEnum.UPGRADE.getCode() : GradeTypeEnum.DEGRADE.getCode();
        GradeRecord gradeRecord = buildInsertGradeRecord(remark, member, user, memberCardConfig, gradeType, projectId);
        gradeRecordRepository.insert(gradeRecord);

        // 发送会员等级更新事件
        messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_GRADE_CHANGE_EVENT)
                .save(MessageBuilder.buildGradeChangeEvent(member.getUserId(), gradeRecord));

        // 添加降级任务
        MemberPreDeTask memberPreDeTask = new MemberPreDeTask();
        memberPreDeTask.setGroupId(member.getGroupId());
        memberPreDeTask.setUserId(member.getUserId());
        memberPreDeTask.setMemberPoolId(member.getMemberPoolId());
        memberPreDeTask.setMemberId(member.getId());
        memberPreDeTask.setMobile(member.getMobile());
        memberPreDeTask.setOrderTime(gradeRecord.getCreateTime());
        memberPreDeTask.setCalculateTime(gradeRecord.getCreateTime());
        memberPreDeTaskRepository.insert(memberPreDeTask);

        return true;
    }

    /**
     * 查询会员详情
     *
     * @param id        会员id
     * @param projectId 项目id
     * @return
     */
    public MemberDetail getMemberDetail(Long id, Long projectId) {
        MemberDetail memberDetail = memberRepository.selectMemberDetail(id);
        if (memberDetail == null) {
            return memberDetail;
        }

        // 集团层查看会员详情
        if (projectId == null) {
            // 判断会员所属池，如果池类型是 会员积分池，则查询对应的可用积分
            BusinessPool businessPool = businessPoolRepository.selectById(memberDetail.getMemberPoolId());
            businessPool = Optional.ofNullable(businessPool).orElse(new BusinessPool());

            if (businessPool.getBusinessType().equals(BusinessPoolTypeEnum.MEMBER_BONUS.getCode())) {
                Bonus bonus = bonusRepository.selectBonusByUserIdBonusPoolId(businessPool.getGroupId(), businessPool.getId(), memberDetail.getUserId());
                bonus = Optional.ofNullable(bonus).orElse(new Bonus());
                memberDetail.setBonus(bonus.getBonus());
            }
        } else {
            Project project = projectRepository.selectById(projectId);
            if (project == null) {
                throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
            }
            BusinessPool businessPool = businessPoolRepository.selectById(project.getBonusPoolId());
            if (businessPool == null) {
                throw new BizException(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS);
            }
            Bonus bonus = bonusRepository.selectBonusByUserIdBonusPoolId(businessPool.getGroupId(), businessPool.getId(), memberDetail.getUserId());
            bonus = Optional.ofNullable(bonus).orElse(new Bonus());
            memberDetail.setBonus(bonus.getBonus());
        }
        return memberDetail;
    }

    private void checkCardNo(Long groupId, Long memberPoolId, String cardNo) {
        if (StringUtils.isEmpty(cardNo)) {
            return;
        }

        Member member = memberRepository.selectByCardNo(groupId, memberPoolId, cardNo);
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

    private GradeRecord buildInsertGradeRecord(String remark, Member member, User user, MemberCardConfig memberCardConfig, int gradeType, long triggerProjectId) {
        GradeRecord gradeRecord = new GradeRecord();
        gradeRecord.setGroupId(member.getGroupId());
        gradeRecord.setProjectId(triggerProjectId);
        gradeRecord.setMemberPoolId(member.getMemberPoolId());
        gradeRecord.setGradeType(gradeType);
        gradeRecord.setCardNo(member.getCardNo());
        gradeRecord.setUserId(member.getUserId());
        gradeRecord.setMemberId(member.getId());
        gradeRecord.setConsumeBonusId(0L);
        gradeRecord.setMobile(user.getMobile());
        gradeRecord.setIsCreateCard(0);
        gradeRecord.setTitleAfter(memberCardConfig.getTitle());
        gradeRecord.setCardTypeAfterId(memberCardConfig.getId());
        gradeRecord.setTitleBefore(member.getTitle());
        gradeRecord.setCardTypeBeforeId(member.getMemberCardConfigId());
        gradeRecord.setIsHandAdjustment(0);
        gradeRecord.setBonus(new BigDecimal("0"));
        gradeRecord.setIsRecalculateCreate(0);
        gradeRecord.setIsInvalid(0);
        gradeRecord.setRemark(remark);
        gradeRecord.setGradeChangeRuleId(0L);
        gradeRecord.setGradeChangeType(GradeChangeTypeEnum.MANUAL_ADJUST.getCode());
        gradeRecord.setStartTime(LocalDateTime.now());
        gradeRecord.setEndTime(LocalDateTime.now());
        gradeRecord.setTriggerProjectId(triggerProjectId);
        gradeRecord.setBusinessName("CRM后台");
        gradeRecord.setBusinessType(4);
        gradeRecord.setBusinessParameter("");
        return gradeRecord;
    }

    private MemberPreDeTask buildMemberPreDeTask(Member member, User user) {
        MemberPreDeTask preDeTask = new MemberPreDeTask();

        preDeTask.setGroupId(member.getGroupId());
        preDeTask.setUserId(member.getUserId());
        preDeTask.setMemberPoolId(member.getMemberPoolId());
        preDeTask.setMemberId(member.getId());
        preDeTask.setBonus(new BigDecimal("0"));
        preDeTask.setAmount(new BigDecimal("0"));
        preDeTask.setMobile(user.getMobile());
        preDeTask.setOrderTime(LocalDateTime.now());
        preDeTask.setCalculateTime(LocalDateTime.now());
        preDeTask.setMessages("");

        return preDeTask;
    }

    private BizStatusHistory buildBizStatusHistory(Member member, BizStatusEnum bizStatus, String remark) {
        BizStatusHistory bizStatusHistory = new BizStatusHistory();

        bizStatusHistory.setGroupId(member.getGroupId());
        bizStatusHistory.setProjectId(member.getProjectId());
        bizStatusHistory.setBusId(member.getId().toString());
        bizStatusHistory.setBusType(BusTypeEnum.MEMBER.getCode());
        bizStatusHistory.setBusStatus(bizStatus.getCode());
        bizStatusHistory.setRemark(remark);

        return bizStatusHistory;
    }

    private GradeRecord buildInsertGradeRecord(Member member, Long groupId, Long memberPoolId, String mobile, long triggerProjectId) {
        GradeRecord gradeRecord = new GradeRecord();

        gradeRecord.setGroupId(groupId);
        gradeRecord.setMemberPoolId(memberPoolId);
        gradeRecord.setGradeChangeRuleId(0L);
        gradeRecord.setGradeType(GradeTypeEnum.UPGRADE.getCode());
        gradeRecord.setCardNo(member.getCardNo());
        gradeRecord.setUserId(member.getUserId());
        gradeRecord.setMemberId(member.getId());
        gradeRecord.setConsumeBonusId(0L);
        gradeRecord.setBonus(new BigDecimal(0));
        gradeRecord.setMobile(mobile);
        gradeRecord.setGradeChangeType(GradeChangeTypeEnum.AUTO_GRADE.getCode());
        gradeRecord.setIsCreateCard(1);
        gradeRecord.setTitleAfter(member.getTitle());
        gradeRecord.setCardTypeAfterId(member.getMemberCardConfigId());
        gradeRecord.setTitleBefore("");
        gradeRecord.setCardTypeBeforeId(0L);
        gradeRecord.setBonus(new BigDecimal(0));
        gradeRecord.setRemark(StringUtils.EMPTY);
        gradeRecord.setTriggerProjectId(triggerProjectId);

        return gradeRecord;
    }

    private UserInfo buildUpdateUserInfo(Long userId, MemberInsertParam param) {
        UserInfo userInfo = UserInfoMapping.INSTANCE.toUserInfo(param);
        userInfo.setUserId(userId);
        return userInfo;
    }

    private void fillUserBonus(MemberPageQueryParam param, List<MemberWrapper> list) {
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            return;
        }

        if (canFillUserBonus(organize.getBusinessPoolType())) {
            // 填充用户可用积分
            doFillUserBonus(param.getGroupId(), list);
        }
    }

    private void fillUserBonus(MemberPageQueryParamV2 param, List<MemberWrapper> list) {
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            return;
        }

        if (canFillUserBonus(organize.getBusinessPoolType())) {
            // 填充用户可用积分
            doFillUserBonus(param.getGroupId(), list);
        }
    }

    private void doFillUserBonus(Long groupId, List<MemberWrapper> list) {
        List<Long> userIds = list.stream().map(t -> t.getUserId()).collect(Collectors.toList());
        List<Bonus> bonusList = bonusRepository.selectBonusByUserIds(groupId, userIds);
        if (bonusList != null) {
            for (Bonus t : bonusList) {
                list.stream().filter(p -> p.getUserId().equals(t.getUserId())).forEach(item -> item.setBonus(t.getBonus()));
            }
        }
    }

    private void fillProjectName(List<MemberWrapper> list) {
        List<Long> projectIds = list.stream().map(t -> t.getProjectId()).collect(Collectors.toList());
        List<ProjectBase> projectBases = projectRepository.selectProjectNamesById(projectIds);
        if (projectBases != null) {
            for (ProjectBase p : projectBases) {
                list.stream().filter(t -> t.getProjectId().equals(p.getId())).forEach(item -> item.setProjectName(p.getName()));
            }
        }
    }

    private boolean canFillUserBonus(Integer businessPoolType) {
        return businessPoolType.equals(OrganizeTypeEnum.MEMBER_AND_BONUS.getCode())
                || businessPoolType.equals(OrganizeTypeEnum.MEMBER_AND_BONUS_FOR_PROJECT.getCode());
    }

    /**
     * 通过项目id和手机号查询会员简要信息
     *
     * @param projectId      项目id
     * @param mobileOrCardNo 会员手机号或会员卡号
     * @return
     */
    public MemberSimple getMemberByProjectIdAndMobileCardNo(Long projectId, String mobileOrCardNo) {
        Project project = projectRepository.selectById(projectId);
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }

        Member member = memberRepository.selectByMemberPoolIdAndMobileCardNo(project.getMemberPoolId(), mobileOrCardNo);
        if (member == null) {
            return null;
        }

        User user = userRepository.selectById(member.getUserId());
        if (user == null) {
            return null;
        }

        UserInfo userInfo = userInfoRepository.getUserInfoByUserId(member.getUserId());
        if (userInfo == null) {
            return null;
        }

        MemberSimple simple = MemberMapping.INSTANCE.toSimple(member);

        simple.setUserName(userInfo.getUserName());
        simple.setBlackOrWhite(user.getBlackOrWhite());

        Bonus bonus = bonusRepository.selectBonusByUserIdBonusPoolId(project.getGroupId(), project.getBonusPoolId(), member.getUserId());
        simple.setBonus(bonus == null ? null : bonus.getBonus());

        return simple;
    }

    public MemberSimple getMemberByMemberPoolIdAndMobileCardNo(Long memberPoolId, String mobileOrCardNo) {
        Member member = memberRepository.selectByMemberPoolIdAndMobileCardNo(memberPoolId, mobileOrCardNo);
        if (member == null) {
            return null;
        }

        User user = userRepository.selectById(member.getUserId());
        if (user == null) {
            return null;
        }

        UserInfo userInfo = userInfoRepository.getUserInfoByUserId(member.getUserId());
        if (userInfo == null) {
            return null;
        }

        MemberSimple simple = MemberMapping.INSTANCE.toSimple(member);

        simple.setUserName(userInfo.getUserName());
        simple.setBlackOrWhite(user.getBlackOrWhite());

        return simple;
    }

    public MemberSimple getMemberByProjectIdUserId(Long projectId, Long userId) {
        Project project = projectRepository.selectById(projectId);
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }

        User user = userRepository.selectById(userId);
        if (user == null) {
            return null;
        }

        Member member = memberRepository.selectOneByMemberPoolIdUserId(userId, project.getMemberPoolId());
        if (member == null) {
            return null;
        }

        UserInfo userInfo = userInfoRepository.getUserInfoByUserId(member.getUserId());
        if (userInfo == null) {
            return null;
        }

        MemberSimple simple = MemberMapping.INSTANCE.toSimple(member);

        simple.setUserName(userInfo.getUserName());
        simple.setBlackOrWhite(user.getBlackOrWhite());

        Bonus bonus = bonusRepository.selectBonusByUserIdBonusPoolId(project.getGroupId(), project.getBonusPoolId(), member.getUserId());
        simple.setBonus(bonus == null ? null : bonus.getBonus());

        return simple;
    }

    public MemberSimple getMemberByProjectIdAndMobile(Long projectId, String mobile) {
        Project project = projectRepository.selectById(projectId);
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }

        Member member = memberRepository.selectByMemberPoolIdAndMobile(project.getMemberPoolId(), mobile);
        if (member == null) {
            return null;
        }

        User user = userRepository.selectById(member.getUserId());
        if (user == null) {
            return null;
        }

        UserInfo userInfo = userInfoRepository.getUserInfoByUserId(member.getUserId());
        if (userInfo == null) {
            return null;
        }

        MemberSimple simple = MemberMapping.INSTANCE.toSimple(member);

        simple.setUserName(userInfo.getUserName());
        simple.setBlackOrWhite(user.getBlackOrWhite());

        Bonus bonus = bonusRepository.selectBonusByUserIdBonusPoolId(project.getGroupId(), project.getBonusPoolId(), member.getUserId());
        simple.setBonus(bonus == null ? null : bonus.getBonus());

        return simple;
    }

    /**
     * 通过手机号查询项目所在会员池下的会员状态，1：不存在，2：在本项目中已激活，3：在本项目中未激活
     *
     * @param projectId 项目id
     * @param mobile    会员手机号
     * @return
     */
    public MemberState getMemberState(Long projectId, String mobile) {
        Project project = projectRepository.selectById(projectId);
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
        }

        User user = userRepository.selectUserByMobile(project.getGroupId(), mobile);
        if (user != null && user.getBizStatus().equals(BizStatusEnum.FREEZED.getCode())) {
            throw new BizException(MpBizCodeEnum.USER_IS_FREEZED);
        }

        MemberState state = new MemberState();

        Member member = memberRepository.selectByMemberPoolIdAndMobile(project.getMemberPoolId(), mobile);
        if (member == null) {
            state.setState(1);
            return state;
        }

        if (member.getBizStatus().equals(BizStatusEnum.FREEZED.getCode())) {
            throw new BizException(MpBizCodeEnum.MEMBER_IS_FREEZED);
        }

        state.setUserId(member.getUserId());
        UserActive userActive = userActiveRepository.selectOneByUserGroupProject(member.getUserId(), project.getGroupId(), projectId);
        if (userActive == null) {
            state.setState(3);
            return state;
        }

        state.setState(2);
        return state;
    }

    /**
     * 导出集团层的会员列表
     *
     * @param param 查询参数
     * @return
     */
    public Boolean ExportListByGroup(MemberPageQueryParam param) {
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }
        StringBuilder sqlBuilder = new StringBuilder();
        //sqlBuilder.append(" and ui.user_id is not null ");
        if (StringUtils.isNotEmpty(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and m.mobile=''{0}''", param.getMobile()));
        }
        if (param.getMemberPoolId() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.member_pool_id={0}", param.getMemberPoolId().toString()));
        }
        if (param.getMemberCardConfigId() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.member_card_config_id={0}", param.getMemberCardConfigId().toString()));
        }
        if (param.getBizStatus() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.biz_status={0}", param.getBizStatus()));
        }
        if (param.getBizStatus() == null) {
            sqlBuilder.append(" and m.biz_status in (1,2)");
        }
        if (param.getDatasource() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.datasource={0}", param.getDatasource().toString()));
        }
        if (param.getOriginSystem() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.origin_system={0}", param.getOriginSystem().toString()));
        }
        if (param.getCreateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.create_time>=''{0}''", param.getCreateTimeStart()));
        }
        if (param.getCreateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.create_time<''{0}''", param.getCreateTimeEnd()));
        }
        if (StringUtils.isNotEmpty(param.getCardNo())) {
            sqlBuilder.append(MessageFormat.format(" and m.card_no=''{0}''", param.getCardNo()));
        }
        if (param.getSourceProjectId()!=null) {
            sqlBuilder.append(MessageFormat.format(" and m.project_id=''{0}''", param.getSourceProjectId().toString()));
        }


        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(param.getProjectId());
        task.setExportDataSource(organize.getName());
        task.setTaskType(ExportTaskTypeEnum.MEMBERLISTGROUP.getCode());
        task.setTaskName(ExportTaskTypeEnum.MEMBERLISTGROUP.getDesc());
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }

    /**
     * 导出集团层的会员列表 [新鸿基]
     *
     * @param param 查询参数
     * @return
     */
    public Boolean ExportListByGroup(MemberPageQueryParamV2 param) {
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }
        StringBuilder sqlBuilder = new StringBuilder();
        //sqlBuilder.append(" and ui.user_id is not null ");
        if (StringUtils.isNotEmpty(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and m.mobile=''{0}''", param.getMobile()));
        }
        if (param.getMemberPoolId() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.member_pool_id={0}", param.getMemberPoolId()));
        }
        if (CollectionUtil.isNotEmpty(param.getMemberCardConfigIds())) {
            sqlBuilder.append(MessageFormat.format(" and m.member_card_config_id in ({0})",
                    StringUtils.join(param.getMemberCardConfigIds().toArray(), ",")));
        }
        if (param.getBizStatus() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.biz_status={0}", param.getBizStatus()));
        }
        if (param.getBizStatus() == null) {
            sqlBuilder.append(" and m.biz_status in (1,2)");
        }

        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(param.getProjectId());
        task.setExportDataSource(organize.getName());
        task.setTaskType(ExportTaskTypeEnum.MEMBERLISTGROUP.getCode());
        task.setTaskName(ExportTaskTypeEnum.MEMBERLISTGROUP.getDesc());
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }

    /**
     * 导出项目层的会员列表（项目层）
     *
     * @param param 查询参数
     * @return
     */
    public Boolean ExportListByProject(MemberPageQueryParam param) {

        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }
        Project project = projectRepository.selectById(param.getProjectId());
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }
        param.setBonusPoolId(project.getBonusPoolId());
        param.setMemberPoolId(project.getMemberPoolId());

        StringBuilder sqlBuilder = new StringBuilder();
        //sqlBuilder.append(" and ui.user_id is not null ");
        sqlBuilder.append(MessageFormat.format(" and b.bonus_pool_id={0} ", param.getBonusPoolId().toString()));
        if (param.getProjectId() != null) {
            sqlBuilder.append(MessageFormat.format(" and (select distinct user_id from user_active where user_id = m.user_id and project_id = {0} and biz_status = 1) is not null", param.getProjectId().toString()));
        }
        if (param.getMemberPoolId() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.member_pool_id={0}", param.getMemberPoolId().toString()));
        }
        if (StringUtils.isNotEmpty(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and m.mobile=''{0}''", param.getMobile()));
        }
        if (StringUtils.isNotEmpty(param.getCardNo())) {
            sqlBuilder.append(MessageFormat.format(" and m.card_no=''{0}''", param.getCardNo()));
        }
        if (param.getMemberCardConfigId() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.member_card_config_id={0}", param.getMemberCardConfigId().toString()));
        }
        if (param.getBizStatus() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.biz_status={0}", param.getBizStatus()));
        }
        if (param.getBizStatus() == null) {
            sqlBuilder.append(" and m.biz_status in (1,2)");
        }
        if (param.getSourceProjectId() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.project_id={0}", param.getSourceProjectId().toString()));
        }
        if (param.getDatasource() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.datasource={0}", param.getDatasource().toString()));
        }
        if (param.getOriginSystem() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.origin_system={0}", param.getOriginSystem().toString()));
        }
        if (param.getBonusStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and b.bonus>={0}", param.getBonusStart().toString()));
        }
        if (param.getBonusEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and b.bonus<={0}", param.getBonusEnd().toString()));
        }
        if (param.getCreateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.create_time>=''{0}''", param.getCreateTimeStart()));
        }
        if (param.getCreateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.create_time<''{0}''", param.getCreateTimeEnd()));
        }
        if (param.getUpdateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.update_time>=''{0}''", param.getUpdateTimeStart()));
        }
        if (param.getUpdateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.update_time<''{0}''", param.getUpdateTimeStart()));
        }
        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(param.getProjectId());
        task.setTaskType(ExportTaskTypeEnum.MEMBERLISTPROJECT.getCode());
        task.setTaskName(ExportTaskTypeEnum.MEMBERLISTPROJECT.getDesc());
        task.setExportDataSource(MessageFormat.format("{0}-{1}", organize.getName(), project.getPjName()));
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }

    /**
     * 导出项目层的会员列表（项目层）
     *
     * @param param 查询参数
     * @return
     */
    public Boolean ExportListByProjectV2(MemberPageQueryParamV2 param) {
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }
        Project project = projectRepository.selectById(param.getProjectId());
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }
        param.setBonusPoolId(project.getBonusPoolId());
        param.setMemberPoolId(project.getMemberPoolId());

        StringBuilder sqlBuilder = new StringBuilder();
        //sqlBuilder.append(" and ui.user_id is not null ");
        sqlBuilder.append(MessageFormat.format(" and b.bonus_pool_id={0} ", param.getBonusPoolId().toString()));
        if (param.getProjectId() != null) {
            sqlBuilder.append(MessageFormat.format(" and (select distinct user_id from user_active where user_id = m.user_id and project_id = {0} and biz_status = 1) is not null", param.getProjectId().toString()));
        }
        if (param.getMemberPoolId() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.member_pool_id={0}", param.getMemberPoolId().toString()));
        }
        if (StringUtils.isNotEmpty(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and m.mobile=''{0}''", param.getMobile()));
        }
        if (StringUtils.isNotEmpty(param.getCardNo())) {
            sqlBuilder.append(MessageFormat.format(" and m.card_no=''{0}''", param.getCardNo()));
        }
        if (CollectionUtil.isNotEmpty(param.getMemberCardConfigIds())) {
            sqlBuilder.append(MessageFormat.format(" and m.member_card_config_id in ({0})",
                    StringUtils.join(param.getMemberCardConfigIds().toArray(), ",")));
        }
        if (param.getBizStatus() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.biz_status={0}", param.getBizStatus()));
        }
        if (param.getBizStatus() == null) {
            sqlBuilder.append(" and m.biz_status in (1,2)");
        }
        if (param.getSourceProjectId() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.project_id={0}", param.getSourceProjectId().toString()));
        }
        if (param.getDatasource() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.datasource={0}", param.getDatasource().toString()));
        }
        if (param.getOriginSystem() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.origin_system={0}", param.getOriginSystem().toString()));
        }
        if (param.getBonusStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.bonus>={0}", param.getBonusStart().toString()));
        }
        if (param.getBonusEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.bonus<={0}", param.getBonusEnd().toString()));
        }
        if (param.getCreateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.create_time>=''{0}''", param.getCreateTimeStart()));
        }
        if (param.getCreateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.create_time<''{0}''", param.getCreateTimeEnd()));
        }
        if (param.getUpdateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.update_time>=''{0}''", param.getUpdateTimeStart()));
        }
        if (param.getUpdateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and m.update_time<''{0}''", param.getUpdateTimeStart()));
        }
        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(param.getProjectId());
        task.setTaskType(ExportTaskTypeEnum.MEMBERLISTPROJECT.getCode());
        task.setTaskName(ExportTaskTypeEnum.MEMBERLISTPROJECT.getDesc());
        task.setExportDataSource(MessageFormat.format("{0}-{1}", organize.getName(), project.getPjName()));
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }
}
