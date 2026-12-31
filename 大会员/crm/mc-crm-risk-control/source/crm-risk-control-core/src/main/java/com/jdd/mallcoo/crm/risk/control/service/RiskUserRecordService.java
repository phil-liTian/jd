package com.jdd.mallcoo.crm.risk.control.service;

import com.jdd.mallcoo.crm.risk.control.contract.request.RiskUserRecordInsertRequest;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserHistory;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.code.MpBizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.enums.BlackWhiteOperateEnum;
import com.jdd.mallcoo.crm.risk.control.repository.RiskUserHistoryRepository;
import com.jdd.mallcoo.crm.risk.control.repository.RiskUserRecordRepository;
import com.jdd.mallcoo.crm.risk.control.service.common.UserDataService;
import com.jdd.mallcoo.risk.control.common.exception.BizException;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Service
public class RiskUserRecordService {

    @Autowired
    private RiskUserRecordService self;

    @Autowired
    private RiskUserRecordRepository riskUserRecordRepository;

    @Autowired
    private RiskUserHistoryRepository riskUserHistoryRepository;

    @Autowired
    private UserDataService userDataService;

    /**
     * 添加用户到黑白名单
     *
     * @param request
     * @return
     */
    public boolean insert(@NotNull RiskUserRecordInsertRequest request) {
        self.insertCode(request);

        // 更新 crm 黑白名单
        return userDataService.updateUserBlackWhite(request.getUserId(), request.getProjectId(), request.getOperateType());
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean insertCode(@NotNull RiskUserRecordInsertRequest request) {
        // 判断用户是否在特殊名单中
        RiskUserRecord riskUserRecord = riskUserRecordRepository.getByUserId(request.getGroupId(), request.getUserId());
        if (riskUserRecord != null && riskUserRecord.getBlackWhite().equals(request.getOperateType())) {
            String errorMsg = BlackWhiteOperateEnum.TO_BLACK.getCode() == request.getOperateType() ? "用户已在黑名单中" : "用户已在白名单中";
            throw new BizException(MpBizCodeEnum.USER_ALREADY_IN_BLACK_OR_WHITE.getCode(), errorMsg);
        }

        if (riskUserRecord != null) {
            riskUserRecord.setBlackWhite(request.getOperateType());
            riskUserRecord.setMarkId(request.getOperatorId());
            riskUserRecord.setMarker(request.getOperatorName());
            riskUserRecord.setMarkTime(LocalDateTime.now());
            riskUserRecordRepository.updateById(riskUserRecord);
        } else {
            riskUserRecord = new RiskUserRecord();
            riskUserRecord.setGroupId(request.getGroupId());
            riskUserRecord.setProjectId(request.getProjectId());
            riskUserRecord.setUserId(request.getUserId());
            riskUserRecord.setMobile(request.getMobile());
            riskUserRecord.setBlackWhite(request.getOperateType());
            riskUserRecord.setMarkId(request.getOperatorId());
            riskUserRecord.setMarker(request.getOperatorName());
            riskUserRecord.setMarkTime(LocalDateTime.now());
            riskUserRecordRepository.insert(riskUserRecord);
        }

        RiskUserHistory riskUserHistory = new RiskUserHistory();
        riskUserHistory.setGroupId(riskUserRecord.getGroupId());
        riskUserHistory.setProjectId(riskUserRecord.getProjectId());
        riskUserHistory.setUserId(riskUserRecord.getUserId());
        riskUserHistory.setOperateType(request.getOperateType());
        riskUserHistory.setOperateRemark(request.getRemark());
        riskUserHistory.setCreaterId(request.getOperatorId());
        riskUserHistory.setCreater(request.getOperatorName());
        riskUserHistory.setUpdaterId(request.getOperatorId());
        riskUserHistory.setUpdater(request.getOperatorName());
        riskUserHistory.setOperateRemark(request.getRemark());
        riskUserHistory.setMobile(riskUserRecord.getMobile());
        riskUserHistoryRepository.insert(riskUserHistory);

        return true;
    }
}
