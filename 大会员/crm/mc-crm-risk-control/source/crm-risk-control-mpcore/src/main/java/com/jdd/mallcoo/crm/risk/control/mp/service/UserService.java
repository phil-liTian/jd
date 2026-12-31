package com.jdd.mallcoo.crm.risk.control.mp.service;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PermissionDTO;
import com.jdd.mallcoo.crm.risk.control.code.BizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.code.MpBizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.mp.domain.UserSimple;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.UserMapping;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskUserRecordRepository;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.UserDataService;
import com.jdd.mallcoo.risk.control.common.exception.BizException;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.UserSimple2DTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-16
 */
@Service
public class UserService {

    @Autowired
    private UserDataService userDataService;

    @Autowired
    private RiskUserRecordRepository riskUserRecordRepository;

    /**
     * 查询用户简要信息
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @param mobile    手机号
     * @return
     */
    public UserSimple2DTO getUserSimple(Long groupId, Long projectId, String mobile) {
        UserSimple userSimple = userDataService.getUserSimple(groupId, projectId, mobile);

        var res = UserMapping.INSTANCE.toDTO(userSimple);
        if (res != null) {
            res.setRuleIds(new ArrayList<>());
            RiskUserRecord riskUserRecord = riskUserRecordRepository.getByUserId(groupId, userSimple.getId());
            if (riskUserRecord == null) {
                if (StringUtils.isNotBlank(mobile)) {
                    riskUserRecord = riskUserRecordRepository.getByMobile(groupId, mobile);
                }
            }
            if (riskUserRecord != null) {
                res.setBlackWhite(riskUserRecord.getBlackWhite());
                res.setStartTime(riskUserRecord.getStartTime());
                res.setEndTime(riskUserRecord.getEndTime());
                if (StringUtils.isNotBlank(riskUserRecord.getRuleIds())) {
                    List<Long> ruleIds = JSON.parseArray(riskUserRecord.getRuleIds(), Long.class);
                    res.setRuleIds(ruleIds);
                }
                if (riskUserRecord.getStartTime() != null && riskUserRecord.getEndTime() != null) {
                    if (riskUserRecord.getStartTime().isBefore(LocalDateTime.now()) && riskUserRecord.getEndTime().isAfter(LocalDateTime.now())) {
                        res.setMarkerStatus(1);
                    } else {
                        res.setMarkerStatus(2);
                    }
                } else {
                    res.setMarkerStatus(1);
                }
            }

        } else {
            RiskUserRecord riskUserRecord = riskUserRecordRepository.getByMobile(groupId, mobile);
            if (riskUserRecord != null) {
                res = new UserSimple2DTO();
                res.setRuleIds(new ArrayList<>());
                res.setId(0L);
                res.setMobile(mobile);
                res.setUserName("");
                res.setMemberId(0L);
                res.setGroupId(groupId);
                res.setProjectId(riskUserRecord.getProjectId());
                res.setBlackWhite(riskUserRecord.getBlackWhite());
                res.setStartTime(riskUserRecord.getStartTime());
                res.setEndTime(riskUserRecord.getEndTime());
                if (StringUtils.isNotBlank(riskUserRecord.getRuleIds())) {
                    List<Long> ruleIds = JSON.parseArray(riskUserRecord.getRuleIds(), Long.class);
                    res.setRuleIds(ruleIds);
                }
                if (riskUserRecord.getStartTime() != null && riskUserRecord.getEndTime() != null) {
                    if (riskUserRecord.getStartTime().isBefore(LocalDateTime.now()) && riskUserRecord.getEndTime().isAfter(LocalDateTime.now())) {
                        res.setMarkerStatus(1);
                    } else {
                        res.setMarkerStatus(2);
                    }
                } else {
                    res.setMarkerStatus(1);
                }
            }
        }
        return res;
    }

    /**
     * 查询用户简要信息
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @param userId    手机号
     * @return
     */
    public UserSimple2DTO getUserSimple(Long groupId, Long projectId, Long userId, String mobile) {
        if (userId == null) {
            userId = 0L;
        }
        if (userId.longValue() <= 0 && StringUtils.isBlank(mobile)) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "用户id和手机号不能同时为空");
        }
        UserSimple userSimple = null;
        if (userId.longValue() > 0) {
            userSimple = userDataService.getUserSimple(groupId, projectId, userId);
        }
        if (userSimple == null) {
            if (StringUtils.isNotBlank(mobile)) {
                userSimple = userDataService.getUserSimple(groupId, projectId, mobile);
            }

        }
        var res = UserMapping.INSTANCE.toDTO(userSimple);
        if (res != null) {
            res.setRuleIds(new ArrayList<>());
            RiskUserRecord riskUserRecord = riskUserRecordRepository.getByUserId(groupId, userId);
            if (riskUserRecord == null) {
                if (StringUtils.isNotBlank(mobile)) {
                    riskUserRecord = riskUserRecordRepository.getByMobile(groupId, mobile);
                }
            }
            if (riskUserRecord != null) {
                res.setBlackWhite(riskUserRecord.getBlackWhite());
                res.setStartTime(riskUserRecord.getStartTime());
                res.setEndTime(riskUserRecord.getEndTime());
                if (StringUtils.isNotBlank(riskUserRecord.getRuleIds())) {
                    List<Long> ruleIds = JSON.parseArray(riskUserRecord.getRuleIds(), Long.class);
                    res.setRuleIds(ruleIds);
                }
                if (riskUserRecord.getStartTime() != null && riskUserRecord.getEndTime() != null) {
                    if (riskUserRecord.getStartTime().isBefore(LocalDateTime.now()) && riskUserRecord.getEndTime().isAfter(LocalDateTime.now())) {
                        res.setMarkerStatus(1);
                    } else {
                        res.setMarkerStatus(2);
                    }
                } else {
                    res.setMarkerStatus(1);
                }
            }

        } else {
            RiskUserRecord riskUserRecord = riskUserRecordRepository.getByUserId(groupId, userId);
            if (riskUserRecord == null) {
                if (StringUtils.isNotBlank(mobile)) {
                    riskUserRecord = riskUserRecordRepository.getByMobile(groupId, mobile);
                }
            }
            if (riskUserRecord != null) {
                res = new UserSimple2DTO();
                res.setRuleIds(new ArrayList<>());
                res.setId(0L);
                res.setMobile(mobile);
                res.setUserName("");
                res.setMemberId(0L);
                res.setGroupId(groupId);
                res.setProjectId(riskUserRecord.getProjectId());
                res.setBlackWhite(riskUserRecord.getBlackWhite());
                res.setStartTime(riskUserRecord.getStartTime());
                res.setEndTime(riskUserRecord.getEndTime());
                if (StringUtils.isNotBlank(riskUserRecord.getRuleIds())) {
                    List<Long> ruleIds = JSON.parseArray(riskUserRecord.getRuleIds(), Long.class);
                    res.setRuleIds(ruleIds);
                }
                if (riskUserRecord.getStartTime() != null && riskUserRecord.getEndTime() != null) {
                    if (riskUserRecord.getStartTime().isBefore(LocalDateTime.now()) && riskUserRecord.getEndTime().isAfter(LocalDateTime.now())) {
                        res.setMarkerStatus(1);
                    } else {
                        res.setMarkerStatus(2);
                    }
                } else {
                    res.setMarkerStatus(1);
                }
            }
        }

        return res;

    }

    public CMSUserDTO getCurrentUser(String token) {
        return userDataService.getCurrentUser(token);
    }

    public List<PermissionDTO> getPermissions(String token) {
        return userDataService.getPermissions(token);
    }
}
