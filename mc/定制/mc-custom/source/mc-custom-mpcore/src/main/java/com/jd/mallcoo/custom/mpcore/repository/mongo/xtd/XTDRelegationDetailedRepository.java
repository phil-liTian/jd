package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.RelegationDetailedDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.RelegationDetailedRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDRelegationDetailed;
import org.apache.commons.lang3.StringUtils;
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
public class XTDRelegationDetailedRepository extends BaseRepository<XTDRelegationDetailed>
{
    @Autowired
    private MongoTemplate mongoTemplate;

    public Pager<RelegationDetailedDto> getRelegationDetailedPageList(RelegationDetailedRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        Criteria cri=null;
        if(StringUtils.isNotEmpty(request.getMobile())){
            criteria.and("mobile").is(request.getMobile());
        }
        if(request.getRecordId()!=null){
            criteria.and("RecordId").is(request.getRecordId());
        }
        if (request.getCreateTimeStart() != null) {
            cri=Criteria.where(DBConsts.UPDATE_TIME).gte(request.getCreateTimeStart());
        }
        if (request.getCreateTimeEnd() != null) {
            if(cri==null){
                cri=Criteria.where(DBConsts.UPDATE_TIME).lt(request.getCreateTimeEnd());
            }else{
                cri.lt(request.getCreateTimeEnd());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, XTDRelegationDetailed.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<XTDRelegationDetailed> list = mongoTemplate.find(query, XTDRelegationDetailed.class);
        var dto = ModelConverterUtil.toVos(list, RelegationDetailedDto.class);
        return new Pager<RelegationDetailedDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }
    /**
     * 添加日志
     * @param id
     * @param log
     * @return
     */
    public boolean addLog(long id, OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if (log != null) {
            update.push("Logs", log);
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XTDRelegationDetailed.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 更新结果
     * @return
     */
    public boolean updateResult(long id,boolean isSuccess,String failMessage, OperateLog log)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("IsSuccess", isSuccess);
        update.set("FailMessage", failMessage);
        if (log != null) {
            update.push("Logs", log);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XTDRelegationDetailed.class);
        return updateResult.getModifiedCount() > 0;
    }
}
