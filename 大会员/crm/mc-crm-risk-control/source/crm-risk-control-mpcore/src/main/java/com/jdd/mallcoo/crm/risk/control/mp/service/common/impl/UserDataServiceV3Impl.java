package com.jdd.mallcoo.crm.risk.control.mp.service.common.impl;

import com.google.common.collect.Lists;

import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PermissionDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.mp.client.CrmV3Api;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.*;
import com.jdd.mallcoo.crm.risk.control.mp.domain.*;
import com.jdd.mallcoo.crm.risk.control.enums.UserRiskTypeEnum;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.UserMapping;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskUserRecordRepository;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.UserDataService;
import com.jdd.mallcoo.risk.control.common.utils.ResultVOUtil;
import org.apache.commons.lang3.NotImplementedException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;
import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
public class UserDataServiceV3Impl implements UserDataService {

    @Autowired
    private CrmV3Api crmV3Api;

    @Autowired
    private RiskUserRecordRepository riskUserRecordRepository;

    @Override
    public UserSimple getUserSimple(Long groupId, Long projectId, @NotNull String mobile) {
        ResultVO<BizResult<UserSimpleVO>> resultVO = crmV3Api.getUserSimple(groupId, projectId, mobile);
        ResultVOUtil.checkResultVOT(resultVO);

        if (resultVO.data.data == null) {
            return null;
        }

        UserSimple userSimple = buildResult(groupId, resultVO.data.data);

        return userSimple;
    }

    @Override
    public UserSimple getUserSimple(Long groupId, Long projectId, Long userId) {
        ResultVO<BizResult<UserSimpleVO>> resultVO = crmV3Api.getUserSimple(userId, projectId);
        ResultVOUtil.checkResultVOT(resultVO);

        if (resultVO.data.data == null) {
            return null;
        }

        UserSimple userSimple = buildResult(groupId, resultVO.data.data);

        return userSimple;
    }

    @Override
    public boolean updateUserBlackWhite(Long userId, Long groupId, Integer blackWhite) {
        UserBlackWhiteRequest request = new UserBlackWhiteRequest();
        request.setUserId(userId);
        request.setBlackWhite(blackWhite);

        ResultVO<BizResult> resultVO = crmV3Api.updateUserBlackWhite(request);

        //ResultVOUtil.checkResultVO(resultVO);

        return true;
    }


    @Override
    public CMSUserDTO getCurrentUser(String token) {
        throw new NotImplementedException();
    }

    @Override
    public List<PermissionDTO> getPermissions(String token) {
        throw new NotImplementedException();
    }

    @Override
    public boolean activeProject(Long userId, Long projectId) {
        ActiveUserRequest request = new ActiveUserRequest();
        request.setUserId(userId);
        request.setProjectId(projectId);

        ResultVO<BizResult> resultVO = crmV3Api.activeProject(request);
        ResultVOUtil.checkResultVO(resultVO);
        return true;
    }

    @Override
    public boolean exportTaskInsert(ExportTaskSaveParam param) {
        ExportTaskSaveRequest request2 = new ExportTaskSaveRequest();
        request2.setGroupId(param.getGroupId());
        request2.setProjectId(param.getProjectId());
        request2.setTaskName(param.getTaskName());
        request2.setTaskType(param.getTaskType());
        request2.setSqlWhere(param.getSqlWhere());
        request2.setPageSize(param.getPageSize());
        request2.setExportCount(param.getExportCount());
        request2.setExportDataSource(param.getExportDataSource());
        request2.setDownloadDesc(param.getDownloadDesc());
        request2.setCreaterId(param.getCreaterId());
        request2.setCreater(param.getCreater());
        request2.setDataControl(param.getDataControl());
        ResultVO<BizResult> resultVO = crmV3Api.exportTaskInsert(request2);
        ResultVOUtil.checkResultVO(resultVO);
        return true;
    }


    @Override
    public boolean activeProjectList(List<Long> userIds, Long projectId) {
        if (projectId == null || CollectionUtils.isEmpty(userIds)) {
            return true;
        }

        ActiveProjectListRequest request = new ActiveProjectListRequest();
        request.setUserIds(userIds);
        request.setProjectId(projectId);

        ResultVO<BizResult> resultVO = crmV3Api.activeProjectList(request);
        ResultVOUtil.checkResultVO(resultVO);
        return true;
    }

    @Override
    public boolean updateUserBlackWhiteList(UserBlackWhiteListParam request) {
        UserBlackWhiteListRequest request_c = new UserBlackWhiteListRequest();
        request_c.setGroupId(request.getGroupId());

        if (CollectionUtils.isEmpty(request.getUserBlackWhites())) {
            return true;
        }
        List<UserBlackWhiteRequest> userBlackWhiteParamList = new ArrayList<>();
        for (var item : request.getUserBlackWhites()) {
            UserBlackWhiteRequest obj = new UserBlackWhiteRequest();
            obj.setMobile(item.getMobile());
            obj.setUserId(item.getUserId());
            obj.setBlackWhite(item.getBlackWhite());
            userBlackWhiteParamList.add(obj);
        }
        request_c.setUserBlackWhites(userBlackWhiteParamList);
        ResultVO<BizResult> resultVO = crmV3Api.updateUserBlackWhiteList(request_c);
        //ResultVOUtil.checkResultVO(resultVO);
        return true;
    }

    @Override
    public List<UserSimple> getUserSimpleList(UserSimpleListParam request) {
        UserSimpleListRequest request1 = new UserSimpleListRequest();
        request1.setGroupId(request.getGroupId());
        request1.setUserId(request.getUserId());
        request1.setMobiles(request.getMobiles());

        ResultVO<BizResult<List<UserSimpleVO>>> resultVO = crmV3Api.getUserSimpleList(request1);
        ResultVOUtil.checkResultVOT(resultVO);

        if (resultVO.data.data == null) {
            return null;
        }
        List<UserSimple> userSimpleList = UserMapping.INSTANCE.toUserSimpleList(resultVO.data.data);
        return userSimpleList;
    }

    private UserSimple buildResult(Long groupId, UserSimpleVO userSimpleVO) {
        UserSimple userSimple = UserMapping.INSTANCE.toUserSimple(userSimpleVO);

        // 用户黑白名单，以风控系统中的数据为准
        RiskUserRecord riskUserRecord = riskUserRecordRepository.getByUserId(groupId, userSimple.getId());
        Integer blackWhite = riskUserRecord == null ? UserRiskTypeEnum.NONE.getCode() : riskUserRecord.getBlackWhite();
        userSimple.setBlackWhite(blackWhite);
        return userSimple;
    }
}
