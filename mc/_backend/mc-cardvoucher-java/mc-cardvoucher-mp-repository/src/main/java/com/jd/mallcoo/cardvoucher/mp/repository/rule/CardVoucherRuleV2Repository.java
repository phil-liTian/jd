package com.jd.mallcoo.cardvoucher.mp.repository.rule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2ListRequest;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.AuditStatus;
import com.jd.mallcoo.cardvoucher.enums.Basic.RuleStatus;
import com.jd.mallcoo.cardvoucher.mp.repository.base.MPCardVoucherBaseRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.mapper.CardVoucherRuleV2SqlMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;

/**
 * 卡券模板 V2 仓储（MySQL / MyBatis-Plus）
 */
@Repository
//@DS("coupon")
public class CardVoucherRuleV2Repository extends MPCardVoucherBaseRepository<CardVoucherRuleV2, Long> {


    @Autowired
    private CardVoucherRuleV2SqlMapper sqlMapper;

    /**
     * 按 createNodeType + createNodeId 查询最大编号模板
     */
    public CardVoucherRuleV2 getByMaxRuleNo(int createNodeType, long createNodeId) {
        QueryWrapper<CardVoucherRuleV2> qw = new QueryWrapper<>();
        qw.eq("CreateNodeType", createNodeType)
                .eq("CreateNodeID", createNodeId)
                .orderByDesc("RuleNo")
                .last("LIMIT 1");
        return get(qw);
    }

    /**
     * 按 RuleNo 查询模板
     */
    public CardVoucherRuleV2 getByRuleNo(String ruleNo) {
        QueryWrapper<CardVoucherRuleV2> qw = new QueryWrapper<>();
        qw.eq("RuleNo", ruleNo);
        return get(qw);
    }

    /**
     * 按主键 ID 查询模板
     */
    public CardVoucherRuleV2 getById(long id) {
        QueryWrapper<CardVoucherRuleV2> qw = new QueryWrapper<>();
        qw.eq("ID", id);
        return get(qw);
    }

    /**
     * 根据卡券模板ID集合批量查询券模板
     *
     * @param ids 模板ID集合
     * @return 券模板列表
     */
    public List<CardVoucherRuleV2> getListByIDs(List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return Collections.emptyList();
        }
        QueryWrapper<CardVoucherRuleV2> qw = new QueryWrapper<>();
        qw.in("ID", ids);
        return getList(qw);
    }

    /**
     * 按主键更新实体
     */
    public void updateById(CardVoucherRuleV2 entity) {
        getMapper().updateById(entity);
    }

    /**
     * 审核通过（无草稿）：激活模板并回写核销版本与组织 MD5
     */
    public void updateOnApproveWithoutDraft(long id, long verifiRuleVersionID,
                                            String orgSendMd5, String orgVerifyMd5,
                                            long updateID, String updateName, LocalDateTime updateTime) {
        UpdateWrapper<CardVoucherRuleV2> uw = new UpdateWrapper<>();
        uw.eq("ID", id)
                .set("AuditStatus", AuditStatus.Approved.getCode())
                .set("RuleStatus", RuleStatus.Active.getCode())
                .set("VerifiRuleVersionID", verifiRuleVersionID)
                .set("OrgSendMd5", orgSendMd5)
                .set("OrgVerifyMd5", orgVerifyMd5)
                .set("UpdateID", updateID)
                .set("UpdateName", updateName)
                .set("UpdateTime", updateTime);
        updateOne(uw);
    }

    /**
     * 审核通过（有草稿）：用草稿可编辑字段覆盖主表并激活
     */
    public void updateOnApproveWithDraft(long id, CardVoucherRuleV2 draftRule,
                                         long verifiRuleVersionID, String orgSendMd5, String orgVerifyMd5,
                                         long updateID, String updateName, LocalDateTime updateTime) {
        UpdateWrapper<CardVoucherRuleV2> uw = new UpdateWrapper<>();
        uw.eq("ID", id)
                // 基础信息
                .set("Subtitle", draftRule.getSubtitle())
                .set("SingleCosts", draftRule.getSingleCosts())
                .set("ReduceMoney", draftRule.getReduceMoney())
                .set("Deductible", draftRule.getDeductible())
                .set("DiscountAmount", draftRule.getDiscountAmount())
                .set("ConsumerHotline", draftRule.getConsumerHotline())
                .set("CreateNodeType", draftRule.getCreateNodeType())
                .set("CreateNodeID", draftRule.getCreateNodeId())
                .set("CreateNodeName", draftRule.getCreateNodeName())
                // 三方券
                .set("IsThirdVCode", draftRule.getIsThirdVCode())
                .set("TprNo", draftRule.getTprNo())
                .set("TprName", draftRule.getTprName())
                .set("TprCustomParam", draftRule.getTprCustomParam())
                .set("TenantID", draftRule.getTenantID())
                // 有效期
                .set("ValidStartTime", draftRule.getValidStartTime())
                .set("ValidEndTime", draftRule.getValidEndTime())
                .set("IndateType", draftRule.getIndateType())
                .set("FixedDateBegin", draftRule.getFixedDateBegin())
                .set("FixedDateEnd", draftRule.getFixedDateEnd())
                .set("DelayEffectiveDays", draftRule.getDelayEffectiveDays())
                .set("DelayEffectiveTime", draftRule.getDelayEffectiveTime())
                .set("EffectiveDays", draftRule.getEffectiveDays())
                .set("EffectiveTime", draftRule.getEffectiveTime())
                .set("DateCycleType", draftRule.getDateCycleType())
                // 时段 / 库存 / 使用
                .set("PartTimeList", draftRule.getPartTimeList(),
                        "jdbcType=VARCHAR,typeHandler=com.jd.mallcoo.cardvoucher.entity.typehandler.IntegerListTypeHandler")
                .set("UseDesc", draftRule.getUseDesc())
                // 停车券
                .set("InsteadMoney", draftRule.getInsteadMoney())
                .set("InsteadTime", draftRule.getInsteadTime())
                // 说明 / 展示
                .set("ExchangeInfo", draftRule.getExchangeInfo())
                .set("YouHuiInfo", draftRule.getYouHuiInfo())
                .set("Subsidy", draftRule.getSubsidy())
                .set("ShowType", draftRule.getShowType())
                .set("DPTList", draftRule.getDptList(),
                        "jdbcType=VARCHAR,typeHandler=com.jd.mallcoo.cardvoucher.entity.typehandler.DailyPartTimeListTypeHandler")
                // 适用业务
                .set("IsAllSendChannel", draftRule.getIsAllSendChannel())
                .set("SendChannelList", draftRule.getSendChannelList(),
                        "jdbcType=VARCHAR,typeHandler=com.jd.mallcoo.cardvoucher.entity.typehandler.IntegerListTypeHandler")
                .set("UseChannelList", draftRule.getUseChannelList(),
                        "jdbcType=VARCHAR,typeHandler=com.jd.mallcoo.cardvoucher.entity.typehandler.IntegerListTypeHandler")
                // 转赠
                .set("IsDonation", draftRule.getIsDonation())
                .set("DonationCount", draftRule.getDonationCount())
                // 使用范围
                .set("IsUseDist", draftRule.getIsUseDist())
                .set("DistKM", draftRule.getDistKM())
                // 跳转按钮 / 过期提醒
                .set("JumpButton", draftRule.getJumpButton(),
                        "jdbcType=VARCHAR,typeHandler=com.jd.mallcoo.cardvoucher.entity.typehandler.JsonTypeHandler")
                .set("IsExpireMsg", draftRule.getIsExpireMsg())
                .set("ExpireMsgTime", draftRule.getExpireMsgTime(),
                        "jdbcType=VARCHAR,typeHandler=com.jd.mallcoo.cardvoucher.entity.typehandler.JsonTypeHandler")
                // 状态 + 版本
                .set("HasDraft", false)
                .set("AuditStatus", AuditStatus.Approved.getCode())
                .set("RuleStatus", RuleStatus.Active.getCode())
                .set("VerifiRuleVersionID", verifiRuleVersionID)
                .set("OrgSendMd5", orgSendMd5)
                .set("OrgVerifyMd5", orgVerifyMd5)
                // 审计
                .set("UpdateID", updateID)
                .set("UpdateName", updateName)
                .set("UpdateTime", updateTime);
        updateOne(uw);
    }

    /**
     * 分页查询券模板列表（支持多条件筛选）
     */
    public Tuple<List<CardVoucherRuleV2>, Long> getPageList(QueryWrapper<CardVoucherRuleV2> qw, int pageSize, int pageIndex) {
        long total = count(qw);
        int offset = (pageIndex - 1) * pageSize;
        qw.orderByDesc("ID").last("LIMIT " + offset + ", " + pageSize);
        List<CardVoucherRuleV2> list = getList(qw);
        return new Tuple<>(list, total);
    }

    /**
     * 分页查询券模板列表（表 JOIN 方式，支持按可发放方/可核销方组织节点筛选）
     */
    public Tuple<List<CardVoucherRuleV2>, Long> getPageListWithJoin(CardVoucherRuleV2ListRequest req, int pageSize, int pageIndex) {
        long total = sqlMapper.countWithJoin(req);
        if (total == 0) {
            return new Tuple<>(List.of(), 0L);
        }
        int offset = (pageIndex - 1) * pageSize;
        List<CardVoucherRuleV2> list = sqlMapper.selectPageWithJoin(req, offset, pageSize);
        return new Tuple<>(list, total);
    }

    /**
     * 原子新增库存
     *
     * @return 影响行数（0 表示 RuleNo 不存在）
     */
    public int addStock(String ruleNo, int quantity) {
        return sqlMapper.addStock(ruleNo, quantity);
    }

    /**
     * 原子减少库存（可用库存不足时返回 0）
     *
     * @return 影响行数（0 表示 RuleNo 不存在或可用库存不足）
     */
    public int reduceStock(String ruleNo, int quantity) {
        return sqlMapper.reduceStock(ruleNo, quantity);
    }
}
