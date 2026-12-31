package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.GetActivityRecordResponse;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.RelegationRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.GetActivityRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.RelegationRecordRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDBrilliantMemberRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDRelegationRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class XTDBrilliantMemberRecordRepository extends BaseIDRepository<XTDBrilliantMemberRecord> {


    public Pager<GetActivityRecordResponse> getActivityRecordList(GetActivityRecordRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("IsDel").is(false);
        if(StringUtils.isNotEmpty(request.getActivityId())){
            criteria.and("ActivityId").is(request.getActivityId());
        }

        if(StringUtils.isNotEmpty(request.getMobile())){
            criteria.and("Mobile").is(request.getMobile());
        }

        if(StringUtils.isNotEmpty(request.getCardNo())){
            criteria.and("CardNo").is(request.getCardNo());
        }

        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, XTDBrilliantMemberRecord.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<XTDBrilliantMemberRecord> list = mongoTemplate.find(query, XTDBrilliantMemberRecord.class);
        var dto = ModelConverterUtil.toVos(list, GetActivityRecordResponse.class);
        return new Pager<GetActivityRecordResponse>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

    /**
     * 获取会员同步记录
     */
    public XTDBrilliantMemberRecord getMemberRecord(long mallId, String activityId, String mobile){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ActivityId").is(activityId)
                .and("MemberMobile").is(mobile)
                .and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), XTDBrilliantMemberRecord.class);
    }

    public XTDBrilliantMemberRecord updateSuccess(long mallId, String recordNo){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("RecordNo").is(recordNo);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("IsUpdateCardLevel", true);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options, XTDBrilliantMemberRecord.class);
    }

    /**
     * 逻辑删除朗廷活动记录
     * @param id 记录ID
     * @param mallId 商场ID
     * @return 是否删除成功
     */
    public boolean deleteActivityRecord(long id, long mallId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("IsDel", true);

        var result = mongoTemplate.updateFirst(query, update, XTDBrilliantMemberRecord.class);
        return result.getModifiedCount() > 0;
    }
}
