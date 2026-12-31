package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd;

import com.jd.mallcoo.custom.common.enums.xtd.ProcessingStatusEnum;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.RelegationRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.RelegationRecordRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDRelegationRecord;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
@Repository
public class XTDRelegationRecordRepository extends BaseRepository<XTDRelegationRecord>
{
    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     *  根据id查询记录
     * @param id
     * @return
     */
    public XTDRelegationRecord getRelegationRecord(long id) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        criteria.and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(criteria),XTDRelegationRecord.class);
    }
    /**
     * 获取保级明细分页数据
     * @param request
     * @return
     */
    public Pager<RelegationRecordDto> getRelegationRecordPageList(RelegationRecordRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        Criteria cri=null;
        if(request.getType()!=null){
            criteria.and("Type").is(request.getType());
        }else{
            criteria.and("Type").in(1,2);
        }
        if (request.getCreateTimeStart() != null) {
            cri=Criteria.where(DBConsts.CREATE_TIME).gte(request.getCreateTimeStart());
        }
        if (request.getCreateTimeEnd() != null) {
            if(cri==null){
                cri=Criteria.where(DBConsts.CREATE_TIME).lt(request.getCreateTimeEnd());
            }else{
                cri.lt(request.getCreateTimeEnd());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, XTDRelegationRecord.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<XTDRelegationRecord> list = mongoTemplate.find(query, XTDRelegationRecord.class);
        var dto = ModelConverterUtil.toVos(list, RelegationRecordDto.class);
        return new Pager<RelegationRecordDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }
    /**
     * 更新状态
     * @return
     */
    public boolean updateStatus(long id, int status, OperateLog log, Long count, Long successCount) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("ProcessingStatus", status);
        if (log != null) {
            update.push("Logs", log);
        }
        if(count!=null){
            update.set("Count", count);
        }
        if(successCount!=null){
            update.set("SuccessCount", successCount);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR_ID, currentUser.getId());
        update.set(DBConsts.UPDATOR, currentUser.getName());
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XTDRelegationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 更新状态
     * @return
     */
    public boolean updateStatus(long id, int status, OperateLog log, Long count, Long successCount,String resultUrl) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("ProcessingStatus", status);
        if (log != null) {
            update.push("Logs", log);
        }
        if(count!=null){
            update.set("Count", count);
        }
        if(successCount!=null){
            update.set("SuccessCount", successCount);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR_ID, currentUser.getId());
        update.set(DBConsts.UPDATOR, currentUser.getName());
        update.set("ResultUrl", resultUrl);
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XTDRelegationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 添加凭证
     * @param id
     * @param approvalFileUrl
     * @param approvalFileName
     * @return
     */
    public boolean UpdateApprovalVoucher(long id,String approvalFileUrl,String approvalFileName)
    {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID, currentUser.getId());
        update.set(DBConsts.UPDATOR, currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set("ApprovalFileUrl", approvalFileUrl);
        update.set("ApprovalFileName", approvalFileName);
        update.push("Logs", new  OperateLog(currentUser.getId(),currentUser.getName(),LocalDateTime.now(),"上传审批凭证"));
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateFirst(query, update, XTDRelegationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 查找当前是否有执行中的
     * @return
     */
    public boolean IsExecuting(long mallId,int type)
    {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("processingStatus").is(ProcessingStatusEnum.EXECUTING.getCode()).and("Type").is(type);
        return mongoTemplate.exists(new Query(criteria),XTDRelegationRecord.class);
    }

    /**
     * 批量处理数据
     * @param mallId
     */
    public void  brushData(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        update.set("Type", 1);
        mongoTemplate.updateMulti(new Query(criteria), update, XTDRelegationRecord.class);
    }

}
