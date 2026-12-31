package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.util.URLUtil;
import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.utils.ResultVOUtil;
import com.jd.mallcoo.crm.contract.request.ChangeUserMobileCheckRequest;
import com.jd.mallcoo.crm.contract.request.ChangeUserMobileRequest;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.business.SmsCodeBizService;
import com.jd.mallcoo.crm.mp.client.CrmServiceApi;
import com.jd.mallcoo.crm.mp.client.model.usercenter.ChangeMobileRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeCheckUtils;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.es.context.UserRepoContext;
import com.jd.mallcoo.crm.mp.objmapping.UserMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.mp.service.common.ApiService;
import com.jd.mallcoo.crm.pojo.*;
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

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.nio.charset.StandardCharsets;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.Comparator;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 用户服务
 *
 * @author YUANCHENGMAN
 * @date 2020-08-28
 */
@Service
public class UserService {

    private static final Logger logger = LoggerFactory.getLogger(UserService.class);

    @Resource
    private UserRepository userRepository;

    @Resource
    private BizStatusHistoryRepository bizStatusHistoryRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private CrmServiceApi crmServiceApi;

    @Autowired
    private ApiService apiService;

    @Resource
    private SmsCodeBizService smsCodeBizService;

    @Resource
    private OrganizeRepository organizeRepository;

    @Resource
    private ExportTaskMpRepository exportTaskMpRepository;

    @Autowired
    private MessageKeeperContext messageKeeperContext;
    @Autowired
    private UserRepoContext userRepoContext;

    /**
     * 查询用户
     *
     * @param id 用户id
     * @return
     */
    public UserWrapper2 getUser(@NotNull Long id) {
        User user = userRepository.selectById(id);
        if (user == null || user.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            return null;
        }

        UserWrapper2 wrapper = UserMapping.INSTANCE.toWrapper2(user);
        Project project = projectRepository.selectById(user.getProjectId());
        wrapper.setProjectName(project == null ? null : project.getPjName());

        return wrapper;
    }

    /**
     * 通过手机号查询用户
     *
     * @param mobile 手机号
     * @return
     */
    public User getUserByMobile(@NotNull String mobile) {
        return userRepository.selectUserByMobile(mobile);
    }

    /**
     * 分页查询用户列表
     *
     * @param param 查询参数
     * @return
     */
    public Page<UserWrapper> listWrapperUsers(UserWrapperPageParam param) {
        UserRepository userRepo = userRepoContext.getInstance(param);
        long totalCount = userRepo.countWrapperUsers(param);
        List<UserWrapper> list = null;
        if (totalCount > 0) {
            List<UserDataWrapper> users = userRepo.selectWrapperUsers(param);
            users = users.stream().sorted(Comparator.comparing(UserDataWrapper::getId).reversed()).collect(Collectors.toList());
            fillProjectNames(users);
            list = UserMapping.INSTANCE.toWrapperList(users);
        }
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 修改用户手机号
     *
     * @param userId  用户id
     * @param mobile  要修改的手机号
     * @param smsCode 短信验证码
     * @return
     */
    public BizResult changeMobile(Long userId, String mobile, String smsCode) {
        User user = userRepository.selectById(userId);
        if (user == null || user.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.USER_NOT_EXISTS);
        }

        // 调用openapi 校验手机号是否可用
        ChangeUserMobileCheckRequest checkRequest = new ChangeUserMobileCheckRequest();
        checkRequest.groupId = user.getGroupId();
        checkRequest.mobile = mobile;
        try {
            ResultVO<BizResult<Boolean>> mobileCheckResult = crmServiceApi.changeUserMobileCheck(checkRequest);
            if (mobileCheckResult.code != 1) {
                throw new BizException(mobileCheckResult.code, mobileCheckResult.msg);
            }
            if (mobileCheckResult.data.bizCode != 1 || !mobileCheckResult.data.data) {
                throw new BizException(mobileCheckResult.data.bizCode, mobileCheckResult.data.msg);
            }
        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            logger.error("ChangeUserMobileCheckError", e.getMessage());
            throw new BizException(MpBizCodeEnum.CHANGE_MOBILE_ERROR_WITH_OPEN_API);
        }

        // 校验验证码
        BizResult bizResult = smsCodeBizService.verifySmsCode(user.getGroupId(), mobile, smsCode, SmsTypeEnum.CHANGE_MOBILE.getCode());
        if (bizResult.getBizCode() != 1) {
            return bizResult;
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();

        // 调用开放平台接口修改手机号，成功后再修改crm手机号
        changeMpMobile(checkRequest.groupId, user.getProjectId(), userId, mobile, user, checkRequest);

        // 调用serviceapi接口 修改手机号
        ChangeUserMobileRequest request = new ChangeUserMobileRequest();
        request.groupId = user.getGroupId();
        request.mobile = mobile;
        request.userId = userId;
        request.modifyUserId = currentUser.getId();
        request.modifyUserName = currentUser.getName();

        try {
            ResultVO<BizResult<Boolean>> bizResultResultVO = crmServiceApi.changeUserMobile(request);
            ResultVOUtil.checkResultVOT(bizResultResultVO);

            return new BizResult();
        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            logger.error("ChangeUserMobileError", e.getMessage());
            throw new BizException(MpBizCodeEnum.CHANGE_MOBILE_ERROR_WITH_OPEN_API);
        }
    }

    private void changeMpMobile(Long groupId, Long projectId, Long userId, String mobile, User user, ChangeUserMobileCheckRequest checkRequest) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();

        ChangeMobileRequest request = new ChangeMobileRequest();
        request.setProjectId(user.getProjectId());
        request.setNewMobile(mobile);
        request.setOldMobile(user.getMobile());
        request.setUserId(userId);
        request.setRemark("");
        request.setUpdatorId(currentUser.getId());
        request.setUpdator(URLUtil.encodeAll(currentUser.getName(), StandardCharsets.UTF_8));

        BizResult bizResult = apiService.changeMpMobile(groupId, projectId, request);
        if (bizResult.bizCode != 1) {
            throw new BizException(bizResult.getBizCode(), bizResult.getMsg());
        }
    }

    /**
     * 解冻用户
     *
     * @param userId 用户id
     * @param remark 备注
     * @return
     */
    @Transactional(rollbackFor = Exception.class)
    public boolean enable(Long userId, String remark) {
        User user = userRepository.selectById(userId);
        if (user == null || user.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.USER_NOT_EXISTS);
        }
        if (user.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            return true;
        }

        user.setBizStatus(BizStatusEnum.NORMAL.getCode());
        user.setLogicId(0L);
        userRepository.updateById(user);

        BizStatusHistory bizStatusHistory = buildBizStatusHistory(user, remark, BizStatusEnum.NORMAL);
        bizStatusHistoryRepository.insert(bizStatusHistory);

        messageKeeperContext.getKeeper(MessageTypeEnum.USER_STATE_CHANGE_EVENT)
                .save(MessageBuilder.buildUserStateChangeEvent(user, remark));

        return true;
    }

    /**
     * 冻结用户
     *
     * @param userId 用户id
     * @param remark 备注
     * @return
     */
    @Transactional(rollbackFor = Exception.class)
    public boolean disable(Long userId, String remark) {
        User user = userRepository.selectById(userId);
        if (user == null || user.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.USER_NOT_EXISTS);
        }
        if (user.getBizStatus().equals(BizStatusEnum.FREEZED.getCode())) {
            return true;
        }

        user.setBizStatus(BizStatusEnum.FREEZED.getCode());
        user.setLogicId(user.getId());
        userRepository.updateById(user);

        BizStatusHistory bizStatusHistory = buildBizStatusHistory(user, remark, BizStatusEnum.FREEZED);
        bizStatusHistoryRepository.insert(bizStatusHistory);

        messageKeeperContext.getKeeper(MessageTypeEnum.USER_STATE_CHANGE_EVENT)
                .save(MessageBuilder.buildUserStateChangeEvent(user, remark));

        return true;
    }

    private MemberPreDeTask buildMemberPreDeTask(User user, Member member) {
        MemberPreDeTask memberPreDeTask = new MemberPreDeTask();
        memberPreDeTask.setGroupId(member.getGroupId());
        memberPreDeTask.setUserId(member.getUserId());
        memberPreDeTask.setMemberPoolId(member.getMemberPoolId());
        memberPreDeTask.setMemberId(member.getId());
        memberPreDeTask.setBonus(new BigDecimal("0"));
        memberPreDeTask.setAmount(new BigDecimal("0"));
        memberPreDeTask.setMobile(user.getMobile());
        memberPreDeTask.setOrderTime(LocalDateTime.now());
        memberPreDeTask.setCalculateTime(LocalDateTime.now());
        memberPreDeTask.setMessages("");
        memberPreDeTask.setCreaterId(0L);
        memberPreDeTask.setCreater("");
        memberPreDeTask.setCreateTime(LocalDateTime.now());
        memberPreDeTask.setUpdaterId(0L);
        memberPreDeTask.setUpdater("");
        memberPreDeTask.setUpdateTime(LocalDateTime.now());
        memberPreDeTask.setBizStatus(BizStatusEnum.NORMAL.getCode());
        memberPreDeTask.setIsDelete(DeleteEnum.NO.getCode());
        return memberPreDeTask;
    }

    private BizStatusHistory buildBizStatusHistory(User user, String remark, BizStatusEnum bizStatus) {
        BizStatusHistory bizStatusHistory = new BizStatusHistory();
        bizStatusHistory.setGroupId(user.getGroupId());
        bizStatusHistory.setProjectId(user.getProjectId());
        bizStatusHistory.setBusId(user.getId().toString());
        bizStatusHistory.setBusType(BusTypeEnum.USER.getCode());
        bizStatusHistory.setBusStatus(bizStatus.getCode());
        bizStatusHistory.setRemark(remark);
        bizStatusHistory.setCreaterId(0L);
        bizStatusHistory.setCreater("");
        bizStatusHistory.setCreateTime(LocalDateTime.now());
        bizStatusHistory.setUpdaterId(0L);
        bizStatusHistory.setUpdater("");
        bizStatusHistory.setUpdateTime(LocalDateTime.now());
        bizStatusHistory.setBizStatus(BizStatusEnum.NORMAL.getCode());
        bizStatusHistory.setIsDelete(DeleteEnum.NO.getCode());
        return bizStatusHistory;
    }

    /**
     * 导出集团层用户列表
     *
     * @param param 查询参数
     * @return
     */
    public Boolean ExportUserList(UserWrapperPageParam param) {
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }
        StringBuilder sqlBuilder = new StringBuilder();
        if (StringUtils.isNotEmpty(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and u.mobile=''{0}''", param.getMobile()));
        }
        if (param.getBizStatus() != null) {
            sqlBuilder.append(MessageFormat.format(" and u.biz_status={0}", param.getBizStatus().toString()));
        }
        if (param.getBizStatus() == null) {
            sqlBuilder.append(" and u.biz_status in (1,2)");
        }
        if (param.getBlackOrWhite() != null) {
            sqlBuilder.append(MessageFormat.format(" and u.black_or_white={0}", param.getBlackOrWhite().toString()));
        }
        if (param.getId() != null) {
            sqlBuilder.append(MessageFormat.format(" and u.id={0}", param.getId().toString()));
        }
        if (param.getCreateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and u.create_time>=''{0}''", param.getCreateTimeStart()));
        }
        if (param.getCreateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and u.create_time<''{0}''", param.getCreateTimeEnd()));
        }
        if (param.getRegistedProjectId() != null) {
            sqlBuilder.append(MessageFormat.format(" and u.project_id={0}", param.getRegistedProjectId().toString()));
        }
        if (param.getDataSource() != null) {
            sqlBuilder.append(MessageFormat.format(" and u.data_source={0}", param.getDataSource().toString()));
        }
        if (param.getOriginSystem() != null) {
            sqlBuilder.append(MessageFormat.format(" and u.origin_system={0}", param.getOriginSystem().toString()));
        }
        if (StringUtils.isNotEmpty(param.getUserName())) {
            sqlBuilder.append(MessageFormat.format(" and ui.user_name=''{0}''", param.getUserName()));
        }
        if (param.getGender() != null) {
            sqlBuilder.append(MessageFormat.format(" and ui.gender={0}", param.getGender().toString()));
        }
        if (param.getAgeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and ui.age>={0}", param.getAgeStart().toString()));
        }
        if (param.getAgeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and ui.age<{0}", param.getAgeEnd().toString()));
        }
        if (param.getBirthYearStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and YEAR(ui.birthday)>={0}", param.getBirthYearStart().toString()));
        }
        if (param.getBirthYearEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and YEAR(ui.birthday)<{0}", param.getBirthYearEnd().toString()));
        }
        if (param.getBirthMonthStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and MONTH(ui.birthday)>={0}", param.getBirthMonthStart().toString()));
        }
        if (param.getBirthMonthEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and MONTH(ui.birthday)<{0}", param.getBirthMonthEnd().toString()));
        }
        if (param.getBirthDayStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and Day(ui.birthday)>={0}", param.getBirthDayStart().toString()));
        }
        if (param.getBirthDayEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and Day(ui.birthday)<{0}", param.getBirthDayEnd().toString()));
        }
        if (param.getCredentialsType() != null) {
            sqlBuilder.append(MessageFormat.format(" and ui.credentials_type={0}", param.getCredentialsType().toString()));
        }
        if (StringUtils.isNotEmpty(param.getCredentials())) {
            sqlBuilder.append(MessageFormat.format(" and ui.credentials=''{0}''", param.getCredentials()));
        }
        if (param.getEducation() != null) {
            sqlBuilder.append(MessageFormat.format(" and ui.education={0}", param.getEducation().toString()));
        }
        if (param.getHasChildren() != null) {
            sqlBuilder.append(MessageFormat.format(" and ui.has_children={0}", param.getHasChildren().toString()));
        }
        if (param.getProvinceId() != null) {
            sqlBuilder.append(MessageFormat.format(" and ui.province_id={0}", param.getProvinceId().toString()));
        }
        if (param.getCityId() != null) {
            sqlBuilder.append(MessageFormat.format(" and ui.city_id={0}", param.getCityId().toString()));
        }
        if (param.getDistrcitsId() != null) {
            sqlBuilder.append(MessageFormat.format(" and ui.districts_id={0}", param.getDistrcitsId().toString()));
        }
        if (StringUtils.isNotEmpty(param.getBusiness())) {
            sqlBuilder.append(MessageFormat.format(" and ui.business=''{0}''", param.getBusiness()));
        }
        if (param.getChildBirthMonthStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and (MONTH(ui.child_birthday1)>={0} or MONTH(ui.child_birthday2)>={0} or MONTH(ui.child_birthday3)>={0})", param.getChildBirthMonthStart().toString()));
        }
        if (param.getChildBirthMonthEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and (MONTH(ui.child_birthday1)<{0} or MONTH(ui.child_birthday2)<{0} or MONTH(ui.child_birthday3)<{0})", param.getChildBirthMonthEnd().toString()));
        }
        if (param.getChildBirthDayStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and (DAY(ui.child_birthday1)>={0} or DAY(ui.child_birthday2)>={0} or DAY(ui.child_birthday3)>={0})", param.getChildBirthDayStart().toString()));
        }
        if (param.getChildBirthDayEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and (DAY(ui.child_birthday1)<{0} or DAY(ui.child_birthday2)<{0} or DAY(ui.child_birthday3)<{0})", param.getChildBirthDayEnd().toString()));
        }
        if (param.getUpdateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and ui.update_time>=''{0}''", param.getUpdateTimeStart()));
        }
        if (param.getUpdateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and ui.update_time<''{0}''", param.getUpdateTimeEnd()));
        }
//        sqlBuilder.append(" ) as t where 1=1");
        if (param.getActivatedProjectId() != null) {
            sqlBuilder.append(MessageFormat.format(" and ua.project_id in ({0})", param.getActivatedProjectId().toString()));
        }
        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(0L);
        task.setExportDataSource(organize.getName());
        task.setTaskType(ExportTaskTypeEnum.USERLIST.getCode());
        task.setTaskName(ExportTaskTypeEnum.USERLIST.getDesc());
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }

    /**
     * 填充项目名称
     *
     * @param users
     */
    private void fillProjectNames(List<UserDataWrapper> users) {
        String projectIdString = users.stream()
                .filter(t -> StringUtils.isNotBlank(t.getProjectIds()))
                .map(t -> t.getProjectIds()).collect(Collectors.joining(","));
        if (StringUtils.isBlank(projectIdString)) {
            return;
        }

        List<Long> projectIds = Arrays.stream(projectIdString.split(",")).distinct()
                .map(t -> Long.parseLong(t.trim())).collect(Collectors.toList());

        if (!projectIds.isEmpty()) {
            List<ProjectBase> projectBases = projectRepository.selectProjectNamesById(projectIds);
            for (UserDataWrapper user : users) {
                List<ProjectBase> projectBaseList = projectBases.stream()
                        .filter(t -> StringUtils.isNotBlank(user.getProjectIds()) && Arrays.asList(user.getProjectIds().split(",")).contains(t.getId().toString()))
                        .collect(Collectors.toList());
                user.setProjectNames(projectBaseList.stream().map(t -> t.getName()).collect(Collectors.joining(",")));
            }
        }
    }
}
