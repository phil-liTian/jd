package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.UpdateCardLevelRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.UpdateCardLevelRecordPageRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDUpdateCardLevelRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-04-23
 */
@Repository
public class XTDUpdateCardLevelRecordRepository extends BaseRepository<XTDUpdateCardLevelRecord> {
    /**
     *更新标签
     * @param id
     * @return
     */
    public boolean updateTag(long id,String tagName,OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs", log);
        update.set("TagName",tagName);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XTDUpdateCardLevelRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 更新卡级名称
     * @param id
     * @param log
     * @return
     */
    public  boolean updateCard(long id,String cardType,OperateLog log)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("CardTypeAfter",cardType);
        update.push("Logs", log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XTDUpdateCardLevelRecord.class);
        return updateResult.getModifiedCount() > 0;
    }
    /**
     * 更新当前卡级
     * @return
     */
    public boolean updateCardBefore(long id,long userId, String cardNo,Integer cardTypeId ,String cardType,OperateLog log) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("UserId", userId);
        update.set("CardTypeIdBefore",cardTypeId);
        update.set("CardTypeBefore",cardType);
        update.set("CardNo",cardNo);
        update.push("Logs", log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XTDUpdateCardLevelRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 更新日志
     * @param id
     * @param log
     * @return
     */
    public boolean updateLog(long id,OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs", log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XTDUpdateCardLevelRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 更新状态
     * @return
     */
    public boolean updateStatus(long id,Boolean isUpdateCardLevel,Boolean isAddTag,OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(isUpdateCardLevel!=null){
            update.set("IsUpdateCardLevel", isUpdateCardLevel);
        }
        if(isAddTag!=null){
            update.set("IsAddTag", isAddTag);
        }
        update.push("Logs", log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XTDUpdateCardLevelRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     *  根据id查询记录
     * @param id
     * @return
     */
    public XTDUpdateCardLevelRecord getUpdateCardLevelRecord(long id) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        criteria.and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(criteria),XTDUpdateCardLevelRecord.class);
    }

    /**
     * 获取保级明细分页数据
     * @param request
     * @return
     */
    public Pager<UpdateCardLevelRecordDto> getUpdateCardLevelRecordPageList(UpdateCardLevelRecordPageRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        Criteria cri=null;
        if(!StringUtils.isEmpty(request.getMobile())){
            criteria.and("Mobile").is(request.getMobile());
        }
        if(request.getRecordId()!=null){
            criteria.and("RecordId").is(request.getRecordId());
        }
        if(request.getTagId()!=null){
            criteria.and("TagId").is(request.getTagId());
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
        long totalCount = mongoTemplate.count(query, XTDUpdateCardLevelRecord.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<XTDUpdateCardLevelRecord> list = mongoTemplate.find(query, XTDUpdateCardLevelRecord.class);
        var dto = ModelConverterUtil.toVos(list, UpdateCardLevelRecordDto.class);
        return new Pager<UpdateCardLevelRecordDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

}
