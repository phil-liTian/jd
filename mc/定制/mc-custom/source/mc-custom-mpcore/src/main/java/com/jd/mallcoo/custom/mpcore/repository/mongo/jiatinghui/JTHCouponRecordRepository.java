package com.jd.mallcoo.custom.mpcore.repository.mongo.jiatinghui;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.jiatinghui.GetCouponRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.xhj.IntegralDeductionRecordRequest;
import com.jd.mallcoo.custom.mp.contract.response.jiatinghui.GetCouponRecordResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.jiatinghui.JTHSendCouponRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHPointDeductionRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class JTHCouponRecordRepository extends BaseIDRepository<JTHSendCouponRecord> {

    public Pager<GetCouponRecordResponse> qryCouponRecordPage(GetCouponRecordRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        if(req.getStatus() != null){
            criteria.and("Status").is(req.getStatus());
        }
        if(req.getRuleID() != null){
            criteria.and("RuleID").is(req.getRuleID());
        }
        if (StringUtils.isNotEmpty(req.getName())) {
            criteria.and("Name").regex(".*" + req.getName() + ".*");
        }
        if (StringUtils.isNotEmpty(req.getRefRuleID())) {
            criteria.and("RefRuleID").is(req.getRefRuleID());
        }
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }
        if (StringUtils.isNotEmpty(req.getRefName())) {
            criteria.and("RefName").regex(".*" + req.getRefName() + ".*");
        }

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetCouponRecordResponse.class, "CreateTime");
    }

    public  boolean updateDeductionAmount(long id, Double refundAmount, Double refundBonus){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();

        if (refundAmount != null) {
            update.inc("DeductionAmount", -refundAmount);
        }
        if (refundBonus != null) {
            update.inc("UseBonus", -refundBonus);
        }

        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XHPointDeductionRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean updateLogs(long id, ConciseOperateLog log) {
        return updateLogs(id, log, null, null);
    }

    public boolean updateLogs(long id, ConciseOperateLog log, Integer refundType, String rollBackRefID) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if (log != null) {
//            update.push("Logs", log);
        }
        if (refundType != null) {
            update.set("RefundType", refundType);
            update.set("Status", refundType);
        }
        if (rollBackRefID != null) {
            update.push("RollBackRefIDList", rollBackRefID);
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XHPointDeductionRecord.class);
        return updateResult.getModifiedCount() > 0;
    }


}
