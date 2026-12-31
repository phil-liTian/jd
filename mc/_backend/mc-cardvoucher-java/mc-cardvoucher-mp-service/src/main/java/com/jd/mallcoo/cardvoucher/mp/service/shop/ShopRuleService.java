package com.jd.mallcoo.cardvoucher.mp.service.shop;


import com.jd.mallcoo.cardvoucher.common.exception.BizException;
import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.enums.Basic.ActiveStatus;
import com.jd.mallcoo.cardvoucher.enums.Basic.BlevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.model.CardVoucherPageModel;
import com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.model.ShopCardVoucherPageModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.*;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.AddRuleModel;
import com.jd.mallcoo.cardvoucher.entity.auditrule.AuditRuleRecord;
import com.jd.mallcoo.cardvoucher.entity.auditrule.RuleAuditModifyRecord;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.mp.repository.auditrule.AuditRuleRecordRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.auditrule.RuleAuditModifyRecordRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.service.audit.AuditRuleService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CouponConfigService;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import com.jd.mallcoo.cardvoucher.mp.service.common.RuleHandle;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.mall.entity.Shop;
import com.jd.mallcoo.spmall.pojo.group.Mall;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 商户券模板service
 * 对应 C#: Mc.CardVoucher.MP.Service.Shop.ShopRuleService
 */
@Service
public class ShopRuleService {

    @Autowired
    private CardVoucherRuleService cardVoucherRuleService;

    @Autowired
    private CMSService cmsService;

    @Autowired
    private CouponConfigService couponConfigService;

    @Autowired
    private AuditRuleRecordRepository auditRuleRecordRepository;

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

    @Autowired
    private RuleAuditModifyRecordRepository ruleAuditModifyRecordRepository;

    @Autowired
    private AuditRuleService auditRuleService;

    /**
     * 模板分页查询
     *
     * @param request 请求
     * @return 结果
     */
    public MPResponse<List<ShopCardVoucherPageModel>> cardVoucherPage(GetRulePageRequest request) {
        if (request.getMallID() <= 0 || request.getShopID() <= 0) {
            throw new BizException(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        CardVoucherRule cvr = new CardVoucherRule();
        cvr.setMallID(request.getMallID());
        cvr.setShopID(request.getShopID());
        cvr.setState(State.Normal.getCode());
        cvr.setName(request.getName());

        MPResponse<List<CardVoucherPageModel>> rawResult = cardVoucherRuleService.getPageList3(cvr, LocalDateTime.of(1, 1, 1, 0, 0, 0), LocalDateTime.of(1, 1, 1, 0, 0, 0),
                null, request.getPageSize(), request.getPageIndex(), 0L, request.getIsStock(), false, false, BlevelType.Shop.getCode(), null, null);

        // 结果集拼接
        MPResponse<List<ShopCardVoucherPageModel>> result = new MPResponse<>();
        result.setCode(rawResult.getCode());
        result.setMessage(rawResult.getMessage());
        if (rawResult.getData() != null) {
            result.setData(convertToShopCardVoucherPageModelList(rawResult.getData()));
        }

        // 判断每个券模板是否能支持修改
        pageRuleCanEdit(result.getData());

        return result;
    }

    /**
     * 转换分页模型列表
     *
     * @param sourceList 源列表
     * @return 目标列表
     */
    private List<ShopCardVoucherPageModel> convertToShopCardVoucherPageModelList(List<CardVoucherPageModel> sourceList) {
        List<ShopCardVoucherPageModel> result = new ArrayList<>();
        for (CardVoucherPageModel source : sourceList) {
            ShopCardVoucherPageModel target = new ShopCardVoucherPageModel();
            // 复制属性
            target.setId(source.getId());
            target.setMallID(source.getMallID());
            target.setShopID(source.getShopID());
            target.setRuleNo(source.getRuleNo());
            target.setName(source.getName());
            target.setType(source.getType());
            target.setActiveStatus(source.getActiveStatus());
            target.setStoreCount(source.getStoreCount());
            target.setStoreOverCount(source.getStoreOverCount());
            result.add(target);
        }
        return result;
    }

    /**
     * 处理本页券模板能否修改
     *
     * @param data 结果集
     */
    private void pageRuleCanEdit(List<ShopCardVoucherPageModel> data) {
        if (data == null || data.isEmpty()) {
            return;
        }

        for (ShopCardVoucherPageModel shopRule : data) {
            Result ruleCanEditResult = auditRuleService.ruleCanEdit(shopRule.getActiveStatus());
            shopRule.setRuleCanEdit(ruleCanEditResult.getCode() == Code.Success.getCode());
        }
    }

    /**
     * 获取券模板详情
     *
     * @param request 接口入参
     * @return 结果
     */
    public Result<GetRuleDetailModel> getRuleDetail(GetRuleDetailRequest request) {
        if (request.getMallID() <= 0 || request.getShopID() <= 0) {
            return new Result<>(Code.ParameterError, Code.ParameterError.getDesc());
        }

        Result<CardVoucherRule> rs = cardVoucherRuleService.getByCVRIDAndMallID(request.getCvrid(), request.getMallID(), 0, request.getShopID());

        Result<GetRuleDetailModel> result = new Result<>();
        result.setCode(rs.getCode());
        result.setMessage(rs.getMessage());
        result.setData(convertToGetRuleDetailModel(rs.getData()));

        if (rs.getData() != null) {
            // 是否已做过投放
            result.getData().setIsPutIn(RuleHandle.isPutIn(rs.getData()));

            // 审核相关信息处理
            Result ruleCanEditResult = auditRuleService.ruleCanEdit(request.getMallID(), request.getCvrid());
            result.getData().setRuleCanEdit(ruleCanEditResult.getCode() == Code.Success.getCode());
            // 驳回或停用时，查询其对应的审核说明
            if (result.getData().getActiveStatus() == ActiveStatus.Reject.getCode() || result.getData().getActiveStatus() == ActiveStatus.Disabled.getCode()) {
                AuditRuleRecord auditRecord = auditRuleRecordRepository.getNewest(request.getMallID(), request.getCvrid());
                result.getData().setOpinion(auditRecord != null ? auditRecord.getOpinion() : null);
            }
        }

        return result;
    }

    /**
     * 转换为详情模型
     *
     * @param rule 券模板
     * @return 详情模型
     */
    private GetRuleDetailModel convertToGetRuleDetailModel(CardVoucherRule rule) {
        if (rule == null) {
            return null;
        }
        GetRuleDetailModel model = new GetRuleDetailModel();
        model.setId(rule.getId());
        model.setMallID(rule.getMallID());
        model.setShopID(rule.getShopID());
        model.setRuleNo(rule.getRuleNo());
        model.setName(rule.getName());
        model.setType(rule.getType());
        model.setActiveStatus(rule.getActiveStatus());
        model.setStoreCount(rule.getStoreCount());
        model.setStoreOverCount(rule.getStoreOverCount());
        // 其他属性复制...
        return model;
    }

    /**
     * 券模板新增
     *
     * @param request     请求
     * @param cmsUserID   CMS用户ID
     * @param cmsUserName CMS用户名
     * @return 结果
     */
    public Result<AddRuleModel> addRule(RuleModifyRequest request, long cmsUserID, String cmsUserName) {
        if (request.getMallID() <= 0 || request.getShopID() <= 0) {
            return new Result<>(Code.ParameterError, "商场和商户ID必填");
        }

        CardVoucherRule cvr = convertToCardVoucherRule(request);

        // 入参处理
        handleAddRuleParam(cvr);

        Result addResult = cardVoucherRuleService.add(cvr, 4, cmsUserID, cmsUserName, null);

        Result<AddRuleModel> result = new Result<>();
        result.setCode(addResult.getCode());
        result.setMessage(addResult.getMessage());
        AddRuleModel model = new AddRuleModel();
        model.setRuleID(cvr.getId());
        model.setRuleNo(cvr.getRuleNo());
        result.setData(model);

        return result;
    }

    /**
     * 转换请求为实体
     *
     * @param request 请求
     * @return 实体
     */
    private CardVoucherRule convertToCardVoucherRule(RuleModifyRequest request) {
        CardVoucherRule cvr = new CardVoucherRule();
        cvr.setId(request.getId());
        cvr.setMallID(request.getMallID());
        cvr.setShopID(request.getShopID());
        cvr.setName(request.getName());
        cvr.setType(request.getType());
        // 其他属性...
        return cvr;
    }

    /**
     * 新增券模板入参处理
     *
     * @param cvr 券模板
     */
    private void handleAddRuleParam(CardVoucherRule cvr) {
        // 适用商场赋值
        Mall mall = cmsService.getMallByID(cvr.getMallID());
        cvr.setJoinMallList(new ArrayList<>());
        // 添加商场信息

        // 适用商户赋值
        Shop shop = cmsService.getShopByID(cvr.getShopID());
        cvr.setJoinShopList(new ArrayList<>());
        // 添加商户信息

        cvr.setMallName(mall != null ? mall.getName() : "");
        cvr.setMallLogo(mall != null ? mall.getLogo() : "");
        cvr.setVerification(VerificationType.ShopVerification.getCode());
        cvr.setLevelType(LevelType.Shop.getCode());
        cvr.setCreateLevelType(CreateLevelType.OneSelf.getCode());

        cvr.setColor("#63b359");

        // 激活状态 - 需要审核则是草稿状态，不需要则直接是已激活状态
        boolean isAuditShopRule = couponConfigService.isAuditShopRule(cvr.getMallID());
        cvr.setActiveStatus(isAuditShopRule ? ActiveStatus.Draft.getCode() : ActiveStatus.Activated.getCode());
    }

    /**
     * 操作券模板库存
     *
     * @param request    接口入参
     * @param updateID   修改人ID
     * @param updateName 修改人
     * @return 结果
     */
    public Result operatingRuleStore(OperatingRuleStoreRequest request, long updateID, String updateName) {
        if (request.getMallID() <= 0 || request.getShopID() <= 0) {
            return new Result(Code.ParameterError, Code.ParameterError.getDesc());
        }

        if (request.getStoreCount() > 0 && request.getStoreCount() > 1000000) {
            return new Result(Code.ParameterError, "单次增加库存数量不能超过100万！");
        }

        // 获取修改前的券模板信息，用作记录
        CardVoucherRule ruleBefore = cardVoucherRuleRepository.getByCVRIDAndMallID(request.getId(), request.getMallID());

        // 判断券模板是否可以修改
        Result ruleCanEditResult = auditRuleService.ruleCanEdit(ruleBefore.getActiveStatus());
        if (ruleCanEditResult.getCode() != Code.Success.getCode()) {
            return ruleCanEditResult;
        }

        CardVoucherRule cvr = cardVoucherRuleService.operatingStoreCount(request.getId(), request.getStoreCount(), request.getMallID(), 0, updateID, updateName);
        if (cvr != null) {
            // 处理对应审核信息
            auditProcess(cvr, ruleBefore, updateID, updateName);
        }

        Result result = new Result();
        result.setCode(cvr == null ? Code.Failure.getCode() : Code.Success.getCode());
        result.setMessage(cvr == null ? Code.Failure.getDesc() : Code.Success.getDesc());
        return result;
    }

    /**
     * 券模板编辑
     *
     * @param request    请求入参
     * @param updateID   修改人ID
     * @param updateName 修改人
     * @return 结果
     */
    public Result modifyRule(RuleModifyRequest request, long updateID, String updateName) {
        CardVoucherRule cvr = convertToCardVoucherRule(request);

        if (cvr.getId() <= 0 || cvr.getMallID() <= 0 || cvr.getShopID() <= 0) {
            return new Result(Code.ParameterError, Code.ParameterError.getDesc());
        }

        // XSS验证
        if (!RuleHandle.xssValidate(cvr)) {
            return new Result(Code.Failure, "提交失败，请勿输入html标签或JS脚本！");
        }

        // 判断券模板是否可以修改
        Result ruleCanEditResult = auditRuleService.ruleCanEdit(cvr.getMallID(), cvr.getId());
        if (ruleCanEditResult.getCode() != Code.Success.getCode()) {
            return ruleCanEditResult;
        }

        // 获取修改前的券模板信息，用作记录
        CardVoucherRule ruleBefore = cardVoucherRuleRepository.getByCVRIDAndMallID(cvr.getId(), cvr.getMallID());

        // 修改券模板信息
        Result result = cardVoucherRuleService.modify(cvr, true, updateID, updateName, null);
        if (result.getCode() == Code.Success.getCode()) {
            // 处理对应审核信息
            auditProcess(cvr, ruleBefore, updateID, updateName);
        }

        return result;
    }

    /**
     * 处理审核信息
     *
     * @param cvr        修改后的券模板实体
     * @param ruleBefore 修改前的券模板实体
     * @param updateID   修改人ID
     * @param updateName 修改人名称
     */
    private void auditProcess(CardVoucherRule cvr, CardVoucherRule ruleBefore, long updateID, String updateName) {
        AuditRuleRecord auditRecord = auditRuleRecordRepository.getPending(cvr.getMallID(), cvr.getShopID(), cvr.getId());
        // 若没有对应未处理的审核，则后续流程无需再处理
        if (auditRecord != null) {
            // 将对应审核驳回置为已处理
            auditRuleRecordRepository.process(auditRecord.getId(), updateID, updateName);
        }

        // 记录修改前的券模板信息
        addAuditModifyRecord(auditRecord != null ? auditRecord.getId() : null, ruleBefore);
    }

    /**
     * 记录修改前的券模板信息
     *
     * @param id         审核ID
     * @param ruleBefore 修改前的券模板实体
     */
    private void addAuditModifyRecord(String id, CardVoucherRule ruleBefore) {
        LocalDateTime nowTime = LocalDateTime.now();
        RuleAuditModifyRecord record = new RuleAuditModifyRecord();
        record.setAuditRecordID(id);
        record.setRuleID(ruleBefore.getId());
        record.setRuleInfo(ruleBefore);
        record.setCreateTime(nowTime);
        record.setUpdateTime(nowTime);
        ruleAuditModifyRecordRepository.insert(record);
    }
}
