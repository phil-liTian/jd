package com.jd.mallcoo.cardvoucher.coupon.api.service.rule;

import com.jd.mallcoo.cardvoucher.clientcode.enums.APIClientCode;
import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.contract.common.QueryResult;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleOrgRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping.CardVoucherRuleMapping;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetRules_Out;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetRuleListByIDsModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetRulesModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetRuleListByIDsParam;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetRulesParam;
import com.jd.mallcoo.cardvoucher.dto.v1.rule.model.GetDistributionForGroupRuleModel;
import com.jd.mallcoo.cardvoucher.dto.v1.rule.param.GetDistributionForGroupRuleRequest;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 * 卡券模板 Service
 * 对应 C#: Mc.Coupon.API.Service.Rule.CardVoucherRuleService
 */
@Slf4j
@Service
public class CardVoucherRuleService {

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

    @Autowired
    private CardVoucherRuleV2Repository cardVoucherRuleV2Repository;

    @Autowired
    private CardVoucherRuleOrgRepository cardVoucherRuleOrgRepository;

    /**
     * 根据卡券模板ID或者编号获取其对应的卡券实体
     *
     * @param mallID 商场ID
     * @param cvrID  券模板ID
     * @param ruleNo 券模板编号
     * @return 卡券模板实体
     */
    public CardVoucherRule getByRuleNoOrID(long mallID, long cvrID, String ruleNo) {
        CardVoucherRule cvr = null;
        if (cvrID > 0) {
            cvr = cardVoucherRuleRepository.getByCVRIDAndMallID(cvrID, mallID);
        } else {
            cvr = cardVoucherRuleRepository.getByRuleNoAndMallID(ruleNo, mallID);
        }
        return cvr;
    }

    /**
     * 根据券模板ID集合获取对应的券模板完整信息集合
     * <p>
     * 数据来源：CardVoucherRuleV2（券模板）+ CardVoucherRuleOrg（组织架构节点）
     * <p>
     * 组织架构查询规则：
     * - 可发放方（OrgType=1）：按 CCRuleID 匹配，Selected=true
     * - 可核销方（OrgType=2）：按 CCRuleID + VrID 匹配（VrID 取自模板的 verifiRuleVersionID），Selected=true
     *   可核销方有版本机制，每次变更可核销方会生成新的 VrID，仅返回当前版本数据
     * <p>
     * 可选过滤条件（均在 ruleIDs 基础上做 AND 收窄）：
     * - CreateNodeID：有值时匹配 CardVoucherRuleV2.CreateNodeID
     * - SendNodeIDList：有值时该券可发放方(OrgType=1) NodeID 必须命中其一
     * - UseNodeIDList：有值时该券可核销方(OrgType=2, 当前VrID) NodeID 必须命中其一
     *
     * @param request 接口入参
     * @return 券模板列表
     */
    public APIResponse<List<GetRuleListByIDsModel>> getListByIDs(GetRuleListByIDsParam request) {
        // 基础参数校验
        if (request == null || request.getRuleIDs() == null || request.getRuleIDs().isEmpty()) {
            return APIResponse.fail(APIClientCode.ParamError.getCode(), APIClientCode.ParamError.getDesc());
        }

        // 1. 查询 CardVoucherRuleV2
        List<CardVoucherRuleV2> ruleList = cardVoucherRuleV2Repository.getListByIDList(request.getRuleIDs());
        if (ruleList == null || ruleList.isEmpty()) {
            return APIResponse.fail(APIClientCode.DataIsNull.getCode(), APIClientCode.DataIsNull.getDesc());
        }

        // 1.1 CreateNodeID 过滤：有值时匹配 CardVoucherRuleV2.CreateNodeID
        if (request.getCreateNodeID() != null && request.getCreateNodeID() > 0) {
            long createNodeID = request.getCreateNodeID();
            ruleList = ruleList.stream()
                    .filter(r -> r.getCreateNodeId() == createNodeID)
                    .toList();
            if (ruleList.isEmpty()) {
                return APIResponse.fail(APIClientCode.DataIsNull.getCode(), APIClientCode.DataIsNull.getDesc());
            }
        }

        List<Long> ruleIdList = ruleList.stream().map(CardVoucherRuleV2::getId).toList();

        // 2. 可发放方（CCRuleID 匹配，OrgType=1，Selected=1）
        List<CardVoucherRuleOrg> sendOrgs = cardVoucherRuleOrgRepository.getSendNodes(ruleIdList);
        Map<Long, List<CardVoucherRuleOrg>> sendMap = sendOrgs.stream()
                .collect(Collectors.groupingBy(CardVoucherRuleOrg::getCcRuleID));

        // 3. 可核销方（CCRuleID + VrID 匹配，OrgType=2，Selected=1）
        //    查询层用 VrID IN (当前所有模板的 verifiRuleVersionID) 过滤掉历史版本数据，
        //    内存层再按 (CCRuleID, VrID) 精确匹配每个模板的当前版本
        List<Long> vrIDs = ruleList.stream()
                .map(CardVoucherRuleV2::getVerifiRuleVersionID)
                .filter(vr -> vr > 0)
                .distinct()
                .toList();
        Map<Long, List<CardVoucherRuleOrg>> verifyMap = new HashMap<>();
        if (!vrIDs.isEmpty()) {
            List<CardVoucherRuleOrg> verifyOrgs = cardVoucherRuleOrgRepository.getVerifyNodes(ruleIdList, vrIDs);
            verifyMap = verifyOrgs.stream()
                    .collect(Collectors.groupingBy(CardVoucherRuleOrg::getCcRuleID));
        }

        // 4. 拼接结果集
        List<GetRuleListByIDsModel> resultList = new ArrayList<>();
        for (CardVoucherRuleV2 rule : ruleList) {
            List<CardVoucherRuleOrg> sendOrgList = sendMap.get(rule.getId());
            // 可核销方组织节点（从分组中过滤出当前 VrID 的记录）
            List<CardVoucherRuleOrg> ruleVerifyOrgs = verifyMap.get(rule.getId());
            List<CardVoucherRuleOrg> useOrgList = ruleVerifyOrgs == null ? null : ruleVerifyOrgs.stream()
                    .filter(o -> Objects.equals(o.getVrID(), rule.getVerifiRuleVersionID()))
                    .toList();

            // SendNodeIDList 过滤：有值时该券可发放方 NodeID 必须命中其一
            if (request.getSendNodeIDList() != null && !request.getSendNodeIDList().isEmpty()
                    && !containsAnyNode(sendOrgList, request.getSendNodeIDList())) {
                continue;
            }
            // UseNodeIDList 过滤：有值时该券可核销方 NodeID 必须命中其一
            if (request.getUseNodeIDList() != null && !request.getUseNodeIDList().isEmpty()
                    && !containsAnyNode(useOrgList, request.getUseNodeIDList())) {
                continue;
            }

            GetRuleListByIDsModel ruleModel = CardVoucherRuleMapping.INSTANCE.toGetRuleListByIDsModel(rule);
            ruleModel.setRuleID(rule.getId());
            // 废弃字段，硬编码 false
            ruleModel.setIsAllApplyBusiness(false);
            // 券模板有效期描述
            ruleModel.setValidityDateDesc(CouponBusiness.getUseSpanDsc(
                    rule.getIndateType(), rule.getFixedDateBegin(), rule.getFixedDateEnd(),
                    rule.getDelayEffectiveDays(), rule.getDelayEffectiveTime(),
                    rule.getEffectiveDays(), rule.getEffectiveTime(), rule.getDateCycleType()));
            // 可发放方组织节点
            ruleModel.setSendNodeList(toOrgDTOList(sendOrgList));
            // 可核销方组织节点
            if (useOrgList != null) {
                ruleModel.setUseNodeList(toOrgDTOList(useOrgList));
            }
            resultList.add(ruleModel);
        }

        return APIResponse.success(resultList);
    }

    /**
     * 判断组织节点集合中是否存在 NodeID 命中给定集合的记录
     */
    private boolean containsAnyNode(List<CardVoucherRuleOrg> orgs, List<Long> nodeIDs) {
        if (orgs == null || orgs.isEmpty()) {
            return false;
        }
        return orgs.stream().anyMatch(o -> o.getNodeId() != null && nodeIDs.contains(o.getNodeId()));
    }

    /**
     * CardVoucherRuleOrg → CardVoucherRuleOrgDTO 转换
     */
    private List<CardVoucherRuleOrgDTO> toOrgDTOList(List<CardVoucherRuleOrg> orgs) {
        if (orgs == null || orgs.isEmpty()) {
            return new ArrayList<>();
        }
        List<CardVoucherRuleOrgDTO> list = new ArrayList<>(orgs.size());
        for (CardVoucherRuleOrg org : orgs) {
            CardVoucherRuleOrgDTO dto = new CardVoucherRuleOrgDTO();
            dto.setNodeType(org.getNodeType());
            dto.setNodeId(org.getNodeId());
            dto.setNodeName(org.getNodeName());
            list.add(dto);
        }
        return list;
    }

    /**
     * 根据后台查询条件获取券模板
     * <p>
     * 数据来源：CardVoucherRuleV2（券模板）+ CardVoucherRuleOrg（组织架构节点）
     * <p>
     * 组织架构查询规则：
     * - 可发放方（OrgType=1）：通过 EXISTS 子查询关联 NodeIDList 筛选模板
     * - 可核销方（OrgType=2）：按 CCRuleID + VrID 匹配（VrID 取自模板的 verifiRuleVersionID），Selected=true
     *
     * @param request 查询参数
     * @return 券模板列表（分页）
     */
    public APIResponse<GetRulesModel> getRules(GetRulesParam request) {
        // 1. 校验 NodeIDList
        if (request == null || request.getNodeIDList() == null || request.getNodeIDList().isEmpty()) {
            return APIResponse.fail(APIClientCode.ParamError.getCode(), APIClientCode.ParamError.getDesc());
        }

        // 2. 查询 V2 模板（XML mapper 单次 EXISTS 查询，分页）
        QueryResult<CardVoucherRuleV2> data = cardVoucherRuleV2Repository.getRules(request);

        // 3. 批量查组织节点（send + verify），按 CCRuleID 分组
        List<Long> ruleIdList = data.getList().stream().map(CardVoucherRuleV2::getId).toList();
        Map<Long, List<CardVoucherRuleOrg>> sendMap = cardVoucherRuleOrgRepository.getSendNodes(ruleIdList)
                .stream().collect(Collectors.groupingBy(CardVoucherRuleOrg::getCcRuleID));

        List<Long> vrIDs = data.getList().stream()
                .map(CardVoucherRuleV2::getVerifiRuleVersionID)
                .distinct()
                .toList();
        Map<Long, List<CardVoucherRuleOrg>> verifyMap = new HashMap<>();
        if (!vrIDs.isEmpty()) {
            verifyMap = cardVoucherRuleOrgRepository.getVerifyNodes(ruleIdList, vrIDs)
                    .stream().collect(Collectors.groupingBy(CardVoucherRuleOrg::getCcRuleID));
        }

        // 4. 拼接结果集
        GetRulesModel result = new GetRulesModel();
        result.setGetRulesList(new ArrayList<>());

        for (CardVoucherRuleV2 rule : data.getList()) {
            GetRules_Out outData = CardVoucherRuleMapping.INSTANCE.toGetRulesOut(rule);
            // 计算字段
            outData.setYxq(CouponBusiness.getUseSpanDsc(rule.getIndateType(), rule.getFixedDateBegin(),
                    rule.getFixedDateEnd(), rule.getDelayEffectiveDays(), rule.getDelayEffectiveTime(),
                    rule.getEffectiveDays(), rule.getEffectiveTime(), rule.getDateCycleType()));
            outData.setDesc(CouponBusiness.generateCouponDesc(rule));
            outData.setTypeName(CouponBusiness.getTypeDesc2(rule.getType()));
            // 可发放方组织节点
            outData.setSendNodeList(toOrgDTOList(sendMap.get(rule.getId())));
            // 可核销方组织节点（从分组中过滤出当前 VrID 的记录）
            List<CardVoucherRuleOrg> ruleVerifyOrgs = verifyMap.get(rule.getId());
            if (ruleVerifyOrgs != null) {
                List<CardVoucherRuleOrg> matched = ruleVerifyOrgs.stream()
                        .filter(o -> Objects.equals(o.getVrID(), rule.getVerifiRuleVersionID()))
                        .toList();
                outData.setUseNodeList(toOrgDTOList(matched));
            }
            result.getGetRulesList().add(outData);
        }

        result.setCount(data.getCount());

        return APIResponse.success(result);
    }

    // 没有集团券分配给商场的玩法了
    /*
     * 获取指定集团券模板下分配到商场的券模板基础信息
     *
     * @param request 请求参数
     * @return 分配信息列表
    public APIResponse<List<GetDistributionForGroupRuleModel>> getDistributionForGroupRule(GetDistributionForGroupRuleRequest request) {
        // 入参校验
        if (request == null || request.getGroupRuleNo() == null || request.getGroupRuleNo().isEmpty()) {
            return APIResponse.fail(APIClientCode.ParamError.getCode(),APIClientCode.ParamError.getDesc());
        }

        List<CardVoucherRule> ruleList = cardVoucherRuleRepository.getBaseBelongListForGroupRule(request);
        if (ruleList == null || ruleList.isEmpty()) {
            return APIResponse.success("未获取到任何分配的券数据", new ArrayList<>());
        }

        // 结果集拼接
        List<GetDistributionForGroupRuleModel> modelList = new ArrayList<>(ruleList.size());
        for (CardVoucherRule rule : ruleList) {
            GetDistributionForGroupRuleModel model = new GetDistributionForGroupRuleModel();
            model.setMallID(rule.getMallID());
            model.setMallRuleNo(rule.getRuleNo());
            model.setStoreCount(rule.getStoreCount());
            model.setStoreOverCount(rule.getStoreOverCount());
            modelList.add(model);
        }

        return APIResponse.success(modelList);
    }
    */
}
