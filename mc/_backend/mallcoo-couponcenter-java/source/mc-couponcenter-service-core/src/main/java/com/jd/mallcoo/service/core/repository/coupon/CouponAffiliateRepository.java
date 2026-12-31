package com.jd.mallcoo.service.core.repository.coupon;

import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponAffiliate;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import com.jd.mallcoo.service.inner.contract.v1.coupon.entity.InnerCouponAffiliate_Out;
import org.apache.commons.collections4.IterableUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;

/**
 * 券 附属规则信息表 - 仓储
 */
@Repository
public class CouponAffiliateRepository extends CouponExtBaseRepository<CouponAffiliate, String> {

    /**
     * 根据券主键ID集合，获取其对应的附属信息集合
     *
     * @param couponIDs 券中心的券主键ID集合
     * @return 附属信息集合
     */
    public List<CouponAffiliate> getListByCouponIDs(List<Long> couponIDs) {
        Query query = new Query(Criteria.where("CouponID").in(couponIDs));
        query.fields().exclude("CreateTime").exclude("UpdateID").exclude("UpdateName").exclude("UpdateTime")
                .exclude("GraphicDescList").exclude("BusineServiceList");

        return getList(query);
    }

    /**
     * 根据券主键ID，获取其对应的附属信息
     *
     * @param couponID 券中心的券主键ID
     * @return 附属信息
     */
    public CouponAffiliate getByCouponID(long couponID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("CouponID").is(couponID));
        return get(query);
    }

    /**
     * 根据券ID集合，获取其对应的附属信息基础字段集合
     *
     * @param couponIDs 券中心的券主键ID集合
     * @return 附属信息基础字段集合
     */
    public List<CouponAffiliate> getBaseListByCouponIDs(List<Long> couponIDs) {
        List<Long> list = IterableUtils.toList(couponIDs);
        Query query = new Query(Criteria.where("CouponID").in(list));
        query.fields().include("CouponID").include("IsUseDist").include("DistKM")
                .include("CouponCenterRuleNo").include("ShowType").include("PartTimeList").include("DPTList");

        return getList(query);
    }

    /**
     * 根据券ID集合和规则编号获取券附属信息
     *
     * @param couponIDs 券ID集合
     * @param ruleNo 规则编号
     * @return 券附属信息
     */
    public CouponAffiliate getByCouponIDsAndRuleNo(List<Long> couponIDs, String ruleNo) {
        Query query = new Query();
        query.addCriteria(Criteria.where("CouponID").in(couponIDs).and("CouponCenterRuleNo").is(ruleNo));
        return get(query);
    }

    /**
     * 更新券附属规则信息（发券完成后同步券信息）
     *
     * @param coupon 券实体
     * @param model  券模板同步Model
     */
    public void affiliateDataSync(CardVoucherInfo coupon, InnerCouponAffiliate_Out model) {
        Query query = new Query(Criteria.where("CouponID").is(coupon.getId()));

        Update update = new Update();
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Type", coupon.getType());
        update.set("Name", coupon.getName());
        if (model.getSubtitle() != null) {
            update.set("Subtitle", model.getSubtitle());
        }
        if (model.getSingleCosts() != null) {
            update.set("SingleCosts", model.getSingleCosts());
        }
        if (model.getColor() != null) {
            update.set("Color", model.getColor());
        }
        if (model.getReduceMoney() != null) {
            update.set("ReduceMoney", model.getReduceMoney());
        }
        if (model.getDeductible() != null) {
            update.set("Deductible", model.getDeductible());
        }
        if (model.getDiscountAmount() != null) {
            update.set("DiscountAmount", model.getDiscountAmount());
        }
        if (model.getDesc() != null) {
            update.set("Desc", model.getDesc());
        }
        if (model.getCoverImage() != null) {
            update.set("CoverImage", model.getCoverImage());
        }
        if (model.getGraphicDescList() != null && !model.getGraphicDescList().isEmpty()) {
            update.set("GraphicDescList", model.getGraphicDescList());
        }
        if (model.getConsumerHotline() != null) {
            update.set("ConsumerHotline", model.getConsumerHotline());
        }

        // 对于有效期及核销限制时间字段的修改
        updateIndate(update, model);

        if (model.getIsShareLQLink() != null) {
            update.set("IsShareLQLink", model.getIsShareLQLink());
        }
        if (model.getVerification() > 0) {
            update.set("Verification", model.getVerification());
        }
        if (model.getIsPwdForVerify() != null) {
            update.set("IsPwdForVerify", model.getIsPwdForVerify());
        }
        if (model.getOperationTips() != null) {
            update.set("OperationTips", model.getOperationTips());
        }
        if (model.getUseDesc() != null) {
            update.set("UseDesc", model.getUseDesc());
        }
        if (model.getMallLogo() != null) {
            update.set("MallLogo", model.getMallLogo());
        }

        // 停车券专用字段
        if (model.getInsteadMoney() != null) {
            update.set("InsteadMoney", model.getInsteadMoney());
        }
        if (model.getInsteadTime() != null) {
            update.set("InsteadTime", model.getInsteadTime());
        }

        if (model.getExchangeInfo() != null) {
            update.set("ExchangeInfo", model.getExchangeInfo());
        }
        if (model.getYouHuiInfo() != null) {
            update.set("YouHuiInfo", model.getYouHuiInfo());
        }
        if (model.getSubsidy() != null) {
            update.set("Subsidy", model.getSubsidy());
        }
        if (model.getShowType() > 0) {
            update.set("ShowType", model.getShowType());
        }

        // 券适用业务
        if (model.getIsAllApplyBusiness() != null) {
            update.set("IsAllApplyBusiness", model.getIsAllApplyBusiness());
        }
        if (model.getApplyChannelList() != null && !model.getApplyChannelList().isEmpty()) {
            update.set("ApplyChannelList", model.getApplyChannelList());
        }

        // 券适用按钮
        if (model.getUseButton() != null) {
            update.set("UseButton", model.getUseButton());
        }

        // 获取对于所有备注字段的修改
        updateRemarks(update, model);

        updateOne(query, update);
    }

    /**
     * 对于有效期及核销限制时间字段的修改
     *
     * @param update 更新对象
     * @param model  券模板同步Model
     */
    private void updateIndate(Update update, InnerCouponAffiliate_Out model) {
        if (model.getIndateType() > 0) {
            update.set("IndateType", model.getIndateType());
        }
        if (model.getFixedDateBegin() != null) {
            update.set("FixedDateBegin", model.getFixedDateBegin());
        }
        if (model.getFixedDateEnd() != null) {
            update.set("FixedDateEnd", model.getFixedDateEnd());
        }
        if (model.getDelayEffectiveDays() != null) {
            update.set("DelayEffectiveDays", model.getDelayEffectiveDays());
        }
        if (model.getDelayEffectiveTime() != null) {
            update.set("DelayEffectiveTime", model.getDelayEffectiveTime());
        }
        if (model.getEffectiveDays() != null) {
            update.set("EffectiveDays", model.getEffectiveDays());
        }
        if (model.getEffectiveTime() != null) {
            update.set("EffectiveTime", model.getEffectiveTime());
        }
        if (model.getDateCycleType() > 0) {
            update.set("DateCycleType", model.getDateCycleType());
        }

        // 可用周（周一、周二、……）
        if (model.getPartTimeList() != null && !model.getPartTimeList().isEmpty()) {
            update.set("PartTimeList", model.getPartTimeList());
        }
        // 每周可用时段
        if (model.getDPTList() != null && !model.getDPTList().isEmpty()) {
            update.set("DPTList", model.getDPTList());
        }

        // 可用日期段
        if (model.getPartDateList() != null && !model.getPartDateList().isEmpty()) {
            update.set("PartDateList", model.getPartDateList());
        }
    }

    /**
     * 获取对于所有备注字段的修改
     *
     * @param update 更新对象
     * @param model  券模板同步Model
     */
    private void updateRemarks(Update update, InnerCouponAffiliate_Out model) {
        if (model.getRemark1() != null) {
            update.set("Remark1", model.getRemark1());
        }
        if (model.getRemark2() != null) {
            update.set("Remark2", model.getRemark2());
        }
        if (model.getRemark3() != null) {
            update.set("Remark3", model.getRemark3());
        }
        if (model.getRemark4() != null) {
            update.set("Remark4", model.getRemark4());
        }
        if (model.getRemark5() != null) {
            update.set("Remark5", model.getRemark5());
        }
        if (model.getRemark6() != null) {
            update.set("Remark6", model.getRemark6());
        }
        if (model.getRemark7() != null) {
            update.set("Remark7", model.getRemark7());
        }
        if (model.getRemark8() != null) {
            update.set("Remark8", model.getRemark8());
        }
        if (model.getRemark9() != null) {
            update.set("Remark9", model.getRemark9());
        }
        if (model.getRemark10() != null) {
            update.set("Remark10", model.getRemark10());
        }
    }

    /**
     * 根据券ID集合获取券附属信息基础字段集合（用于撤销核销记录）
     *
     * @param couponIDs 券ID集合
     * @return 券附属信息基础字段集合
     */
    public List<CouponAffiliate> getListByCouponIDsForCancelList(List<Long> couponIDs) {
        Query query = new Query(Criteria.where("CouponID").in(couponIDs));
        query.fields()
                .include("CouponID")
                .include("CouponCenterRuleID")
                .include("Subtitle");
        return getList(query);
    }
}


