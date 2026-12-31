package com.jd.mallcoo.cardvoucher.coupon.api.repository.rule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.contract.common.QueryResult;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper.CardVoucherRuleV2Mapper;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetRulesParam;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.RuleStatus;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 券模板V2信息仓储（忽略MallID）
 */
@Repository
public class CardVoucherRuleV2Repository extends CardVoucherBaseRepository<CardVoucherRuleV2, Long> {

    @Autowired
    private CardVoucherRuleV2Mapper cardVoucherRuleV2Mapper;

    /**
     * 根据券模板ID查询（忽略MallID）
     *
     * @param cvrID 券模板ID
     * @return 券模板V2
     */
    public CardVoucherRuleV2 getByCVRID(long cvrID) {
        QueryWrapper<CardVoucherRuleV2> qw = new QueryWrapper<>();
        qw.eq("id", cvrID);
        return get(qw);
    }

    /**
     * 根据券模板编号查询（忽略MallID）
     *
     * @param ruleNo 券模板编号
     * @return 券模板V2
     */
    public CardVoucherRuleV2 getByRuleNo(String ruleNo) {
        QueryWrapper<CardVoucherRuleV2> qw = new QueryWrapper<>();
        qw.eq("RuleNo", ruleNo);
        return get(qw);
    }

    /**
     * 根据券模板ID集合查询（忽略MallID）
     *
     * @param idList 卡券模板ID集合
     * @return 卡券模板V2列表
     */
    public List<CardVoucherRuleV2> getListByIDList(List<Long> idList) {
        QueryWrapper<CardVoucherRuleV2> qw = new QueryWrapper<>();
        qw.in("id", idList);
        return getList(qw);
    }

    /**
     * 修改剩余库存（忽略MallID）
     * <p>
     * 仅对剩余库存（StoreOverCount）做增减，不动总库存（StoreCount）。
     * 库存不足判断也仅判断剩余库存。
     *
     * @param cvrid      卡券模板ID
     * @param storeCount 库存(正数加，负数减)
     * @return 更新后的卡券模板V2
     */
    public CardVoucherRuleV2 operatingStoreCount(long cvrid, int storeCount) {
        try {
            UpdateWrapper<CardVoucherRuleV2> uw = new UpdateWrapper<>();
            uw.eq("id", cvrid);
            uw.setSql("StoreOverCount = StoreOverCount + " + storeCount);

            if (storeCount < 0) {
                uw.ge("StoreOverCount", Math.abs(storeCount));
            }

            QueryWrapper<CardVoucherRuleV2> qw = new QueryWrapper<>();
            qw.eq("id", cvrid);

            return findOneAndUpdate(qw, uw);
        } catch (Exception e) {
            return null;
        }
    }

    /**
     * 根据后台查询条件分页查询券模板V2
     * <p>
     * 通过 NodeIDList 关联 CardVoucherRuleOrg 可发放方（OrgType=1, Selected=1）进行 EXISTS 筛选，
     * SQL 定义在 resources/mapper/CardVoucherRuleV2Mapper.xml
     *
     * @param request 查询参数（NodeIDList 必须有值）
     * @return 券模板V2列表和总数
     */
    public QueryResult<CardVoucherRuleV2> getRules(GetRulesParam request) {
        // 券类型字符串转编码集合（type 为空时默认查 1-5 类）
        List<Integer> typeCodes = getTypeCodes(request.getType());

        long count = cardVoucherRuleV2Mapper.countGetRules(request, typeCodes);
        if (count == 0) {
            return new QueryResult<>(new ArrayList<>(), 0);
        }

        int pageSize = request.getPageSize() <= 0 ? 10 : request.getPageSize();
        int pageIndex = request.getPageIndex() <= 0 ? 1 : request.getPageIndex();
        int offset = (pageIndex - 1) * pageSize;

        List<CardVoucherRuleV2> list = cardVoucherRuleV2Mapper.selectPageGetRules(request, typeCodes, offset, pageSize);
        return new QueryResult<>(list, count);
    }

    /**
     * 将券类型字符串（逗号分隔）转换为编码集合
     * type 为空时返回默认类型集合 [1,2,3,4,5]
     */
    private List<Integer> getTypeCodes(String type) {
        List<Integer> typeCodes = new ArrayList<>();
        if (type != null && !type.isEmpty()) {
            String[] strs = type.split(",");
            for (String item : strs) {
                int typeValue = Integer.parseInt(item.trim());
                if (typeValue > 0) {
                    typeCodes.add(typeValue);
                }
            }
        } else {
            typeCodes.add(1);
            typeCodes.add(2);
            typeCodes.add(3);
            typeCodes.add(4);
            typeCodes.add(5);
        }
        return typeCodes;
    }

    /**
     * 根据券模板ID集合查询已激活的券模板【发券接口专用】
     *
     * @param idList 券模板ID集合
     * @return 已激活的券模板列表
     */
    public List<CardVoucherRuleV2> getListForSend(List<Long> idList) {
        if (idList == null || idList.isEmpty()) {
            return new ArrayList<>();
        }
        QueryWrapper<CardVoucherRuleV2> qw = new QueryWrapper<>();
        qw.in("id", idList).eq("RuleStatus", RuleStatus.Active.getCode());
        return getList(qw);
    }

    /**
     * 根据券模板编号集合查询已激活的券模板【发券接口专用】
     *
     * @param ruleNoList 券模板编号集合
     * @return 已激活的券模板列表
     */
    public List<CardVoucherRuleV2> getListByRuleNoList(List<String> ruleNoList) {
        if (ruleNoList == null || ruleNoList.isEmpty()) {
            return new ArrayList<>();
        }
        QueryWrapper<CardVoucherRuleV2> qw = new QueryWrapper<>();
        qw.in("RuleNo", ruleNoList).eq("RuleStatus", RuleStatus.Active.getCode());
        return getList(qw);
    }
}
