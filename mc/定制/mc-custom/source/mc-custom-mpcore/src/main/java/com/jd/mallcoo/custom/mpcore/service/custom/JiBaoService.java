package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.jibao.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.jibao.*;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

@Service
public class JiBaoService extends ServiceBase {
    /**
     * 浏览领取积分记录
     */
    @Autowired
    private JBBrowseReceiveRepository jbBrowseReceiveRepository;
    /**
     * 低碳积分领取奖励记录
     */
    @Autowired
    private JBCarbonBonusAwardRecordRepository jbCarbonBonusAwardRecordRepository;
    /**
     * 新能源车完成记录
     */
    @Autowired
    private JBNewEnergyConsumptionRepository jbNewEnergyConsumptionRepository;
    /**
     * 微信步数完成记录
     */
    @Autowired
    private JBUserWeChatStepRepository jbUserWeChatStepRepository;

    /**
     * 领取任务记录
     */
    @Autowired
    private JBTaskGetRepository jbTaskGetRepository;


    public Pager<TaskGetResultResponse> TaskGetResult(TaskGetResultRequest request) {
        var where = createMallIdCriteria(request);
        if (request.getTaskType() != null) {
            where.and("TaskType").is(request.getTaskType());
        }
        if (request.getUserId() != null) {
            where.and("UserId").is(request.getUserId());
        }
        if (request.getBegin() != null && request.getEnd() != null) {
            where.and("Begin").gte(request.getBegin()).lte(request.getEnd());
        }
        return jbTaskGetRepository.getPage(request.getPageModel(), where, TaskGetResultResponse.class);
    }


    public Pager<WeChatStepResultResponse> WeChatStepResult(WeChatStepResultRequest request) {
        var where = createMallIdCriteria(request);
        if(request.getUserId()!=null){
            where.and("UserId").is(request.getUserId());
        }
        if(request.getDate()!=null){
            where.and("Date").is(DateTimeUtil.getLocalDateTimeToStr(request.getDate(),"yyyy-MM-dd"));
        }
        return jbUserWeChatStepRepository.getPage(request.getPageModel(), where, WeChatStepResultResponse.class);
    }

    public Pager<NewEnergyResultResponse> NewEnergyResult(NewEnergyResultRequest request) {
        var where = createMallIdCriteria(request);
        if (request.getUserId() != null) {
            where.and("UserId").is(request.getUserId());
        }

        if (request.getConsumerBegin() != null && request.getConsumerEnd() != null) {
            where.andOperator(Criteria.where("ConsumerTime").ne(null), Criteria.where("ConsumerTime").gt(request.getConsumerBegin()).lt(request.getConsumerEnd()));
        }
        if (!StrUtil.isBlank(request.getConsumerNo())) {
            where.and("ConsumerNo").is(request.getConsumerNo());
        }

        if (!StrUtil.isBlank(request.getCarNo())) {
            where.and("CarNo").is(request.getCarNo());
        }
        if (!StrUtil.isBlank(request.getParkOrderNo())) {
            where.and("ParkOrderNo").is(request.getParkOrderNo());
        }
        if (request.getParkOrderTimeBegin() != null && request.getParkOrderTimeEnd() != null) {
            where.andOperator(Criteria.where("ParkOrderTime").ne(null), Criteria.where("ParkOrderTime").gt(request.getParkOrderTimeBegin()).lt(request.getParkOrderTimeEnd()));
        }
        return jbNewEnergyConsumptionRepository.getPage(request.getPageModel(), where, NewEnergyResultResponse.class);
    }

    public Pager<CarbonBonusAwardResultResponse> CarbonBonusAwardResult(CarbonBonusAwardResultRequest request) {
        var where = createMallIdCriteria(request);
        if(!StrUtil.isBlank(request.getCardNo())) {
            where.and("CardNo").is(request.getCardNo());
        }
        if(request.getUserId()!=null) {
            where.and("UserId").is(request.getUserId());
        }
        if(request.getTaskType()!=null) {
            where.and("TaskType").is(request.getTaskType());
        }
        if(request.getBegin()!=null&&request.getEnd()!=null){
            where.and("CreateTime").gte(request.getBegin()).lte(request.getEnd());
        }
        return jbCarbonBonusAwardRecordRepository.getPage(request.getPageModel(), where, CarbonBonusAwardResultResponse.class);
    }

    public Pager<BrowseReceiveResultResponse> BrowseReceiveResult(BrowseReceiveResultRequest request) {
        var where = createMallIdCriteria(request);
        if(!StrUtil.isBlank(request.getCardNO())){
            where.and("CardNo").is(request.getCardNO());
        }
        if(request.getUserId()!=null){
            where.and("UserId").is(request.getUserId());
        }
        if(request.getBegin()!=null&&request.getEnd()!=null){
            where.and("CreateTime").gte(request.getBegin()).lte(request.getEnd());
        }
        return jbBrowseReceiveRepository.getPage(request.getPageModel(), where, BrowseReceiveResultResponse.class);
    }


}
