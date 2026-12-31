package com.jd.mallcoo.sms.center.mp.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.common.Pager;
import com.jd.mallcoo.sms.center.common.data.BalanceNoticeSupplier;
import com.jd.mallcoo.sms.center.common.enums.CommonEnum;
import com.jd.mallcoo.sms.center.common.enums.SmsBalanceNoticeStatus;
import com.jd.mallcoo.sms.center.common.utils.ModelConverterUtil;
import com.jd.mallcoo.sms.center.mp.contract.base.IdLongBaseRequest;
import com.jd.mallcoo.sms.center.mp.contract.request.BrushingDataSmsBalanceNoticeRequest;
import com.jd.mallcoo.sms.center.mp.contract.request.SmsBalanceNoticePageRequest;
import com.jd.mallcoo.sms.center.mp.contract.request.UpdateBalanceNoticeRequest;
import com.jd.mallcoo.sms.center.mp.contract.request.UpdateNoticeStatusRequest;
import com.jd.mallcoo.sms.center.mp.contract.response.SmsBalanceNoticeDto;
import com.jd.mallcoo.sms.center.mp.core.client.mall.MallClient;
import com.jd.mallcoo.sms.center.mp.core.client.mall.dto.AllGroupMallRequest;
import com.jd.mallcoo.sms.center.mp.core.client.mall.dto.GroupMallModel;
import com.jd.mallcoo.sms.center.mp.core.client.mall.dto.GroupModel;
import com.jd.mallcoo.sms.center.mp.core.repository.mongo.SmsBalanceNoticeRepo;
import com.jd.mallcoo.sms.center.mp.core.repository.mongo.SmsSettingRepo;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsBalanceNotice;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-01-23
 * 余额通知
 */
@Service
public class SmsBalanceNoticeService extends BaseService {

    @Autowired
    private SmsBalanceNoticeRepo smsBalanceNoticeRepo;

    @Autowired
    private SmsSettingRepo smsSettingRepo;

    @Autowired
    private MallClient mallClient;

    //region  批量刷数据
    public SmsBalanceNotice brushingData(BrushingDataSmsBalanceNoticeRequest request) {
        SmsBalanceNotice smsBalanceNotice = ModelConverterUtil.toVo(request, SmsBalanceNotice.class, (source, target) -> {
            if (target != null && source != null) {
                var targetObj = (SmsBalanceNotice) target;
                var sourceObj = (BrushingDataSmsBalanceNoticeRequest) source;
                targetObj.setStatus(CommonEnum.getEnum(sourceObj.getStatus(), SmsBalanceNoticeStatus.class));
            }
        });
        if(request.getOriginalId()>0){
            var oldSmsBalanceNotice=smsBalanceNoticeRepo.getSmsBalanceNoticeById(request.getOriginalId());
            if(oldSmsBalanceNotice!=null){
                smsBalanceNotice.setId(oldSmsBalanceNotice.getId());
            }
        }
        if (smsBalanceNotice.getId() > 0) {
            smsBalanceNotice = smsBalanceNoticeRepo.findOneAndUpdate(smsBalanceNotice, "CreatorId", "Creator"
                    , "CreateTime", "UpdaterID", "Updater", "UpdateTime", "NoticeUserName", "NoticeUserEmail", "NoticeMalls", "Status");
        }
        smsBalanceNoticeRepo.save(smsBalanceNotice);
        return smsBalanceNotice;
    }
    //endregion

    /**
     * 分页获取通知配置数据
     *
     * @param request
     * @return
     */
    public BizResult<Pager<SmsBalanceNoticeDto>> getSmsBalanceNoticePage(SmsBalanceNoticePageRequest request) {
        List<Criteria> criteriaList = new ArrayList<>();
        criteriaList.add(Criteria.where(DBConst.IS_DEL).ne(true));
        if (!StringUtils.isEmpty(request.getNoticeUserName())) {
            criteriaList.add(Criteria.where("NoticeUserName").is(request.getNoticeUserName()));
        }
        if (request.getStatus() != null) {
            criteriaList.add(Criteria.where("Status").is(request.getStatus()));
        } else {
            criteriaList.add(Criteria.where("Status").in(0, 1));
        }
        Query query = new Query();
        if (!CollectionUtils.isEmpty(criteriaList)) {
            Criteria criteria = new Criteria().andOperator(criteriaList);
            query.addCriteria(criteria);
        }
        query.with(Sort.by(Sort.Direction.DESC, DBConst.UPDATE_TIME));
        var result = smsBalanceNoticeRepo.getPage(query, request.getPageIndex(), request.getPageSize(), SmsBalanceNoticeDto.class);
        return new BizResult<>(result);
    }

    /**
     * 获取可余额通知的项目
     *
     * @return
     */
    public BizResult<List<GroupModel>> getAllGroupMallList() {
        var allGroupMallListResult = mallClient.GetAllGroupMallList(new AllGroupMallRequest());
        List<GroupModel> allGroupMalls=new ArrayList<>();
        if (allGroupMallListResult!=null&&allGroupMallListResult.getGroupList()!=null) {
            allGroupMalls= allGroupMallListResult.getGroupList();
        }
        List<GroupModel> result=new ArrayList<>();
        if (!CollectionUtils.isEmpty(allGroupMalls))
        {
            var smsSettings = smsSettingRepo.GetBalanceNoticeSmsSettings(BalanceNoticeSupplier.Supplier);
            for (var group: allGroupMalls) {
                List<GroupMallModel> mallEntities = new ArrayList<>();
                for (var mall : group.getGroupMallList())
                {
                    if (smsSettings.stream().anyMatch(f -> f.getMallId() == mall.getMallId()))
                    {
                        mallEntities.add(mall);
                    }
                }
                if (!CollectionUtils.isEmpty(mallEntities))
                {
                    group.setGroupMallList(mallEntities);
                    result.add(group);
                }
            }
        }
        return new BizResult<>(result);
    }

    /**
     * 更新短信配置状态
     * @return
     */
    public BizResult updateSmsBalanceNoticeStatus(UpdateNoticeStatusRequest request){
        if(request.getId()==0){
            return new BizResult(0,"参数异常：id不能为空");
        }
        if(request.getStatus()==null){
            return new BizResult(0,"参数异常：状态不能为空");
        }
        SmsBalanceNotice smsBalanceNotice=null;
        if(request.getStatus().equals(-1)){//删除
            smsBalanceNotice=smsBalanceNoticeRepo.delete(request.getId());
        }else if(request.getStatus().equals(0)||request.getStatus().equals(1)){
            smsBalanceNotice=smsBalanceNoticeRepo.updateStatus(request.getId(),request.getStatus());
        }else {
            return new BizResult(0,"参数异常：超出处理栈");
        }
        if(smsBalanceNotice==null){
            return new BizResult(0,"操作失败");
        }
        return  new BizResult();
    }

    /**
     * 获取通知详情
     * @return
     */

    public BizResult<SmsBalanceNoticeDto> getBalanceNotice(IdLongBaseRequest request){
        var smsBalanceNotice=getBalanceNotice(request.getId());
        if(smsBalanceNotice==null){
            return  new BizResult<>(0,"通知配置不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(smsBalanceNotice, SmsBalanceNoticeDto.class));
    }

    /**
     * 获取通知详情
     * @param id
     * @return
     */
    private SmsBalanceNotice getBalanceNotice(long id){
        Criteria criteria=Criteria.where(DBConst.ID).is(id);
        Query query=new Query(criteria);
        var smsBalanceNotice= smsBalanceNoticeRepo.get(query);
        return  smsBalanceNotice;
    }

    /**
     * 更新短信配置
     * @param request
     * @return
     */
    public BizResult updateBalanceNotice(UpdateBalanceNoticeRequest request){
        var entity=ModelConverterUtil.toVo(request,SmsBalanceNotice.class);
        return  updateBalanceNotice(entity);
    }

    /**
     * 更新短信配置
     * @param entity
     * @return
     */
    public BizResult updateBalanceNotice(SmsBalanceNotice entity){
        defaultVal(entity);
        if(entity.getId()>0){//表示已经存在
            var smsBalanceNotice= smsBalanceNoticeRepo.findOneAndUpdate(entity,
                    DBConst.UPDATER_ID,DBConst.UPDATER,DBConst.UPDATE_TIME
                    , "NoticeUserName", "NoticeUserEmail", "NoticeMalls");
            if(smsBalanceNotice==null){
                return new BizResult<>(0,"更新失败");
            }
        }else{
            entity.setStatus(SmsBalanceNoticeStatus.NORMAL);
            smsBalanceNoticeRepo.save(entity);
            if(entity.getId()<=0){
                return new BizResult<>(0,"保存失败");
            }
        }
        return new BizResult();
    }

}
