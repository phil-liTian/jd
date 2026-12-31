package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.huiju.BroadcastRegistrationRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.huiju.ExportBroadcastRegistrationRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.huiju.BroadcastRegistrationRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.UpdateBroadcastRegistrationRecordStatusRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJBroadcastRegistrationRecord;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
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
 * @date 2022-04-12
 */
@Repository
public class BroadcastRegistrationRecordRepository extends BaseIDRepository<HJBroadcastRegistrationRecord> {

    /**
     * 根据主键ID和UserID
     * @return
     */
    public HJBroadcastRegistrationRecord getRecordByIdAndMallID(long id,long mallId){
        var where = Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(where),HJBroadcastRegistrationRecord.class);
    }
    /**
     * 分页获取数据
     * @param request
     * @return
     */
    public Pager<BroadcastRegistrationRecordDto> getBroadcastRegistrationRecordPageList(BroadcastRegistrationRecordRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if(StringUtils.isNotEmpty(request.getMobile())){
            criteria.and("Mobile").is(request.getMobile());
        }
        if(StringUtils.isNotEmpty(request.getUserName())){
            criteria.and("UserName").is(request.getUserName());
        }
        if(StringUtils.isNotEmpty(request.getCategoryId())){
            criteria.and("CategoryId").is(request.getCategoryId());
        }
        if(request.getOrderStatus()!=null){
            criteria.and("OrderStatus").is(request.getOrderStatus());
        }
        if(request.getAuditStatus()!=null){
            criteria.and("AuditStatus").is(request.getAuditStatus());
        }
        if(request.getBroadcastStatus()!=null){
            criteria.and("BroadcastStatus").is(request.getBroadcastStatus());
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, HJBroadcastRegistrationRecord.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<HJBroadcastRegistrationRecord> list = mongoTemplate.find(query, HJBroadcastRegistrationRecord.class);
        var dto = ModelConverterUtil.toVos(list, BroadcastRegistrationRecordDto.class);
        return new Pager<BroadcastRegistrationRecordDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

    /**
     * 更新广播订单的状态
     * @return
     */
    public boolean UpdateBroadcastRegistrationRecordStatus(UpdateBroadcastRegistrationRecordStatusRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId());
        Update update = new Update();
        OperateLog log=new OperateLog();
        if(request.getStatus()==1){//审核通过
            update.set("AuditStatus", 2);
            update.set("AuditTime",LocalDateTime.now());
            update.set("BroadcastStatus", 1);
            log.setOperatorID(currentUser.getId());
            log.setOperatorName(currentUser.getName());
            log.setOperatorTime(LocalDateTime.now());
            log.setRemarks("审核通过");
        }else if(request.getStatus()==2){//审核驳回
            update.set("AuditStatus", -1);
            update.set("AuditTime",LocalDateTime.now());
            update.set("RejectReason",request.getRemark());
            update.set("PresetRejectReason",request.getRemark1());
            log.setOperatorID(currentUser.getId());
            log.setOperatorName(currentUser.getName());
            log.setOperatorTime(LocalDateTime.now());
            log.setRemarks("审核驳回，驳回原因：".concat(request.getRemark()));
        }else if(request.getStatus()==3){//广播
            update.set("BroadcastStatus", 2);
            update.set("BroadcastTime",LocalDateTime.now());
            log.setOperatorID(currentUser.getId());
            log.setOperatorName(currentUser.getName());
            log.setOperatorTime(LocalDateTime.now());
            log.setRemarks("已广播");
        }else if(request.getStatus()==4){//广播
            update.set("BroadcastStatus", -1);
            update.set("BroadcastTime",LocalDateTime.now());
            log.setOperatorID(currentUser.getId());
            log.setOperatorName(currentUser.getName());
            log.setOperatorTime(LocalDateTime.now());
            log.setRemarks("取消广播");
        }
        update.push("Logs",log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateFirst(query, update, HJBroadcastRegistrationRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 获取导出数据
     * @param request
     * @return
     */
    public List<ExportBroadcastRegistrationRecordDto> getBroadcastRegistrationRecordExportList(BroadcastRegistrationRecordRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if(StringUtils.isNotEmpty(request.getMobile())){
            criteria.and("Mobile").is(request.getMobile());
        }
        if(StringUtils.isNotEmpty(request.getUserName())){
            criteria.and("UserName").is(request.getUserName());
        }
        if(StringUtils.isNotEmpty(request.getCategoryId())){
            criteria.and("CategoryId").is(request.getCategoryId());
        }
        if(request.getOrderStatus()!=null){
            criteria.and("OrderStatus").is(request.getOrderStatus());
        }
        if(request.getAuditStatus()!=null){
            criteria.and("AuditStatus").is(request.getAuditStatus());
        }
        if(request.getBroadcastStatus()!=null){
            criteria.and("BroadcastStatus").is(request.getBroadcastStatus());
        }
        Query query = new Query(criteria);
        List<HJBroadcastRegistrationRecord> list = mongoTemplate.find(query, HJBroadcastRegistrationRecord.class);
        return   ModelConverterUtil.toVos(list, ExportBroadcastRegistrationRecordDto.class);

    }
}
