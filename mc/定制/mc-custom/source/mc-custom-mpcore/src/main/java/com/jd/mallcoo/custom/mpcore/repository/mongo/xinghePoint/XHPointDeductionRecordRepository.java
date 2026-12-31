package com.jd.mallcoo.custom.mpcore.repository.mongo.xinghePoint;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xinghe.point.PointDeductionRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xhj.IntegralDeductionRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.xinghePoint.PointDeductionRecordRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.UserEnergyResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredValueCard;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHPointDeductionRecord;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

@Repository
public class XHPointDeductionRecordRepository extends BaseRepository<XHPointDeductionRecord> {

    public Pager<PointDeductionRecordDto> qryIntegralDeductionRecordPage(PointDeductionRecordRequest req, boolean isAllCount) {

        Criteria criteria;

        if (req.getGroupID() != 0) {
            criteria = Criteria.where("GroupID").is(req.getGroupID());
        } else {
            criteria = Criteria.where("MallID").is(req.getMallID());
        }


        if(req.getMallCardTypeID() != null){
            criteria.and("MallCardTypeID").is(req.getMallCardTypeID());
        }

        if(req.getRuleID() != null){
            criteria.and("RuleID").is(req.getRuleID());
        }
        if(req.getShopID() != null){
            criteria.and("ShopID").is(req.getShopID());
        }
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }
        if (StringUtils.isNotEmpty(req.getCardNo())) {
            criteria.and("CardNo").is(req.getCardNo());
        }
        if(req.getStatus() != null){
            criteria.and("Status").is(req.getStatus());
        }
        if (StringUtils.isNotEmpty(req.getRuleName())) {
            criteria.and("RuleName").regex(".*" + req.getRuleName() + ".*");
        }
        if (req.getStartTime() != null && req.getEndTime() != null) {
            Criteria endTime = Criteria.where("CreateTime").gte(req.getStartTime()); //展示结束时间 大于等于 搜索开始时间
            Criteria startTime = Criteria.where("CreateTime").lte(req.getEndTime()); //展示开始时间 小于【等于】 搜索结束时间
            criteria.andOperator(endTime, startTime);
        }

        // 创建 Query 对象并设置 allowDiskUse
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        query.allowDiskUse(true);

        if (isAllCount){
            long totalCount = count(criteria);
            List<PointDeductionRecordDto> dto = new ArrayList<>();
            return new Pager<>(0, 0, totalCount, dto);
        }

        return getPage(req.getPageIndex(), req.getPageSize(), query, PointDeductionRecordDto.class, null);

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


    public void batchUpdateGroupID(long mallId, long groupID){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        update.set("GroupID",groupID);
        Query query = new Query(criteria);
        mongoTemplate.updateMulti(query, update, XHPointDeductionRecord.class);
    }
}
