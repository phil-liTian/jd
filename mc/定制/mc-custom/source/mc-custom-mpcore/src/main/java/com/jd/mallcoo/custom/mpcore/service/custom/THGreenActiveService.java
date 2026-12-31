package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.StatusRequest;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.*;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.THGreenActive;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactive.CheckPointStep;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactiveaction.THCheckPointRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactiveaction.THGreenActiveReward;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;

@Service
public class THGreenActiveService extends ServiceBase {
    @Resource
    private BaseRepository<THGreenActive> THGreenActiveRepository;
    @Resource
    private BaseRepository<THGreenActiveReward> THGreenActiveRewardRepository;
    @Resource
    private BaseRepository<THCheckPointRecord> THCheckPointRecordRepository;


    public Boolean saveTHGreenActive(SaveTHGreenActiveRequest request) {
        THGreenActive active = null;
        if (request.getId() > 0) {
            active = THGreenActiveRepository.queryOne(createMallIdCriteria(request).and("_id").is(request.getId()));
            if (active == null) {
                throw new BizException(0, "未找到活动信息");
            }
        }
        active = ModelConverterUtil.toVo(request, THGreenActive.class);
        active = active.CreateEntity(true);
        defaualVal(active, request);
        for (CheckPointStep checkPointStep : active.getCheckPointConfig().getCheckPointSteps()) {
            if (checkPointStep.getStepId() == null || checkPointStep.getStepId() == 0) {
                checkPointStep.setStepId(autoIncrementedRepository.getNextId(request.getMallID(), "THGreenActive.CheckPointStep", "ConfigId"));
            }
        }
        THGreenActiveRepository.saveEntity(active);
        return true;
    }

    public Pager<THGreenActiveDto> searchTHGreenActiveList(SearchTHGreenActiveRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getName())) {
            contain(where, "Name", request.getName());
        }
        return THGreenActiveRepository.getPage(request.getPageModel(), where, THGreenActiveDto.class);
    }

    public THGreenActiveDto searchTHGreenActive(IdRequest request) {
        var where = createMallIdCriteria(request).and("_id").is(request.getId());
        var active = THGreenActiveRepository.queryOne(where);
        if (active == null) {
            throw new BizException(0, "未找到活动信息");
        }
        return ModelConverterUtil.toVo(active, THGreenActiveDto.class);
    }

    public Boolean changeStatus(StatusRequest request) {
        var where = createMallIdCriteria(request).and("_id").is(request.getId());
        var active = THGreenActiveRepository.queryOne(where);
        if (active == null) {
            throw new BizException(0, "未找到活动信息");
        }
        if (request.getStatus() == 1) {
            where = createMallIdCriteria(request).and("BizStatus").is(1).and("_id").ne(request.getId());
            where = timeconflict(where, "Begin", "End", active.getBegin(), active.getEnd());
            if (THGreenActiveRepository.count(where) > 0) {
                throw new BizException(0, "同一时间段内不能启动多个活动");
            }
        }
        active = active.CreateEntity();
        active.setBizStatus(request.getStatus());
        THGreenActiveRepository.saveEntity(active);
        return true;
    }


    public Pager<GreenActiveRewardlistResponse> GreenActiveRewardlist(GreenActiveRewardlistRequest request) {
        var where = createMallIdCriteria(request).and("ActiveId").is(request.getActiveId());
        where.orOperator(Criteria.where("RewardType").is(2), Criteria.where("RewardType").is(1).and("Bonus").gt(0D));
        if (request.getRewardType() != null && request.getRewardType() > 0) {
            where.and("RewardType").is(request.getRewardType());
        }
        if (request.getTaskType() != null && request.getTaskType() > 0) {
            where.and("TaskType").is(request.getTaskType());
        }
        if (!StrUtil.isBlank(request.getMobile())) {
            where.and("Mobile").is(request.getMobile());
        }
        return THGreenActiveRewardRepository.getPage(request.getPageModel(), where, GreenActiveRewardlistResponse.class);
    }
    public Pager<GreenCheckPointRecordResponse> GreenCheckPointRecordlist(GreenCheckPointRecordRequest request) {
        var where = createMallIdCriteria(request);
        if(request.getActiveId()!=null&&request.getActiveId()>0){
            where.and("ActiveId").is(request.getActiveId());
        }
        if(request.getUserId()!=null&&request.getUserId()>0){
            where.and("UserId").is(request.getUserId());
        }
        if(!StrUtil.isBlank(request.getPointId())){
            where.and("PointId").is(request.getPointId());
        }
        if (!StrUtil.isBlank(request.getMobile())) {
            where.and("Mobile").is(request.getMobile());
        }
        return THCheckPointRecordRepository.getPage(request.getPageModel(), where, GreenCheckPointRecordResponse.class);
    }
}
