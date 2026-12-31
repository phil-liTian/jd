package com.jd.mallcoo.cardvoucher.mp.service.audit;

import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultT;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.audit.AuditRecordModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.audit.AuditRuleRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.audit.GetAuditRuleInfoModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.audit.GetAuditRuleInfoRequest;
import com.jd.mallcoo.cardvoucher.entity.auditrule.AuditRuleRecord;
import com.jd.mallcoo.cardvoucher.entity.auditrule.RuleAuditModifyRecord;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.enums.Basic.ActiveStatus;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.mp.repository.auditrule.AuditRuleRecordRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.auditrule.RuleAuditModifyRecordRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.service.common.RuleHandle;
import com.jd.mallcoo.cardvoucher.mp.service.objmapping.AuditRecordMapping;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * 券模板审核service
 * 对应 C#: Mc.CardVoucher.MP.Service.Audit.AuditRuleService
 */
@Service
public class AuditRuleService {

    @Autowired
    private AuditRuleRecordRepository auditRuleRecordRepository;

    @Autowired
    private RuleAuditModifyRecordRepository ruleAuditModifyRecordRepository;

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

    /**
     * 券模板审核
     *
     * @param request    接口入参
     * @param updateID   修改人ID
     * @param updateName 修改名
     * @return 结果
     */
    public Result audit(AuditRuleRequest request, long updateID, String updateName) {
        // 入参及基础数据校验
        Result response = auditCheckRequest(request);
        if (response.getCode() != Code.Success.getCode()) {
            return response;
        }

        // 获取当前要操作的券模板
        CardVoucherRule rule = cardVoucherRuleRepository.getByCVRIDAndMallID(request.getRuleID(), request.getMallID(), 0L, 0L);
        if (rule == null) {
            response.setCode(Code.DataError.getCode());
            response.setMessage(Code.DataError.getDesc());
            return response;
        }

        // 变更券模板激活状态
        response = changeRuleActive(request, rule, updateID, updateName);

        return response;
    }

    /**
     * 变更券模板激活状态
     *
     * @param request    接口入参
     * @param rule       券模板实体
     * @param updateID   修改人ID
     * @param updateName 修改人名
     * @return 结果
     */
    private Result changeRuleActive(AuditRuleRequest request, CardVoucherRule rule, long updateID, String updateName) {
        Result response = new Result();
        ActiveStatus activeStatus = CommonEnum.getEnum(request.getResultStatus(), ActiveStatus.class);
        ActiveStatus currentStatus = CommonEnum.getEnum(rule.getActiveStatus(), ActiveStatus.class);
        switch (activeStatus) {
            // 驳回
            case Reject:
                if (currentStatus != ActiveStatus.Draft) {
                    response.setCode(Code.DataError.getCode());
                    response.setMessage("当前券模板不在草稿状态，无法进行驳回");
                    return response;
                }
                cardVoucherRuleRepository.changeActive(request.getRuleID(), request.getMallID(), ActiveStatus.Reject, updateID, updateName);
                break;
            // 激活，将券模板置为激活
            case Activated:
                if (currentStatus != ActiveStatus.Draft && currentStatus != ActiveStatus.Disabled) {
                    response.setCode(Code.DataError.getCode());
                    response.setMessage("当前券模板不在草稿或停用状态，无法进行激活");
                    return response;
                }
                cardVoucherRuleRepository.changeActive(request.getRuleID(), request.getMallID(), ActiveStatus.Activated, updateID, updateName);
                break;
            // 停用，将券模板置为停用
            case Disabled:
                if (currentStatus != ActiveStatus.Activated) {
                    response.setCode(Code.DataError.getCode());
                    response.setMessage("当前券模板不在激活状态，无法停用");
                    return response;
                }
                cardVoucherRuleRepository.changeActive(request.getRuleID(), request.getMallID(), ActiveStatus.Disabled, updateID, updateName);
                break;
            default:
                break;
        }

        // 添加审核记录
        auditRuleRecordRepository.add(getAuditRecordEntity(request, updateID, updateName));

        return response;
    }

    /**
     * 获取审核记录实体
     *
     * @param request    请求
     * @param updateID   修改人ID
     * @param updateName 修改人名
     * @return 审核记录实体
     */
    private AuditRuleRecord getAuditRecordEntity(AuditRuleRequest request, long updateID, String updateName) {
        LocalDateTime nowTime = LocalDateTime.now();
        AuditRuleRecord record = new AuditRuleRecord();
        record.setMallID(request.getMallID());
        record.setShopID(request.getShopID());
        record.setRuleID(request.getRuleID());
        record.setResultStatus(request.getResultStatus());
        record.setOpinion(request.getOpinion());
        // 只有驳回的审核才需要处理
        record.setIsProcessed(request.getResultStatus() != ActiveStatus.Reject.getCode());
        record.setCreateID(updateID);
        record.setCreateName(updateName);
        record.setCreateTime(nowTime);
        record.setUpdateID(updateID);
        record.setUpdateName(updateName);
        record.setUpdateTime(nowTime);

        return record;
    }

    /**
     * 审核接口 入参及基础数据校验
     *
     * @param request 接口入参
     * @return 结果
     */
    private Result auditCheckRequest(AuditRuleRequest request) {
        Result response = new Result();

        // 入参校验
        if (request == null || request.getMallID() <= 0 || request.getShopID() <= 0
                || request.getRuleID() <= 0 || request.getResultStatus() == ActiveStatus.None.getCode()) {
            response.setCode(Code.ParameterError.getCode());
            response.setMessage(Code.ParameterError.getDesc());
            return response;
        }

        // 如果已经存在待处理的审核记录，则不能再添加审核
        AuditRuleRecord pendingRecord = auditRuleRecordRepository.getPending(request.getMallID(), request.getShopID(), request.getRuleID());
        if (pendingRecord != null) {
            response.setCode(Code.DataAlreadyExists.getCode());
            response.setMessage("已经驳回过，无法再次操作");
            return response;
        }

        return response;
    }

    /**
     * 获取要审核的券模板相关信息
     *
     * @param request 接口入参
     * @return 结果
     */
    public ResultT<GetAuditRuleInfoModel> getAuditRuleInfo(GetAuditRuleInfoRequest request) {
        ResultT<GetAuditRuleInfoModel> response = new ResultT<>();

        // 入参校验
        if (request == null || request.getMallID() <= 0 || request.getRuleID() <= 0) {
            response.setCode(Code.DataAlreadyExists.getCode());
            response.setMessage(Code.DataAlreadyExists.getDesc());
            return response;
        }

        // 获取对应券模板信息
        CardVoucherRule rule = cardVoucherRuleRepository.getByCVRIDAndMallID(request.getRuleID(), request.getMallID(), 0L, 0L);
        if (rule == null) {
            response.setCode(Code.DataEmpty.getCode());
            response.setMessage("未找到对应券模板");
            return response;
        }

        // 获取指定券模板对应的最新的一条审核记录
        AuditRuleRecord auditRecord = auditRuleRecordRepository.getNewest(request.getMallID(), request.getRuleID());

        // 获取该审核记录对应的最新一条修改记录
        RuleAuditModifyRecord ruleModifyRecord = null;
        if (auditRecord != null) {
            ruleModifyRecord = ruleAuditModifyRecordRepository.getByRuleAndNewest(rule.getId());
        }

        // 组合结果集
        response.setData(joinAduitRuleInfoModel(rule, auditRecord, ruleModifyRecord));

        return response;
    }

    /**
     * 组装审核信息结果集
     *
     * @param rule             券模板
     * @param auditRecord      审核记录
     * @param ruleModifyRecord 修改记录
     * @return 审核信息模型
     */
    private GetAuditRuleInfoModel joinAduitRuleInfoModel(CardVoucherRule rule, AuditRuleRecord auditRecord, RuleAuditModifyRecord ruleModifyRecord) {
        GetAuditRuleInfoModel model = new GetAuditRuleInfoModel();
        model.setRuleAfter(RuleHandle.ruleInfoToShow(rule));

        // 有审核记录
        if (auditRecord != null) {
            AuditRecordModel auditRecordModel = convertToAuditRecordModel(auditRecord);
            ActiveStatus activeStatus = CommonEnum.getEnum(auditRecordModel.getResultStatus(), ActiveStatus.class);
            auditRecordModel.setResultStatusDesc(activeStatus.getDesc());
            model.setAuditRecord(auditRecordModel);
        }

        // 有审核对应的更正记录
        if (ruleModifyRecord != null) {
            model.setIsAdjust(true);
            model.setRuleBefore(RuleHandle.ruleInfoToShow(ruleModifyRecord.getRuleInfo()));
        }

        return model;
    }

    /**
     * 转换审核记录实体为模型
     *
     * @param auditRecord 审核记录实体
     * @return 审核记录模型
     */
    private AuditRecordModel convertToAuditRecordModel(AuditRuleRecord auditRecord) {
        return AuditRecordMapping.INSTANCE.toModel(auditRecord);
    }

    /**
     * 判断指定券模板能否修改
     *
     * @param mallID 商场ID
     * @param ruleID 券模板ID
     * @return 结果
     */
    public Result ruleCanEdit(long mallID, long ruleID) {
        CardVoucherRule rule = cardVoucherRuleRepository.getByCVRIDAndMallID(ruleID, mallID);
        ActiveStatus activeStatus = ActiveStatus.None;
        if (rule != null) {
            activeStatus = CommonEnum.getEnum(rule.getActiveStatus(), ActiveStatus.class);
        }
        return ruleCanEdit(activeStatus.getCode());
    }

    /**
     * 判断指定券模板能否修改
     *
     * @param activeStatus 券模板激活状态
     * @return 结果
     */
    public Result ruleCanEdit(int activeStatus) {
        if (activeStatus == ActiveStatus.None.getCode()) {
            return new Result(Code.DataEmpty, Code.DataEmpty.getDesc());
        }

        if (activeStatus == ActiveStatus.Draft.getCode() || activeStatus == ActiveStatus.Disabled.getCode()) {
            return new Result(Code.DataError, "券模板处于 " + CommonEnum.getEnum(activeStatus, ActiveStatus.class).getDesc() + " 状态，无法修改");
        }

        return new Result();
    }
}
