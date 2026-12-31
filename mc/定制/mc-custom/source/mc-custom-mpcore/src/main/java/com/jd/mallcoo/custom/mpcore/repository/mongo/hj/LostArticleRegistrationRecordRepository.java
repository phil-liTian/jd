package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.hj.RecruitmentStatusEnum;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.huiju.LostArticleRegistrationRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.huiju.LostArticleRegistrationRecordRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJLostArticleRegistrationRecord;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-04-12
 */
@Repository
public class LostArticleRegistrationRecordRepository extends BaseIDRepository<HJLostArticleRegistrationRecord> {
    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;
    /**
     * 分页获取数据
     * @param request
     * @return
     */
    public Pager<LostArticleRegistrationRecordDto> getLostArticleRegistrationRecordPageList(LostArticleRegistrationRecordRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        criteria.and("ProjectType").is(request.getProjectType());
        if(StringUtils.isNotEmpty(request.getMobile())){
            criteria.and("Mobile").is(request.getMobile());
        }
        if(StringUtils.isNotEmpty(request.getUserName())){
            criteria.and("UserName").is(request.getUserName());
        }
        if(StringUtils.isNotEmpty(request.getCategoryId())){
            criteria.and("CategoryId").is(request.getCategoryId());
        }
        if(request.getLostArticleStatus()!=null){
            criteria.and("LostArticleStatus").is(request.getLostArticleStatus());
        }
        if(request.getRecruitmentStatus()!=null){
            criteria.and("RecruitmentStatus").is(request.getRecruitmentStatus());
        }
        if(request.getTime()!=null){
            criteria.and("Time").is(request.getTime());
        }
        if(request.getOrderStatus()!=null){
            criteria.and("OrderStatus").is(request.getOrderStatus());
        }
        Criteria cri=null;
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
        cri=null;
        if (request.getTimeStart() != null) {
            cri=Criteria.where("Time").gte(request.getTimeStart());
        }
        if (request.getTimeEnd() != null) {
            if(cri==null){
                cri=Criteria.where("Time").lte(request.getTimeEnd());
            }else{
                cri.lte(request.getTimeEnd());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, HJLostArticleRegistrationRecord.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<HJLostArticleRegistrationRecord> list = mongoTemplate.find(query, HJLostArticleRegistrationRecord.class);
        var dto = ModelConverterUtil.toVos(list, LostArticleRegistrationRecordDto.class);
        return new Pager<LostArticleRegistrationRecordDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

    /**
     * 根据ID和MAllID获取详情
     * @return
     */
    public HJLostArticleRegistrationRecord getRecordByIDAndMallID(long id,long mallId){
            var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
            return mongoTemplate.findOne(new Query(where),HJLostArticleRegistrationRecord.class);
    }

    /**
     * 新增获取更新
     * @return
     */
    public HJLostArticleRegistrationRecord updateRecord(HJLostArticleRegistrationRecord record,String requestJson){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
         if(record.getId()<=0){
             var orderNo = autoIncrementedRepository.getNextCode("HJLAF",
                     record.getMallid(), HJLostArticleRegistrationRecord.class.getName(),
                     "OrderNo", "0000000000");
             record.setOrderNo(orderNo);
             //region 基础字段
             record.setProjectType(1);
             record.setCreateTime(LocalDateTime.now());
             record.setUpdateTime(LocalDateTime.now());
             record.setIsDel(false);
             //endregion
             record.setOrderStatus(1);
             record.setLostArticleStatus(0);
             record.setRegistrationStatus(1);
             record.setRecruitmentStatus(1);
             OperateLog log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),"招领登记");
             record.setLogs(new ArrayList<>(){{add(log);}});
             record=mongoTemplate.insert(record);
             return  record;
         }else {
             Criteria criteria = Criteria.where(DBConsts.ID).is(record.getId());
             Update update = new Update();
             OperateLog log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),"编辑招领订单:".concat(requestJson));
             update.set("UserName", record.getUserName());
             update.set("CategoryName", record.getCategoryName());
             update.set("CategoryId", record.getCategoryId());
             update.set("Address", record.getAddress());
             update.set("Time", record.getTime());
             update.set("Desc", record.getDesc());
             update.set("UserId", record.getUserId());
             update.set("Mobile", record.getMobile());
             update.push("Logs",log);
             if(record.getRecruitmentStatus()== RecruitmentStatusEnum.RECEIVED.getCode()||record.getRecruitmentStatus()==RecruitmentStatusEnum.DESTROYED.getCode()){
                 update.set("OrderStatus",2);
                 if(record.getRecruitmentStatus()==RecruitmentStatusEnum.RECEIVED.getCode()){
                     update.set("ReceivingTime",LocalDateTime.now());
                 }else{
                     update.set("ReceivingTime",null);
                 }
             }else{
                 update.set("OrderStatus",1);
                 update.set("ReceivingTime",null);
             }
             update.set("RecruitmentStatus",record.getRecruitmentStatus());
             update.set("Recipient",record.getRecipient());
             update.set("RecipientMobile",record.getRecipientMobile());
             update.set("RecipientId",record.getRecipientId());
             update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
             update.set("Photos",record.getPhotos());
             update.set("ParameterCode",record.getParameterCode());
             update.set("Parameters",record.getParameters());
             Query query = new Query(criteria);
             return  mongoTemplate.findAndModify(query, update, HJLostArticleRegistrationRecord.class);
         }
    }

    /**
     * 更新领取状态
     * @param id
     * @param mallId
     * @param recruitmentStatus
     * @return
     */
    public boolean updateRegistrationStatus(long id,long mallId,int  recruitmentStatus){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        if(recruitmentStatus== RecruitmentStatusEnum.RECEIVED.getCode()||recruitmentStatus==RecruitmentStatusEnum.DESTROYED.getCode()){
            update.set("OrderStatus",2);
            if(recruitmentStatus==RecruitmentStatusEnum.RECEIVED.getCode()){
                update.set("ReceivingTime",LocalDateTime.now());
            }else{
                update.set("ReceivingTime",null);
            }
        }else{
            update.set("OrderStatus",1);
            update.set("ReceivingTime",null);
        }
        update.set("RecruitmentStatus",recruitmentStatus);
        OperateLog log=new OperateLog(currentUser.getId(),currentUser.getName(),
                LocalDateTime.now(),"修改招领状态为:".concat(CommonEnum.getEnum(recruitmentStatus,RecruitmentStatusEnum.class).getDesc()));
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateFirst(query, update, HJLostArticleRegistrationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     *更新失物状态
     * @param id
     * @param mallId
     * @param lostArticleStatus
     * @return
     */
    public boolean updateLostArticleStatus(long id,long mallId,int  lostArticleStatus){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        if(lostArticleStatus==1){
            update.set("OrderStatus",2);
            update.set("ReceivingTime",LocalDateTime.now());
        }else{
            update.set("OrderStatus",1);
            update.set("ReceivingTime",null);
        }
        update.set("LostArticleStatus",lostArticleStatus);
        OperateLog log=new OperateLog(currentUser.getId(),currentUser.getName(),
                LocalDateTime.now(),"修改失物状态为:".concat(lostArticleStatus==1?"已找到":"未找到"));
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateFirst(query, update, HJLostArticleRegistrationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 批量更新招领状态
     * @param ids
     * @param mallId
     * @param recruitmentStatus
     * @return
     */
    public boolean BatchUpdateRegistrationStatus(List<Long> ids,long mallId,int  recruitmentStatus){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).in(ids).and(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        if(recruitmentStatus== RecruitmentStatusEnum.RECEIVED.getCode()||recruitmentStatus==RecruitmentStatusEnum.DESTROYED.getCode()){
            update.set("OrderStatus",2);
            if(recruitmentStatus==RecruitmentStatusEnum.RECEIVED.getCode()){
                update.set("ReceivingTime",LocalDateTime.now());
            }else{
                update.set("ReceivingTime",null);
            }
        }else{
            update.set("OrderStatus",1);
            update.set("ReceivingTime",null);
        }
        update.set("RecruitmentStatus",recruitmentStatus);
        OperateLog log=new OperateLog(currentUser.getId(),currentUser.getName(),
                LocalDateTime.now(),"批量修改招领状态为:".concat(CommonEnum.getEnum(recruitmentStatus,RecruitmentStatusEnum.class).getDesc()));
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateMulti(query, update, HJLostArticleRegistrationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 批量管理员取消
     * @return
     */
    public boolean BatchCancel(List<Long> ids,long mallId){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).in(ids).and(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        update.set("OrderStatus",-2);
        OperateLog log=new OperateLog(currentUser.getId(),currentUser.getName(),
                LocalDateTime.now(),"批量修改订单状态为:".concat("管理员取消"));
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateMulti(query, update, HJLostArticleRegistrationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }
    /**
     * 分页获取数据
     * @param request
     * @return
     */
    public List<HJLostArticleRegistrationRecord> getLostArticleRegistrationRecordExportList(LostArticleRegistrationRecordRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        criteria.and("ProjectType").is(request.getProjectType());
        if(StringUtils.isNotEmpty(request.getMobile())){
            criteria.and("Mobile").is(request.getMobile());
        }
        if(StringUtils.isNotEmpty(request.getUserName())){
            criteria.and("UserName").is(request.getUserName());
        }
        if(StringUtils.isNotEmpty(request.getCategoryId())){
            criteria.and("CategoryId").is(request.getCategoryId());
        }
        if(request.getLostArticleStatus()!=null){
            criteria.and("LostArticleStatus").is(request.getLostArticleStatus());
        }
        if(request.getRecruitmentStatus()!=null){
            criteria.and("RecruitmentStatus").is(request.getRecruitmentStatus());
        }
        if(request.getTime()!=null){
            criteria.and("Time").is(request.getTime());
        }
        if(request.getOrderStatus()!=null){
            criteria.and("OrderStatus").is(request.getOrderStatus());
        }
        Criteria cri=null;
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
        cri=null;
        if (request.getTimeStart() != null) {
            cri=Criteria.where("Time").gte(request.getTimeStart());
        }
        if (request.getTimeEnd() != null) {
            if(cri==null){
                cri=Criteria.where("Time").lte(request.getTimeEnd());
            }else{
                cri.lte(request.getTimeEnd());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        Query query = new Query(criteria);
        return mongoTemplate.find(query, HJLostArticleRegistrationRecord.class);
    }

    public List<HJLostArticleRegistrationRecord> getLostArticleRegistrationRecordList(HJLostArticleRegistrationRecord record ,String parameterCode,int projectType)
    {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(record.getMallid())
                .and("ProjectType").is(projectType)
                .and("ParameterCode").is(parameterCode)
                .and("CategoryId").is(record.getCategoryId());
        if(projectType==1){
            criteria.and("OrderStatus").is(1).and("RecruitmentStatus").is(1);
        }else if(projectType==2){
            criteria.and("OrderStatus").is(1).and("LostArticleStatus").is(-1);
        }
        Query query = new Query(criteria);
        return mongoTemplate.find(query, HJLostArticleRegistrationRecord.class);
    }
}
