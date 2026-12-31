package com.jd.mallcoo.custom.mpcore.repository.mongo.yubei;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.yubei.ExportPunchInRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.yubei.PunchInRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.yubei.PunchInRecordListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.regex.Pattern;

/**
 * @author liuxiaoqing45
 * @date 2022-06-08
 */
@Repository
public class PunchInRecordRepository extends BaseRepository<PunchInRecord> {
    /**
     * 获取活动分页数据
     * @param request
     * @return
     */
    public Pager<PunchInRecordDto> getRecordPageList(PunchInRecordListRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        Criteria cri=null;
        if(request.getStatus()!=null){
            criteria.and("Status").is(request.getStatus());
        }
        if(request.getActivityId()!=null){
            criteria.and("ActivityId").is(request.getActivityId());
        }
        if(StringUtils.isNotEmpty(request.getActivityName())){
            Pattern pattern = Pattern.compile("^.*" + request.getActivityName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.and("ActivityName").regex(pattern);
        }
        if(request.getRewardBonusStatus()!=null){
            criteria.and("RewardBonusStatus").is(request.getRewardBonusStatus());
        }
        if(request.getRewardCouponStatus()!=null){
            criteria.and("RewardCouponStatus").is(request.getRewardCouponStatus());
        }
        if (request.getStartTime() != null) {
            cri=Criteria.where(DBConsts.CREATE_TIME).gte(request.getStartTime());
        }
        if (request.getEndTime() != null) {
            if(cri==null){
                cri=Criteria.where(DBConsts.UPDATE_TIME).lte(request.getEndTime());
            }else{
                cri.lte(request.getEndTime());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, PunchInActivity.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<PunchInRecord> list = mongoTemplate.find(query, PunchInRecord.class);
        var dto = ModelConverterUtil.toVos(list, PunchInRecordDto.class);
        return new Pager<PunchInRecordDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

    /**
     * 获取导出数据
     * @return
     */
    public List<ExportPunchInRecordDto> getRecordPageExportList(PunchInRecordListRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        Criteria cri=null;
        if(request.getStatus()!=null){
            criteria.and("Status").is(request.getStatus());
        }
        if(request.getActivityId()!=null){
            criteria.and("ActivityId").is(request.getActivityId());
        }
        if(StringUtils.isNotEmpty(request.getActivityName())){
            Pattern pattern = Pattern.compile("^.*" + request.getActivityName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.and("ActivityName").regex(pattern);
        }
        if(request.getRewardBonusStatus()!=null){
            criteria.and("RewardBonusStatus").is(request.getRewardBonusStatus());
        }
        if(request.getRewardCouponStatus()!=null){
            criteria.and("RewardCouponStatus").is(request.getRewardCouponStatus());
        }
        if (request.getStartTime() != null) {
            cri=Criteria.where(DBConsts.CREATE_TIME).gte(request.getStartTime());
        }
        if (request.getEndTime() != null) {
            if(cri==null){
                cri=Criteria.where(DBConsts.UPDATE_TIME).lte(request.getEndTime());
            }else{
                cri.lte(request.getEndTime());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        Query query = new Query(criteria);
        List<PunchInRecord> list = mongoTemplate.find(query, PunchInRecord.class);
        return  ModelConverterUtil.toVos(list, ExportPunchInRecordDto.class);
    }

    /**
     * 根据ID活动
     * @return
     */
    public PunchInRecord getRecordById(long id, long mallId) {
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), PunchInRecord.class);
    }

    /**
     * 查询多个
     * @return
     */
    public List<PunchInRecord> getRecordByIds(List<Long> ids,long mallId){
        var where = Criteria.where(DBConsts.ID).in(ids).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.find(new Query(where), PunchInRecord.class);
    }

    /**
     * 添加logs
     * @return
     */
    public PunchInRecord addLogs(long id,OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs",log);
        return mongoTemplate.findAndModify(new Query(criteria), update, PunchInRecord.class);
    }

    /**
     * 添加logs
     * @return
     */
    public boolean addLogsByIds(List<Long> ids,OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).in(ids);
        Update update = new Update();
        update.push("Logs",log);
        return mongoTemplate.updateMulti(new Query(criteria), update, PunchInRecord.class).getModifiedCount()==ids.size();
    }

    /**
     * 变更状态
     * @return
     */
    public PunchInRecord autoChangeStatus(long id,int status,OperateLog autoInfo,OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Status", status);
        update.set(DBConsts.UPDATE_TIME, autoInfo.getOperatorTime());
        update.set(DBConsts.UPDATOR_ID, autoInfo.getOperatorID());
        update.set(DBConsts.UPDATOR, autoInfo.getOperatorName());
        update.set("auditInfo",autoInfo);
        update.push("Logs",log);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update,options, PunchInRecord.class);
    }

    /**
     * 变更积分状态
     * @param id
     * @param status
     * @param log
     * @return
     */
    public PunchInRecord autoChangeRewardBonusStatus(long id, Integer status, OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("RewardBonusStatus", status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        return mongoTemplate.findAndModify(new Query(criteria), update, PunchInRecord.class);
    }

    /**
     * 变更发券状态
     * @param id
     * @param status
     * @param log
     * @return
     */
    public PunchInRecord autoChangeRewardCouponStatus(long id,Integer status,OperateLog log,List<PunchInRecord.CouponInfo> coupons){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("RewardCouponStatus", status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        update.set("Coupons",coupons);
        return mongoTemplate.findAndModify(new Query(criteria), update, PunchInRecord.class);
    }
}
