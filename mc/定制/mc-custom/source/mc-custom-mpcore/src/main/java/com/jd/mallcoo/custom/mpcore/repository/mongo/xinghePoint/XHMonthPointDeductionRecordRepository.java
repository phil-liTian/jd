package com.jd.mallcoo.custom.mpcore.repository.mongo.xinghePoint;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xinghe.point.MonthIntegralDeductionRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xinghePoint.MonthIntegralDeductionRecordRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredValueCard;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHMonthPointDeductionRecord;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.mongodb.bulk.BulkWriteResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.BulkOperations;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Repository
public class XHMonthPointDeductionRecordRepository extends BaseStringRepository<XHMonthPointDeductionRecord> {

    public Pager<MonthIntegralDeductionRecordDto> qryMonthIntegralDeductionRecordPage(MonthIntegralDeductionRecordRequest req, boolean isAllCount) {

        Criteria criteria;

        if (req.getGroupID() != 0) {
            criteria = Criteria.where("GroupID").is(req.getGroupID());
        } else {
            criteria = Criteria.where("MallID").is(req.getMallID());
        }
        if(req.getShopID() != null){
            criteria.and("ShopID").is(req.getShopID());
        }
        if (StringUtils.isNotEmpty(req.getShopName())) {
            criteria.and("ShopName").regex(".*" + req.getShopName() + ".*");
        }
        if (StringUtils.isNotEmpty(req.getYear())) {
            criteria.and("Year").is(Integer.parseInt(req.getYear()));
        }
        if (StringUtils.isNotEmpty(req.getMonth())) {
            criteria.and("Month").is(Integer.parseInt(req.getMonth()));
        }

        // 创建 Query 对象并设置 allowDiskUse
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        query.allowDiskUse(true);

        if (isAllCount){
            long totalCount = count(criteria);
            List<MonthIntegralDeductionRecordDto> dto = new ArrayList<>();
            return new Pager<>(0, 0, totalCount, dto);
        }

        return getPage(req.getPageIndex(), req.getPageSize(), query, MonthIntegralDeductionRecordDto.class, null);

    }



    public void upsertRecordList(List<XHMonthPointDeductionRecord> recordList){

        BulkOperations bulkOps = mongoTemplate.bulkOps(BulkOperations.BulkMode.UNORDERED, XHMonthPointDeductionRecord.class);

        for (XHMonthPointDeductionRecord record : recordList) {
            Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(record.getMallID()).and("Year").is(record.getYear())
                    .and("Month").is(record.getMonth()).and("ShopID").is(record.getShopID()));
            Update update = new Update();
            update.set("MallID", record.getMallID());
            update.set("MallName", record.getMallName());
            update.set("Year", record.getYear());
            update.set("Month", record.getMonth());
            update.set("GroupID", record.getGroupID());
            update.set("ShopID", record.getShopID());
            update.set("ShopName", record.getShopName());
            update.set("Amount", record.getAmount());
            update.set("UseBonus", record.getUseBonus());
            update.set("DeductionAmount", record.getDeductionAmount());
            update.set("PayAmount", record.getPayAmount());
            update.set("CreateTime", LocalDateTime.now());
            update.set("UpdateTime", LocalDateTime.now());

            // 将更新操作添加到批量操作中，upsert为true表示如果不存在则插入
            bulkOps.upsert(query, update);
        }
        // 执行批量操作
        BulkWriteResult result = bulkOps.execute();
        // 可以根据需要处理结果
        System.out.println("Modified count: " + result.getModifiedCount());

    }


    public void updateRemark(XHMonthPointDeductionRecord request)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId());
        Update update = new Update();
        update.set("Remark", request.getRemark());
        update.set("UpdateTime", request.getUpdateTime());
        update.set("UpdatorID", request.getUpdatorId());
        update.set("Updator", request.getUpdator());

        mongoTemplate.updateFirst(new Query(criteria), update, XHMonthPointDeductionRecord.class);
    }



}
