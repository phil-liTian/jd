package com.jd.mallcoo.custom.core.repository.mongo.hj;

import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJLostArticleRegistrationRecord;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2022-04-13
 */
@Repository
public class LostArticleRegistrationRecordRepository extends BaseIDRepository<HJLostArticleRegistrationRecord> {

    @Autowired
    public AutoIncrementedRepository autoIncrementedRepository;

    /**
     * 模糊搜索失物订单编号
     * @return
     */
    public List<String> getRecruitmentOrderNoByOrderNo(String orderNo,long mallId){
        Pattern pattern = Pattern.compile("^.*" + orderNo + ".*$", Pattern.CASE_INSENSITIVE);
        var criteria=Criteria.where(DBConsts.MAll_ID).is(mallId).and("ProjectType").is(1).and("OrderNo").regex(pattern).and("OrderStatus").is(1);
        Query query = new Query(criteria);
        query.skip(0);
        query.limit(10);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        query.fields().include("OrderNo");
        List<HJLostArticleRegistrationRecord> list = mongoTemplate.find(query, HJLostArticleRegistrationRecord.class);
        if(CollectionUtils.isEmpty(list)){
            return new ArrayList<>();
        }
        return list.stream().map(HJLostArticleRegistrationRecord::getOrderNo).collect(Collectors.toList());
    }
    /**
     * 根据主键ID和UserID
     * @return
     */
    public HJLostArticleRegistrationRecord getRecordById(long id, long mallId){
        var where = Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(where),HJLostArticleRegistrationRecord.class);
    }
    /**
     * 根据主键ID和UserID
     * @return
     */
    public HJLostArticleRegistrationRecord getRecordByIdAndUserId(long id, long userId, long mallId){
        var where = Criteria.where("UserId")
                .is(userId)
                .and(DBConsts.ID).is(id)
                .and(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(where),HJLostArticleRegistrationRecord.class);
    }
    /**
     * 取消订单
     * @return
     */
    public boolean cancelOrder(HJLostArticleRegistrationRecord record){
        Criteria criteria = Criteria.where(DBConsts.ID).is(record.getId());
        Update update = new Update();
        OperateLog log=new OperateLog(LoginUtil.getUserId(),record.getUserName(), LocalDateTime.now(),"取消订单");
        update.set("OrderStatus", -1);
        update.set("LostArticleStatus",0);
        update.push("Logs",log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateFirst(query, update, HJLostArticleRegistrationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 完成订单
     * @param id
     * @return
     */
    public boolean completeOrder(long id,String recruitmentOrderNo){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        OperateLog log=new OperateLog(LoginUtil.getUserId(),"", LocalDateTime.now(),"用户主动选择:已找到");
        update.set("OrderStatus", 2);
        update.set("LostArticleStatus", 1);
        update.push("Logs",log);
        if(StringUtils.isNotEmpty(recruitmentOrderNo)){
            update.set("RecruitmentOrderNo", recruitmentOrderNo);
        }
        update.set("ReceivingTime",LocalDateTime.now());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateFirst(query, update, HJLostArticleRegistrationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 创建记录
     * @param record
     * @return
     */
    public HJLostArticleRegistrationRecord createRecord(HJLostArticleRegistrationRecord record)
    {
        var orderNo = autoIncrementedRepository.getNextCode("HJLA", record.getMallid(), HJLostArticleRegistrationRecord.class.getName(),
                "OrderNo", "0000000000");
        //region 基础字段
        record.setProjectType(2);
        record.setOrderNo(orderNo);
        record.setCreateTime(LocalDateTime.now());
        record.setUpdateTime(LocalDateTime.now());
        record.setIsDel(false);
        //endregion
        record.setOrderStatus(1);
        record.setLostArticleStatus(-1);
        record.setRegistrationStatus(1);
        record.setRecruitmentStatus(0);
        return  mongoTemplate.insert(record);
    }

    /**
     * 获取客服台订单
     * @return
     */
    public HJLostArticleRegistrationRecord getRecruitmentOrder(long mallId,String orderNo){
        var where = Criteria.where("OrderNo")
                .is(orderNo)
                .and(DBConsts.MAll_ID).is(mallId).and("ProjectType").is(1);
        return mongoTemplate.findOne(new Query(where),HJLostArticleRegistrationRecord.class);
    }

    /**
     *
     * @return
     */
    public boolean UpdateRecruitmentOrderStatus(long id,String LostArticleOrderNo, long mallId,
                                                String recipient ,long recipientId,String recipientMobile){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        update.set("OrderStatus",2);
        update.set("ReceivingTime",LocalDateTime.now());
        update.set("RecruitmentStatus",2);
        update.set("Recipient",recipient);
        update.set("RecipientId",recipientId);
        update.set("RecipientMobile",recipientMobile);
        OperateLog log=new OperateLog(0,"",
                LocalDateTime.now(),"小程序用户前端关联，关联失物登录订单编号为:".concat(LostArticleOrderNo));
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateFirst(query, update, HJLostArticleRegistrationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 添加日志
     * @param id
     * @param log
     * @return
     */
    public boolean addLog(long id,OperateLog log)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs",log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateFirst(query, update, HJLostArticleRegistrationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }
}
