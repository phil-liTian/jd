package com.jd.mallcoo.crm.service;

import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.client.CrmRiskApi;
import com.jd.mallcoo.crm.client.vo.RiskUserInsertRequest;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.utils.ResultVOUtil;
import com.jd.mallcoo.crm.contract.request.ActiveProjectListRequest;
import com.jd.mallcoo.crm.contract.request.ActiveProjectRequest;
import com.jd.mallcoo.crm.contract.request.UserBlackWhiteListRequest;
import com.jd.mallcoo.crm.contract.request.UserBlackWhiteRequest;
import com.jd.mallcoo.crm.contract.response.dto.UserSimple2DTO;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.openapi.contract.RiskUserAuditHistoryInsertRequest;
import com.jd.mallcoo.crm.openapi.contract.RiskUserRecordInsertDTORequest;
import com.jd.mallcoo.crm.openapi.contract.RiskUserRecordInsertRequest;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotBlank;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-04
 */
@Service
public class UserService {

    @Autowired
    private UserRepository userRepository;

    @Autowired
    private UserInfoRepository userInfoRepository;

    @Autowired
    private MemberRepository memberRepository;

    @Autowired
    private ProjectRepository projectRepository;

    @Autowired
    private UserActiveRepository userActiveRepository;

    @Autowired
    private CrmRiskApi crmRiskApi;

    @Autowired
    private MessageKeeperContext messageKeeperContext;

    public UserSimple2DTO getSimple(Long groupId, Long projectId, @NotBlank String mobile) {
        User user = userRepository.getByMobile(groupId, mobile);
        if (user == null) {
            return null;
        }

        UserInfo userInfo = userInfoRepository.getByUserId(user.getId());

        UserSimple2DTO result = new UserSimple2DTO();
        result.setId(user.getId());
        result.setMobile(mobile);
        result.setUserName(userInfo == null ? null : userInfo.getUserName());
        result.setBlackWhite(user.getBlackOrWhite());
        result.setGroupId(user.getGroupId());
        result.setProjectId(user.getProjectId());

        if (projectId != null) {
            Member member = memberRepository.getByProjectId(projectId, user.getId());
            result.setMemberId(member == null ? null : member.getId());
        }

        return result;
    }

    public UserSimple2DTO getSimple(Long userId, Long projectId) {
        User user = userRepository.getUserById(userId);
        if (user == null) {
            return null;
        }

        UserInfo userInfo = userInfoRepository.getByUserId(user.getId());

        UserSimple2DTO result = new UserSimple2DTO();
        result.setId(user.getId());
        result.setMobile(user.getMobile());
        result.setUserName(userInfo == null ? null : userInfo.getUserName());
        result.setBlackWhite(user.getBlackOrWhite());
        result.setGroupId(user.getGroupId());
        result.setProjectId(user.getProjectId());
        if (projectId != null) {
            Member member = memberRepository.getByProjectId(projectId, user.getId());
            result.setMemberId(member == null ? null : member.getId());
        }

        return result;
    }


    public List<UserSimple2DTO> getSimpleList(List<Long> userId, List<String> mobiles, Long groupId) {
        List<User> users = userRepository.getUserByIds(userId, mobiles, groupId);
        if (CollectionUtils.isEmpty(users)) {
            return new ArrayList<>();
        }
        List<UserSimple2DTO> resList = new ArrayList<>();
        for (var user : users) {
            //UserInfo userInfo = userInfoRepository.getByUserId(user.getId());
            UserSimple2DTO result = new UserSimple2DTO();
            result.setId(user.getId());
            result.setMobile(user.getMobile());
            //result.setUserName(userInfo == null ? null : userInfo.getUserName());
            result.setBlackWhite(user.getBlackOrWhite());
            result.setGroupId(user.getGroupId());
            result.setProjectId(user.getProjectId());
            resList.add(result);
        }
        return resList;
    }

    public boolean updateUserBlackWhite(UserBlackWhiteRequest request) {
        User user = userRepository.getUserById(request.getUserId());
        if (user == null || user.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.USER_NOT_EXISTS);
        }

        user.setBlackOrWhite(request.getBlackWhite());
        userRepository.updateById(user);

        messageKeeperContext.getKeeper(MessageTypeEnum.USER_RISK_TYPE_CHANGE_EVENT)
                .save(MessageBuilder.buildUserRiskTypeEvent(user));

        return true;
    }

    public boolean updateUserBlackWhiteList(UserBlackWhiteListRequest request) {
        if (request.getGroupId() == null) {
            throw new BizException(MpBizCodeEnum.GROUP_ID_INVALID);
        }
        if (!CollectionUtils.isEmpty(request.getUserBlackWhites())) {
            for (var item : request.getUserBlackWhites()) {
                if (item.getUserId() == null) {
                    item.setUserId(0L);
                }
                User user = null;
                if (item.getUserId().longValue() > 0) {
                    user = userRepository.getUserById(item.getUserId());
                } else if (!StringUtils.isNotBlank(item.getMobile())) {
                    user = userRepository.getByMobile(request.getGroupId(), item.getMobile());
                }

                if (user == null || user.getBizStatus().equals(BizStatusEnum.DELETED.getCode()) || user.getGroupId().longValue() != request.getGroupId().longValue()) {
                    //ow new BizException(MpBizCodeEnum.USER_NOT_EXISTS);
                } else {
                    user.setBlackOrWhite(item.getBlackWhite());
                    userRepository.updateById(user);
                    messageKeeperContext.getKeeper(MessageTypeEnum.USER_RISK_TYPE_CHANGE_EVENT)
                            .save(MessageBuilder.buildUserRiskTypeEvent(user));
                }
            }
        }


        return true;
    }


    public BizResult markRiskUser(RiskUserAuditHistoryInsertRequest request) {
        User user = userRepository.getUserById(request.getUserId());
        user = Optional.ofNullable(user).orElseThrow(() -> new BizException(BizCodeEnum.USER_NOT_EXIST));

        Project project = projectRepository.selectById(request.getProjectId());
        project = Optional.ofNullable(project).orElseThrow(() -> new BizException(BizCodeEnum.PROJECT_NOT_EXIST));

        RiskUserInsertRequest apiRequest = new RiskUserInsertRequest();
        apiRequest.setGroupId(project.getGroupId());
        apiRequest.setProjectId(request.getProjectId());
        apiRequest.setProjectName(project.getPjName());
        apiRequest.setUserId(request.getUserId());
        apiRequest.setMobile(user.getMobile());
        apiRequest.setRiskType(request.getRiskType());
        apiRequest.setRiskTime(request.getRiskTime());
        apiRequest.setRiskReason(request.getRiskReason());
        apiRequest.setRiskConsumeList(request.getRiskConsumeList());

        ResultVO<BizResult> resultVO = crmRiskApi.insertRiskUser(apiRequest);

        ResultVOUtil.checkResultVO(resultVO);

        return resultVO.data;
    }

    /**
     * 新增异常用户
     *
     * @param request
     * @return
     */
    public BizResult riskuserInsert(RiskUserRecordInsertDTORequest request) {
        User user = userRepository.getUserById(request.getUserId());
        user = Optional.ofNullable(user).orElseThrow(() -> new BizException(BizCodeEnum.USER_NOT_EXIST));

        Project project = projectRepository.selectById(request.getProjectId());
        project = Optional.ofNullable(project).orElseThrow(() -> new BizException(BizCodeEnum.PROJECT_NOT_EXIST));
        RiskUserRecordInsertRequest request1 = new RiskUserRecordInsertRequest();
        request1.setGroupId(project.getGroupId());
        request1.setProjectId(request.getProjectId());
        request1.setUserId(request.getUserId());
        request1.setMobile(user.getMobile());
        request1.setOperateType(request.getOperateType());
        request1.setRemark(request.getRemark());
        request1.setOperatorId(request.getOperatorId());
        request1.setOperatorName(request.getOperatorName());
        ResultVO<BizResult> resultVO = crmRiskApi.riskuserInsert(request1);

        ResultVOUtil.checkResultVO(resultVO);

        return resultVO.data;
    }


    /**
     * 激活项目
     *
     * @param request
     * @return
     */
    public boolean activeProject(ActiveProjectRequest request) {
        User user = userRepository.getUserById(request.getUserId());
        if (user == null || BizStatusEnum.NORMAL.getCode() != user.getBizStatus()) {
            throw new BizException(BizCodeEnum.USER_NOT_NORMAL);
        }

        Project project = projectRepository.selectById(request.getProjectId());
        if (project == null || BizStatusEnum.NORMAL.getCode() != project.getBizStatus()) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_NORMAL);
        }

        // 若已经激活，则返回激活成功
        UserActive userActive = userActiveRepository.getByProjectIdAndUserId(request.getProjectId(), request.getUserId());
        if (userActive != null) {
            return true;
        }

        userActive = new UserActive();
        userActive.setGroupId(project.getGroupId());
        userActive.setProjectId(project.getId());
        userActive.setUserId(user.getId());
        userActive.setActiveTime(LocalDateTime.now());

        return userActiveRepository.insert(userActive) == 1;
    }

    /**
     * 激活项目
     *
     * @param request
     * @return
     */
    public boolean activeProjectList(ActiveProjectListRequest request) {
        if (CollectionUtils.isEmpty(request.getUserIds())) {
            return true;
        }

        Project project = projectRepository.selectById(request.getProjectId());
        if (project == null || BizStatusEnum.NORMAL.getCode() != project.getBizStatus()) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_NORMAL);
        }
        List<UserActive> userActives = userActiveRepository.getByProjectIdAndUserIds(request.getProjectId(), request.getUserIds());

        Map<Long, UserActive> userActiveMap = userActives.stream()
                .collect(Collectors.toMap(
                        UserActive::getUserId,  // key mapper - 使用getUserId方法获取key
                        userActive -> userActive,  // value mapper - 值就是UserActive对象本身
                        (existing, replacement) -> existing  // 合并函数 - 当key冲突时保留现有值
                ));
        List<UserActive> listSave = new ArrayList<>();
        for (var userId : request.getUserIds()) {
            if (userActiveMap.containsKey(userId)) {
                continue;
            }
            var userActive = new UserActive();
            userActive.setGroupId(project.getGroupId());
            userActive.setProjectId(project.getId());
            userActive.setUserId(userId);
            userActive.setActiveTime(LocalDateTime.now());
            listSave.add(userActive);
            if (listSave.size() >= 500) {
                userActiveRepository.saveBatch(listSave);
                listSave.clear();
            }
        }
        if (listSave.size() >= 1) {
            userActiveRepository.saveBatch(listSave);
            listSave.clear();
        }
        return true;
    }
}
