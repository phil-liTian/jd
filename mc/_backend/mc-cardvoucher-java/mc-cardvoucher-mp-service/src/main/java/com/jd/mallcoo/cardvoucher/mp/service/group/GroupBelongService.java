package com.jd.mallcoo.cardvoucher.mp.service.group;

import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong.*;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.MallBaseInfoModel;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.mp.service.objmapping.CardVoucherRuleMapping;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.shared.MallRepository;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.spmall.pojo.group.Mall;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 集团分配管理Service
 * 对应 C#: Mc.CardVoucher.MP.Service.Group.GroupBelongService
 */
@Service
public class GroupBelongService {

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private CMSService cmsService;

    @Autowired
    private CardVoucherRuleService cardVoucherRuleService;

    /**
     * 集团券模板分配管理列表分页
     *
     * @param param 参数
     * @return 结果
     */
    public Result<List<GetBelongListPageModel>> getBelongListPage(RuleBelongListView param) {
        Result<List<GetBelongListPageModel>> result = new Result<>();
        if (param == null || param.getGroupID() <= 0) {
            result.setCode(Code.ParameterError.getCode());
            result.setMessage(Code.ParameterError.getDesc());
            return result;
        }

        List<CardVoucherRule> cvrList = cardVoucherRuleRepository.getBelongListPage(param);
        if (cvrList.isEmpty()) {
            return result;
        }

        List<GetBelongListPageModel> gblPageList = convertToGetBelongListPageModel(cvrList);

        // 获取其对应的集团券模板的库存信息
        List<Long> groupRuleIDs = gblPageList.stream().map(GetBelongListPageModel::getGroupRuleID).collect(Collectors.toList());
        List<CardVoucherRule> cvrStoreList = cardVoucherRuleRepository.getStoreListByIDs(groupRuleIDs);
        for (GetBelongListPageModel gbl : gblPageList) {
            // 有效期描述
            gbl.setUseSpanDsc(CouponBusiness.getUseSpanDsc(gbl.getIndateType(), gbl.getFixedDateBegin(), gbl.getFixedDateEnd(),
                    gbl.getDelayEffectiveDays(), gbl.getDelayEffectiveTime(), gbl.getEffectiveDays(), gbl.getEffectiveTime(), gbl.getDateCycleType()));

            CardVoucherRule cvrStore = cvrStoreList.stream().filter(x -> x.getId() == gbl.getGroupRuleID()).findFirst().orElse(null);
            if (cvrStore == null) {
                continue;
            }

            gbl.setGroupStoreCount(cvrStore.getStoreCount());
            gbl.setGroupStoreOverCount(cvrStore.getStoreOverCount());
        }

        // 获取总数量
        long count = cardVoucherRuleRepository.getBelongListCount(param);

        // 拼接结果集
        result.setData(gblPageList);
        result.setCount(count);
        return result;
    }

    private List<GetBelongListPageModel> convertToGetBelongListPageModel(List<CardVoucherRule> sourceList) {
//        List<GetBelongListPageModel> result = new ArrayList<>();
//        for (CardVoucherRule source : sourceList) {
//            GetBelongListPageModel model = new GetBelongListPageModel();
//            model.setId(source.getId());
//            model.setMallID(source.getMallID());
//            model.setGroupID(source.getGroupID());
//            model.setGroupRuleID(source.getGroupRuleID());
//            model.setName(source.getName());
////            model.setType(source.getType());
//            model.setIndateType(source.getIndateType());
//            model.setFixedDateBegin(source.getFixedDateBegin());
//            model.setFixedDateEnd(source.getFixedDateEnd());
//            model.setDelayEffectiveDays(source.getDelayEffectiveDays());
//            model.setDelayEffectiveTime(source.getDelayEffectiveTime());
//            model.setEffectiveDays(source.getEffectiveDays());
//            model.setEffectiveTime(source.getEffectiveTime());
//            model.setDateCycleType(source.getDateCycleType());
//            result.add(model);
//        }
        return CardVoucherRuleMapping.INSTANCE.toGetBelongListPageModel(sourceList);
    }

    /**
     * 集团券分配至商场设置列表分页
     *
     * @param param 参数
     * @return 结果
     */
    public Result<List<GetRuleDistribPageModel>> getRuleDistribPage(GetRuleDistribPageView param) {
        Result<List<GetRuleDistribPageModel>> result = new Result<>();

        // 基础参数校验
        if (param == null || param.getGroupID() <= 0 || param.getGroupRuleID() <= 0
                || param.getChosenMallIDList() == null || param.getChosenMallIDList().isEmpty()) {
            result.setCode(Code.ParameterError.getCode());
            result.setMessage(Code.ParameterError.getDesc());
            return result;
        }

        // 分页获取集团下的商场列表
        List<Mall> mallList = mallRepository.getPageByGroupId(param.getGroupID(), param.getChosenMallIDList(), param.getPageSize(), param.getPageIndex());
        if (mallList == null || mallList.isEmpty()) {
            return result;
        }

        // 获取商场对应的该集团券的分配情况
        List<Long> mallIDs = mallList.stream().map(Mall::getId).collect(Collectors.toList());
        List<CardVoucherRule> distribStoreList = cardVoucherRuleRepository.getDistribStoreByMalls(param.getGroupID(), param.getGroupRuleID(), mallIDs);

        // 拼接结果集
        result.setCount(mallRepository.getPageCountByGroupId(param.getGroupID(), param.getChosenMallIDList()));
        result.setData(new ArrayList<>());
        for (Mall mall : mallList) {
            GetRuleDistribPageModel grdpModel = new GetRuleDistribPageModel();
            grdpModel.setMallID(mall.getId());
            grdpModel.setMallName(mall.getName());
            result.getData().add(grdpModel);

            CardVoucherRule mallRule = distribStoreList.stream().filter(x -> x.getMallID() == mall.getId()).findFirst().orElse(null);
            if (mallRule != null) {
                grdpModel.setRuleID(mallRule.getId());
                grdpModel.setStoreCount(Long.valueOf(mallRule.getStoreCount()));
                grdpModel.setStoreOverCount(Long.valueOf(mallRule.getStoreOverCount()));
            }
        }

        return result;
    }

    /**
     * 保存集团券分配设置
     *
     * @param param          参数
     * @param currentUserID  当前用户ID
     * @param currentUserName 当前用户名
     * @return 结果
     */
    public Result ruleDistribSave(RuleDistribSaveView param, long currentUserID, String currentUserName) {
        Result result = new Result();

        // 基础参数校验
        if (param == null || param.getGroupID() <= 0 || param.getGroupRuleID() <= 0) {
            result.setCode(Code.ParameterError.getCode());
            result.setMessage(Code.ParameterError.getDesc());
            return result;
        }

        // 对集团下的所有商场并进行提交数据校验
        result = checkMallAddStore(param);
        if (result.getCode() != Code.Success.getCode()) {
            return result;
        }

        // 获取当前集团券模板数据并做校验
        Result<CardVoucherRule> checkGroupRuleStoreResponse = checkGroupRuleStore(param);
        if (checkGroupRuleStoreResponse.getCode() != Code.Success.getCode()) {
            result.setCode(checkGroupRuleStoreResponse.getCode());
            result.setMessage(checkGroupRuleStoreResponse.getMessage());
            return result;
        }
        CardVoucherRule groupRuleStore = checkGroupRuleStoreResponse.getData();

        // 向集团下的商场分配券模板库存
        result = addDistrib(param, groupRuleStore, currentUserID, currentUserName);

        return result;
    }

    private Result checkMallAddStore(RuleDistribSaveView param) {
        Result result = new Result();

        // 基础参数校验
        if (param.getMallStoreAddList() == null || param.getMallStoreAddList().isEmpty()) {
            result.setCode(Code.ParameterError.getCode());
            result.setMessage(Code.ParameterError.getDesc());
            return result;
        }

        // 获取集团下的所有商场
        List<MallBaseInfoModel> allMallList = cmsService.getMallBaseInfoList(param.getGroupID(), 0);

        StringBuilder sbMallMsg = new StringBuilder();
        for (MallStoreAddModel storeMall : param.getMallStoreAddList()) {
            if (storeMall == null || storeMall.getMallID() <= 0) {
                sbMallMsg.append("数据异常、");
                continue;
            }

            MallBaseInfoModel rawMall = allMallList.stream().filter(x -> x.getId() == storeMall.getMallID()).findFirst().orElse(null);
            if (rawMall == null) {
                continue;
            }

            if (storeMall.getStoreCount() <= 0) {
                sbMallMsg.append(String.format("'%s' 商场分配库存数必须大于0、", rawMall.getName()));
                continue;
            }

            storeMall.setMallName(rawMall.getName());
            storeMall.setMallLogo(rawMall.getLogo());
        }

        String mallMsg = sbMallMsg.toString();
        if (!mallMsg.isEmpty()) {
            result.setCode(Code.ParameterError.getCode());
            result.setMessage(mallMsg.substring(0, mallMsg.length() - 1));
            return result;
        }

        // 重复数据校验
        if (param.getMallStoreAddList().stream().collect(Collectors.groupingBy(MallStoreAddModel::getMallID)).values().stream().anyMatch(g -> g.size() > 1)) {
            result.setCode(Code.ParameterError.getCode());
            result.setMessage("分配商场数据有重复的商场，请确认后重试");
            return result;
        }

        return result;
    }

    private Result<CardVoucherRule> checkGroupRuleStore(RuleDistribSaveView param) {
        Result<CardVoucherRule> result = new Result<>();

        // 获取对应券集团数据
        CardVoucherRule groupRuleStore = cardVoucherRuleRepository.getByCVRIDAndMallID(param.getGroupRuleID(), 0, param.getGroupID(),0L);
        if (groupRuleStore == null) {
            result.setCode(Code.DataError.getCode());
            result.setMessage(Code.DataError.getDesc());
            return result;
        }

        // 对集团数据做基本校验
        if (groupRuleStore.getState() != State.Normal.getCode()) {
            result.setCode(Code.DataError.getCode());
            result.setMessage("要分配的集团券模板状态异常，请确认后再分配");
            return result;
        }
        if (groupRuleStore.getStoreOverCount() <= 0) {
            result.setCode(Code.StockNotEnough.getCode());
            result.setMessage("要分配的集团券剩余可用库存为0，无法再新增分配");
            return result;
        }

        // 对要分配到各商场的券模板做校验
        int sumMallAddStore = param.getMallStoreAddList().stream().mapToInt(MallStoreAddModel::getStoreCount).sum();
        if (groupRuleStore.getStoreOverCount() < sumMallAddStore) {
            result.setCode(Code.StockNotEnough.getCode());
            result.setMessage(String.format("要分配的集团券剩余可用库存不足，无法分配（可用库存：%d，合计新增库存：%d）", groupRuleStore.getStoreOverCount(), sumMallAddStore));
            return result;
        }

        result.setData(groupRuleStore);
        return result;
    }

    private Result addDistrib(RuleDistribSaveView param, CardVoucherRule groupRuleStore, long currentUserID, String currentUserName) {
        Result result = new Result();

        List<Long> mallIDs = param.getMallStoreAddList().stream().map(MallStoreAddModel::getMallID).collect(Collectors.toList());
        List<CardVoucherRule> mallRuleList = cardVoucherRuleRepository.getDistribStoreByMalls(param.getGroupID(), param.getGroupRuleID(), mallIDs);

        // 先扣除集团券中的库存
        int groupRuleStoreCount = param.getMallStoreAddList().stream().mapToInt(MallStoreAddModel::getStoreCount).sum();
        groupRuleStore = cardVoucherRuleRepository.operatingStoreOverGount(groupRuleStore.getId(), -groupRuleStoreCount, groupRuleStore.getMallID(), groupRuleStore.getGroupID(), currentUserID, currentUserName);
        if (groupRuleStore == null) {
            result.setCode(Code.StockNotEnough.getCode());
            result.setMessage("券可用库存不足，无法进行分配操作");
            return result;
        }

        for (MallStoreAddModel mallAddStore : param.getMallStoreAddList()) {
            CardVoucherRule mallRule = mallRuleList.stream().filter(x -> x.getMallID() == mallAddStore.getMallID()).findFirst().orElse(null);
            // 商场中没有分配过时，向该商场新增一条券模板
            if (mallRule == null) {
                mallRule = copyCardVoucherRule(groupRuleStore);
                mallRule.setGroupRuleID(groupRuleStore.getId());
                mallRule.setGroupRuleNo(groupRuleStore.getRuleNo());
                mallRule.setMallID(mallAddStore.getMallID());
                mallRule.setMallName(mallAddStore.getMallName());
                mallRule.setMallLogo(mallAddStore.getMallLogo());
                mallRule.setCreateLevelType(CreateLevelType.Distribution.getCode());
                mallRule.setStoreCount(mallAddStore.getStoreCount());
                mallRule.setStoreOverCount(mallAddStore.getStoreCount());
                cardVoucherRuleService.add(mallRule, 3, currentUserID, currentUserName,null);
            } else {
                // 商场中已经分配过时，变更其对应的总库存和剩余库存
                cardVoucherRuleRepository.operatingStoreCount(mallRule.getId(), mallAddStore.getStoreCount(), mallAddStore.getMallID(), param.getGroupID(), currentUserID, currentUserName);
            }
        }

        return result;
    }

    private CardVoucherRule copyCardVoucherRule(CardVoucherRule source) {
        CardVoucherRule target = new CardVoucherRule();
        target.setName(source.getName());
        target.setType(source.getType());
        target.setIndateType(source.getIndateType());
        target.setFixedDateBegin(source.getFixedDateBegin());
        target.setFixedDateEnd(source.getFixedDateEnd());
        target.setDelayEffectiveDays(source.getDelayEffectiveDays());
        target.setDelayEffectiveTime(source.getDelayEffectiveTime());
        target.setEffectiveDays(source.getEffectiveDays());
        target.setEffectiveTime(source.getEffectiveTime());
        target.setDateCycleType(source.getDateCycleType());
        return target;
    }

    /**
     * 集团分配至商场的可用库存更改
     *
     * @param param          参数
     * @param currentUserID  修改人ID
     * @param currentUserName 修改人名称
     * @return 结果
     */
    public Result operatingBelongStore(OperatingBelongStoreView param, long currentUserID, String currentUserName) {
        Result result = new Result();

        // 基础参数校验
        if (param == null || param.getGroupID() <= 0 || param.getMallID() <= 0 || param.getGroupRuleID() <= 0 || param.getMallRuleID() <= 0
                || param.getStoreCount() == 0) {
            result.setCode(Code.ParameterError.getCode());
            result.setMessage(Code.ParameterError.getDesc());
            return result;
        }

        // 给分配至商场的券模板加库存
        if (param.getStoreCount() > 0) {
            result = belongStoreAdd(param, currentUserID, currentUserName);
        } else {
            // 给分配至商场的券模板减库存
            result = belongStoreReduce(param, currentUserID, currentUserName);
        }

        if (result.getMessage() == null || result.getMessage().isEmpty()) {
            Code code = CommonEnum.getEnum(result.getCode(), Code.class);
            result.setMessage(code.getDesc());
        }
        return result;
    }

    private Result belongStoreAdd(OperatingBelongStoreView param, long currentUserID, String currentUserName) {
        Result result = new Result();

        // 1. 先扣对应集团券模板的可用库存
        CardVoucherRule groupRule = cardVoucherRuleRepository.operatingStoreOverGount(param.getGroupRuleID(), -param.getStoreCount(), param.getMallID(), param.getGroupID(), currentUserID, currentUserName);
        if (groupRule == null) {
            result.setCode(Code.DataError.getCode());
            result.setMessage("库存更新失败[1]");
            return result;
        }

        // 2. 再增加商场自己的券模板的总库存和可用库存
        CardVoucherRule mallRule = cardVoucherRuleRepository.operatingStoreCount(param.getMallRuleID(), param.getStoreCount(), param.getMallID(), param.getGroupID(), currentUserID, currentUserName);
        if (mallRule == null) {
            result.setCode(Code.DataError.getCode());
            result.setMessage("库存更新失败[2]");
            return result;
        }

        return result;
    }

    private Result belongStoreReduce(OperatingBelongStoreView param, long currentUserID, String currentUserName) {
        Result result = new Result();

        // 1. 先扣商场券模板的总库存和可用库存
        CardVoucherRule mallRule = cardVoucherRuleRepository.operatingStoreCount(param.getMallRuleID(), param.getStoreCount(), param.getMallID(), param.getGroupID(), currentUserID, currentUserName);
        if (mallRule == null) {
            result.setCode(Code.DataError.getCode());
            result.setMessage("库存更新失败[1]");
            return result;
        }

        // 2. 再增加对应集团券模板的可用库存
        CardVoucherRule groupRule = cardVoucherRuleRepository.operatingStoreOverGount(param.getGroupRuleID(), -param.getStoreCount(), param.getMallID(), param.getGroupID(), currentUserID, currentUserName);
        if (groupRule == null) {
            result.setCode(Code.DataError.getCode());
            result.setMessage("库存更新失败[2]");
            return result;
        }

        return result;
    }
}
