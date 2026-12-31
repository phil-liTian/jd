package com.jd.mallcoo.cardvoucher.mp.service.shop;

import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal.BestowalDetailModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal.BestowalModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal.BestowalRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal.BestowalRuleModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal.BestowalRulePageRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal.BestowalStoreUpdateRequest;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 商家券模板赠与商场服务
 * 对应 C#: Mc.CardVoucher.MP.Service.Shop.ShopBestowalService
 */
@Service
public class ShopBestowalService {

    @Autowired
    private CardVoucherRuleService cardVoucherRuleService;

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

    /**
     * 商家券模板赠与商场列表（支持分页）
     *
     * @param request 请求
     * @return 结果
     */
    public Result<List<BestowalRuleModel>> bestowalRulePage(BestowalRulePageRequest request) {
        Result<List<BestowalRuleModel>> response = new Result<>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getShopID() <= 0
                || request.getPageIndex() <= 0 || request.getPageSize() <= 0) {
            response.setCode(Code.ParameterError.getCode());
            response.setMessage(Code.ParameterError.getDesc());
            return response;
        }

        response.setData(getBestowalRulePage(request));
        return response;
    }

    private List<BestowalRuleModel> getBestowalRulePage(BestowalRulePageRequest request) {
        // 获取本页的受赠模板集合
        List<CardVoucherRule> ruleList = cardVoucherRuleRepository.getBestowalPage(request);
        if (ruleList.isEmpty()) {
            return new ArrayList<>();
        }

        // 获取其对应的商户模板
        List<Long> shopRuleIDs = ruleList.stream().map(CardVoucherRule::getShopRuleID).collect(Collectors.toList());
        List<CardVoucherRule> shopRuleList = cardVoucherRuleRepository.getStoreListByIDs(shopRuleIDs);

        List<BestowalRuleModel> bestowalList = new ArrayList<>(ruleList.size());
        for (CardVoucherRule rule : ruleList) {
            // 组装受赠模板Model
            BestowalRuleModel bestowal = packageBestowalRuleModel(rule, shopRuleList);
            bestowalList.add(bestowal);
        }

        return bestowalList;
    }

    private BestowalRuleModel packageBestowalRuleModel(CardVoucherRule rule, List<CardVoucherRule> shopRuleList) {
        BestowalRuleModel bestowal = convertToBestowalRuleModel(rule);

        // 其对应的商户模板信息
        CardVoucherRule shopRule = shopRuleList.stream().filter(x -> x.getId() == rule.getShopRuleID()).findFirst().orElse(null);
        if (shopRule != null) {
            bestowal.setShopStoreOverCount(shopRule.getStoreOverCount());
        }

        // 类别描述
        bestowal.setTypeDesc(CouponBusiness.getTypeDesc2(rule.getType()));
        // 券有效期描述
        bestowal.setIndateDesc(CouponBusiness.getUseSpanDsc(rule.getIndateType(), rule.getFixedDateBegin(), rule.getFixedDateEnd(),
                rule.getDelayEffectiveDays(), rule.getDelayEffectiveTime(), rule.getEffectiveDays(), rule.getEffectiveTime(), rule.getDateCycleType()));

        return bestowal;
    }

    private BestowalRuleModel convertToBestowalRuleModel(CardVoucherRule rule) {
        BestowalRuleModel model = new BestowalRuleModel();
        model.setId(rule.getId());
        model.setMallID(rule.getMallID());
//        model.setShopID(rule.getShopID());
//        model.setShopRuleID(rule.getShopRuleID());
        model.setRuleNo(rule.getRuleNo());
        model.setName(rule.getName());
        model.setType(rule.getType());
        model.setStoreCount(rule.getStoreCount());
        model.setStoreOverCount(rule.getStoreOverCount());
//        model.setState(rule.getState());
        return model;
    }

    /**
     * 确认赠与（支持批量赠与）
     *
     * @param request    接口入参
     * @param operateID  操作人ID
     * @param operateName 操作人名称
     * @return 结果
     */
    public Result<List<BestowalModel>> bestowal(BestowalRequest request, long operateID, String operateName) {
        // 基础入参校验
        Result<List<BestowalModel>> response = bestowalRequestCheck(request);
        if (response.getCode() != Code.Success.getCode()) {
            return response;
        }

        // 获取要赠与的券模板数据
        List<Long> ruleIDs = request.getDetails().stream().map(BestowalDetailModel::getRuleID).collect(Collectors.toList());
        List<CardVoucherRule> ruleList = cardVoucherRuleRepository.getListByCVRIDAndMallID(ruleIDs, request.getMallID(),0L, request.getShopID());
        if (ruleList.isEmpty() || ruleList.size() < ruleIDs.size()) {
            response.setCode(Code.DataError.getCode());
            response.setMessage(Code.DataError.getDesc());
            return response;
        }

        // 获取要赠与的券模板中，已经赠与过的券模板数据
        List<CardVoucherRule> bestowalRuleList = cardVoucherRuleRepository.getBestowalByShopRuleIDs(ruleIDs, request.getMallID(), request.getShopID());

        // 保存分配
        response.setData(bestowalHandle(request, ruleList, bestowalRuleList, operateID, operateName));

        return response;
    }

    private List<BestowalModel> bestowalHandle(BestowalRequest request, List<CardVoucherRule> ruleList, List<CardVoucherRule> bestowalRuleList, long operateID, String operateName) {
        List<BestowalModel> modelList = new ArrayList<>();

        for (BestowalDetailModel detail : request.getDetails()) {
            // 获取要赠与的券模板
            Tuple<BestowalModel, CardVoucherRule> getAndCheckRuleTuple = getAndCheckRule(detail, ruleList);
            if (getAndCheckRuleTuple.getFirst().getCode() != Code.Success.getCode()) {
                modelList.add(getAndCheckRuleTuple.getFirst());
                continue;
            }
            CardVoucherRule rule = getAndCheckRuleTuple.getSecond();

            // 获取对应赠与过的券模板
            CardVoucherRule bestowalRule = bestowalRuleList.stream().filter(x -> x.getShopRuleID() == detail.getRuleID()).findFirst().orElse(null);

            // 开始做赠与操作
            modelList.add(bestowalSave(detail, rule, bestowalRule, operateID, operateName));
        }

        return modelList;
    }

    private Tuple<BestowalModel, CardVoucherRule> getAndCheckRule(BestowalDetailModel detail, List<CardVoucherRule> ruleList) {
        CardVoucherRule rule = ruleList.stream().filter(x -> x.getId() == detail.getRuleID()).findFirst().orElse(null);
        if (rule == null) {
            return getAndCheckRuleTuple(detail, rule, Code.DataEmpty);
        }

        if (rule.getState() != State.Normal.getCode()) {
            return getAndCheckRuleTuple(detail, rule, Code.DataError, "券模板状态异常，请确认后再赠与");
        }

        if (rule.getStoreOverCount() < detail.getCount()) {
            return getAndCheckRuleTuple(detail, rule, Code.StockNotEnough, "要赠与的券模板可用库存不足");
        }

        return getAndCheckRuleTuple(detail, rule, Code.Success);
    }

    private Tuple<BestowalModel, CardVoucherRule> getAndCheckRuleTuple(BestowalDetailModel detail, CardVoucherRule rule, Code code, String msg) {
        if (msg == null || msg.isEmpty()) {
            msg = code.getDesc();
        }

        BestowalModel model = new BestowalModel();
        model.setRuleID(detail.getRuleID());
        model.setRuleName(rule != null ? rule.getName() : null);
        model.setCode(code.getCode());
        model.setMsg(msg);

        return new Tuple<>(model, rule);
    }

    private Tuple<BestowalModel, CardVoucherRule> getAndCheckRuleTuple(BestowalDetailModel detail, CardVoucherRule rule, Code code) {
        return getAndCheckRuleTuple(detail, rule, code, "");
    }

    private BestowalModel bestowalSave(BestowalDetailModel detail, CardVoucherRule rule, CardVoucherRule bestowalRule, long operateID, String operateName) {
        // 先扣除准备赠与的券模板库存
        CardVoucherRule updatedRule = cardVoucherRuleRepository.operatingStoreOverGount(rule.getId(), -detail.getCount(), rule.getMallID(), 0, operateID, operateName);
        if (updatedRule == null) {
            return new BestowalModel(detail.getRuleID(), rule.getName(), Code.StockNotEnough.getCode(), "券可用库存不足，无法进行赠与操作");
        }

        if (bestowalRule == null) {
            // 新增赠与
            return bestowalAdd(detail, rule, operateID, operateName);
        } else {
            // 修改赠与
            return bestowalUpdate(detail, bestowalRule, operateID, operateName);
        }
    }

    private BestowalModel bestowalAdd(BestowalDetailModel detail, CardVoucherRule rule, long operateID, String operateName) {
        // 开始赠与操作
        CardVoucherRule bestowalRule = copyCardVoucherRule(rule);
        bestowalRule.setShopRuleID(rule.getId());
        bestowalRule.setShopRuleNo(rule.getRuleNo());
        bestowalRule.setCreateLevelType(CreateLevelType.Distribution.getCode());
        bestowalRule.setStoreCount(detail.getCount());
        bestowalRule.setStoreOverCount(detail.getCount());

        Result addResult = cardVoucherRuleService.add(bestowalRule, 5, operateID, operateName,null);

        // 添加失败处理
        if (addResult.getCode() != Code.Success.getCode()) {
            // 库存还原
            cardVoucherRuleRepository.operatingStoreOverGount(rule.getId(), detail.getCount(), rule.getMallID(), 0, operateID, operateName);
            return new BestowalModel(detail.getRuleID(), rule.getName(), addResult.getCode(), addResult.getMessage());
        }

        return new BestowalModel(detail.getRuleID(), bestowalRule.getId(), rule.getName(), Code.Success.getCode(), "");
    }

    private BestowalModel bestowalUpdate(BestowalDetailModel detail, CardVoucherRule bestowalRule, long operateID, String operateName) {
        // 给受赠券模板增加库存
        cardVoucherRuleRepository.operatingStoreCount(bestowalRule.getId(), detail.getCount(), bestowalRule.getMallID(), 0, operateID, operateName);

        return new BestowalModel(detail.getRuleID(), bestowalRule.getId(), bestowalRule.getName(), Code.Success.getCode(), "");
    }

    private CardVoucherRule copyCardVoucherRule(CardVoucherRule source) {
        CardVoucherRule target = new CardVoucherRule();
        target.setMallID(source.getMallID());
        target.setShopID(source.getShopID());
        target.setName(source.getName());
        target.setType(source.getType());
        target.setIndateType(source.getIndateType());
        target.setFixedDateBegin(source.getFixedDateBegin());
        target.setFixedDateEnd(source.getFixedDateEnd());
        target.setDelayEffectiveDays(source.getDelayEffectiveDays());
        target.setEffectiveDays(source.getEffectiveDays());
        target.setVerification(source.getVerification());
        target.setLevelType(source.getLevelType());
        return target;
    }

    private Result<List<BestowalModel>> bestowalRequestCheck(BestowalRequest request) {
        Result<List<BestowalModel>> response = new Result<>();

        if (request == null || request.getMallID() <= 0 || request.getShopID() <= 0) {
            response.setCode(Code.ParameterError.getCode());
            response.setMessage(Code.ParameterError.getDesc());
            return response;
        }

        if (request.getDetails() == null || request.getDetails().isEmpty() || request.getDetails().size() > 20) {
            response.setCode(Code.ParameterError.getCode());
            response.setMessage(Code.ParameterError.getDesc());
            return response;
        }

        BestowalDetailModel detail = request.getDetails().stream().filter(x -> x.getCount() <= 0 || x.getRuleID() <= 0).findFirst().orElse(null);
        if (detail != null) {
            response.setCode(Code.ParameterError.getCode());
            response.setMessage(Code.ParameterError.getDesc());
            return response;
        }

        return response;
    }

    /**
     * 修改赠与库存
     *
     * @param request     接口入参
     * @param operateID   操作人ID
     * @param operateName 操作人名称
     * @return 结果
     */
    public Result bestowalStoreUpdate(BestowalStoreUpdateRequest request, long operateID, String operateName) {
        Result response = new Result();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getShopID() <= 0 || request.getRuleID() <= 0) {
            response.setCode(Code.ParameterError.getCode());
            response.setMessage(Code.ParameterError.getDesc());
            return response;
        }

        // 获取当前要操作的券模板数据
        CardVoucherRule bestowalRule = cardVoucherRuleRepository.getByCVRIDAndMallID(request.getRuleID(), request.getMallID(), 0, request.getShopID());
        // 要操作的数据校验
        response = storeUpdateCheck(request, bestowalRule);
        if (response.getCode() != Code.Success.getCode()) {
            return response;
        }

        // 操作库存
        response = storeUpdate(request, bestowalRule.getShopRuleID(), operateID, operateName);

        return response;
    }

    private Result storeUpdateCheck(BestowalStoreUpdateRequest request, CardVoucherRule bestowalRule) {
        if (bestowalRule == null) {
            return new Result(Code.DataEmpty.getCode(), Code.DataEmpty.getDesc());
        }

        if (bestowalRule.getState() != State.Normal.getCode() || bestowalRule.getLevelType() != LevelType.Shop.getCode() || bestowalRule.getCreateLevelType() != CreateLevelType.Distribution.getCode()) {
            return new Result(Code.DataError.getCode(), Code.DataError.getDesc());
        }

        // 获取此受赠对应的商户券模板
        CardVoucherRule shopRule = cardVoucherRuleRepository.getByCVRIDAndMallID(bestowalRule.getShopRuleID(), request.getMallID(), 0, request.getShopID());
        if (shopRule == null) {
            return new Result(Code.DataError.getCode(), Code.DataError.getDesc());
        }

        if (shopRule.getState() != State.Normal.getCode() || shopRule.getLevelType() != LevelType.Shop.getCode() || shopRule.getCreateLevelType() != CreateLevelType.OneSelf.getCode()) {
            return new Result(Code.DataError.getCode(), Code.DataError.getDesc());
        }

        if (request.getCount() > 0) { // 增加赠送的库存
            if (shopRule.getStoreOverCount() < request.getCount()) {
                return new Result(Code.StockNotEnough.getCode(), Code.StockNotEnough.getDesc());
            }
        }

        return new Result();
    }

    private Result storeUpdate(BestowalStoreUpdateRequest request, long shopRuleID, long operateID, String operateName) {
        // 增加赠与库存
        if (request.getCount() > 0) {
            return storeIncrease(request, shopRuleID, operateID, operateName);
        } else { // 减少赠与库存
            return storeReduce(request, shopRuleID, operateID, operateName);
        }
    }

    private Result storeIncrease(BestowalStoreUpdateRequest request, long shopRuleID, long operateID, String operateName) {
        // 先扣除准备赠与的券模板库存
        CardVoucherRule rule = cardVoucherRuleRepository.operatingStoreOverGount(shopRuleID, -request.getCount(), request.getMallID(), 0, operateID, operateName);
        if (rule == null) {
            return new Result(Code.StockNotEnough.getCode(), "券可用库存不足，无法赠与更多库存");
        }

        // 增加受赠的券模板库存
        cardVoucherRuleRepository.operatingStoreCount(request.getRuleID(), request.getCount(), request.getMallID(), 0, operateID, operateName);

        return new Result();
    }

    private Result storeReduce(BestowalStoreUpdateRequest request, long shopRuleID, long operateID, String operateName) {
        // 先扣除受赠券模板的库存
        CardVoucherRule rule = cardVoucherRuleRepository.operatingStoreCount(request.getRuleID(), request.getCount(), request.getMallID(), 0, operateID, operateName);
        if (rule == null) {
            return new Result(Code.StockNotEnough.getCode(), "券可用库存不足，无法减少指定库存量");
        }

        // 增加其对应商户券模板库存
        cardVoucherRuleRepository.operatingStoreOverGount(shopRuleID, -request.getCount(), request.getMallID(), 0, operateID, operateName);

        return new Result();
    }


}
