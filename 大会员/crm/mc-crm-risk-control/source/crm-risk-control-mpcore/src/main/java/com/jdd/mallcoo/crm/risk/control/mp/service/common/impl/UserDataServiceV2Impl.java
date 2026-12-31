package com.jdd.mallcoo.crm.risk.control.mp.service.common.impl;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PermissionDTO;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.mp.client.CrmV2Api;
import com.jdd.mallcoo.crm.risk.control.mp.client.UserV2Api;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.MemberQueryRequest;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.MemberVO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.UserBlackWhite2Request;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.UserInfoVO;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ExportTaskSaveParam;
import com.jdd.mallcoo.crm.risk.control.mp.domain.UserBlackWhiteListParam;
import com.jdd.mallcoo.crm.risk.control.mp.domain.UserSimple;
import com.jdd.mallcoo.crm.risk.control.enums.UserRiskTypeEnum;
import com.jdd.mallcoo.crm.risk.control.mp.domain.UserSimpleListParam;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskUserRecordRepository;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.UserDataService;
import com.jdd.mallcoo.risk.control.common.utils.CrmV2ResultUtil;
import com.jdd.mallcoo.risk.control.common.vo.CrmV2Result;
import com.jdd.mallcoo.risk.control.common.vo.ResultVO3;
import org.apache.commons.lang3.NotImplementedException;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
public class UserDataServiceV2Impl implements UserDataService {

    @Autowired
    private CrmV2Api crmV2Api;

    @Autowired
    private UserV2Api userV2Api;

    @Autowired
    private RiskUserRecordRepository riskUserRecordRepository;

    @Override
    public UserSimple getUserSimple(Long groupId, Long projectId, @NotNull String mobile) {
        MemberQueryRequest request = new MemberQueryRequest();
        request.setGroupId(groupId);
        request.setMobile(mobile);

        CrmV2Result<MemberVO> resultVO = crmV2Api.getMember(request);
        CrmV2ResultUtil.checkResultVOT(resultVO);

        if (resultVO.getData() == null) {
            return null;
        }

        UserSimple userSimple = buildResult(groupId, resultVO.getData());

        return userSimple;
    }

    @Override
    public UserSimple getUserSimple(Long groupId, Long projectId, Long userId) {
        MemberQueryRequest request = new MemberQueryRequest();
        request.setGroupId(groupId);
        request.setProjectId(projectId);
        request.setUserId(userId);

        CrmV2Result<MemberVO> resultVO = crmV2Api.getMember(request);
        CrmV2ResultUtil.checkResultVOT(resultVO);

        if (resultVO.getData() == null) {
            return null;
        }

        UserSimple userSimple = buildResult(groupId, resultVO.getData());

        return userSimple;
    }

    @Override
    public boolean updateUserBlackWhite(Long userId, Long groupId, Integer blackWhite) {
        UserBlackWhite2Request request = new UserBlackWhite2Request();
        request.setGroupId(groupId);
        request.setUserId(userId);
        request.setUserAccessType(blackWhite);

        CrmV2Result result = crmV2Api.updateUserBlackWhite(request);
        CrmV2ResultUtil.checkResultVOT(result);
        return true;
    }

    @Override
    public CMSUserDTO getCurrentUser(String token) {
        ResultVO3<CMSUserDTO> resultVO = userV2Api.getCurrentUser(token);
        if (resultVO.getCode() == 1) {
            return resultVO.getData();
        }
        return null;
    }

    @Override
    public List<PermissionDTO> getPermissions(String token) {
        ResultVO3<List<PermissionDTO>> resultVO = userV2Api.getPermissions(token);
        if (resultVO.getCode() == 1) {
            return resultVO.getData();
        }
        return null;
    }

    @Override
    public boolean activeProject(Long userId, Long projectId) {
        throw new NotImplementedException();
    }

    @Override
    public boolean updateUserBlackWhiteList(UserBlackWhiteListParam request) {
        return false;
    }

    @Override
    public List<UserSimple> getUserSimpleList(UserSimpleListParam request) {
        return null;
    }

    @Override
    public boolean activeProjectList(List<Long> userIds, Long projectId) {
        return false;
    }

    @Override
    public boolean exportTaskInsert(ExportTaskSaveParam param) {
        return true;
    }

    private UserSimple buildResult(Long groupId, MemberVO member) {
        UserSimple userSimple = new UserSimple();
        userSimple.setId(member.getUserId());
        userSimple.setMobile(member.getMobile());
        userSimple.setMemberId(member.getMemberId());

        String userInfo = member.getUserInfo();
        if (StringUtils.isNotBlank(userInfo)) {
            UserInfoVO userInfoVO = JSON.parseObject(userInfo, UserInfoVO.class);
            userSimple.setUserName(userInfoVO.getUserName());
        }

        // 用户黑白名单，以风控系统中的数据为准
        RiskUserRecord riskUserRecord = riskUserRecordRepository.getByUserId(groupId, userSimple.getId());
        Integer blackWhite = riskUserRecord == null ? UserRiskTypeEnum.NONE.getCode() : riskUserRecord.getBlackWhite();
        userSimple.setBlackWhite(blackWhite);
        return userSimple;
    }
}
