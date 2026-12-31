package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.dto.rewardcenter.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter.CouponReward;
import com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter.PointReward;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import com.jd.mallcoo.custom.mp.contract.base.StatusRequest;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

@Service
public class RewardConfigService extends ServiceBase {
    @Resource
    private BaseRepository<RewardConfig> RewardConfigRepository;
    @Resource
    private BaseRepository<CouponChannelConfig> CouponChannelConfigRepository;
    @Resource
    private BaseRepository<RewardRecord> RewardRecordRepository;
    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    public Boolean saveRewardConfig(SaveRewardConfigRequest request) {
        if (request.getConfigId() == 0) {
            request.setConfigId(autoIncrementedRepository.getNextId(request.getMallID(), "RewardConfig", "ConfigId"));
        }
        RewardConfig config = null;
        if (request.getId() > 0) {
            config = RewardConfigRepository.queryOne(createMallIdCriteria(request).and("_id").is(request.getId()));
            if (config == null) {
                throw new BizException(0, "未匹配到数据");
            }
        } else {
            config = new RewardConfig();
        }
        //设置基础配置
        RewardConfig dbconfig = config.CreateEntity();
        dbconfig.setConfigId(request.getConfigId());
        dbconfig.setConfigName(request.getConfigName());
//        dbconfig.setRewardLimitTimes(request.getRewardLimitTimes());
        //积分奖励配置
        dbconfig.setPointReward(ModelConverterUtil.toVo(request.getPointReward(), PointReward.class));
        //券奖励配置
        CouponReward couponReward = new CouponReward();
        if (request.getCouponReward().getHasReward()) {
            List<CouponInfoModel> oldPutInCoupon = new ArrayList<>();
            if (config.getCouponReward().getHasReward() && config.getCouponReward().getCouponInfoModels() != null && !config.getCouponReward().getCouponInfoModels().isEmpty()) {
                oldPutInCoupon = config.getCouponReward().getCouponInfoModels();
            }
            List<CouponInfoModel> newPutInCoupon = ModelConverterUtil.toVos(request.getCouponReward().getCouponInfoModels(), CouponInfoModel.class);
            newPutInCoupon = ChangeCouponInfoV2(oldPutInCoupon, newPutInCoupon, request.getMallID(), request.getConfigId() + "", request.getConfigName(), request.getCouponReward().getPutChannelId());
            couponReward.setCouponInfoModels(newPutInCoupon);
            couponReward.setHasReward(request.getCouponReward().getHasReward());
            couponReward.setGrantChannelId(request.getCouponReward().getGrantChannelId());
            couponReward.setPutChannelId(request.getCouponReward().getPutChannelId());
        }
        dbconfig.setCouponReward(couponReward);

        defaualVal(dbconfig, request);
        RewardConfigRepository.saveEntity(dbconfig);
        return true;

    }

    public Boolean changeStatus(StatusRequest request) {
        var config = RewardConfigRepository.queryOne(createMallIdCriteria(request).and("_id").is(request.getId()));
        if (config == null) {
            throw new BizException(0, "未匹配到数据");
        }
        RewardConfig dbConfig = config.CreateEntity();
        dbConfig.delChange("PointReward", "CouponReward");
        dbConfig.setBizStatus(request.getStatus());
        RewardConfigRepository.saveEntity(dbConfig);
        return true;
    }

    public Pager<SaveRewardConfigData> searchRewardList(SearchRewardRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getConfigName())) {
            contain(where, "ConfigName", request.getConfigName());
        }
        return RewardConfigRepository.getPage(request.getPageModel(), where, SaveRewardConfigData.class);
    }

    public List<SaveRewardConfigData> searchRewardBRList(SearchRewardRequest request) {
        var where = createMallIdCriteria(request).and("BizStatus").is(1);
        if (!StrUtil.isEmpty(request.getConfigName())) {
            contain(where, "ConfigName", request.getConfigName());
        }
        return RewardConfigRepository.query(where, SaveRewardConfigData.class);
    }

    public SaveRewardConfigData searchReward(IdRequest request) {
        var config = RewardConfigRepository.queryOne(createMallIdCriteria(request).and("_id").is(request.getId()));
        if (config == null) {
            throw new BizException(0, "未匹配到数据");
        }
        if (config.getCouponReward().getHasReward()) {
            config.getCouponReward().setCouponInfoModels(RefreshCouponInfo(config.getCouponReward().getCouponInfoModels()));
        }
        return ModelConverterUtil.toVo(config, SaveRewardConfigData.class);
    }


    public Pager<CouponChannelListResponse> CouponChannelList(CouponChannelListRequest request) {
        var where = new Criteria();
        if (!StrUtil.isEmpty(request.getChannelName())) {
            contain(where, "ChannelName", request.getChannelName());
        }
        return CouponChannelConfigRepository.getPage(request.getPageModel(), where, CouponChannelListResponse.class);
    }

    public Boolean SaveCouponChannel(SaveCouponChannelRequest request) {
        CouponChannelConfig channel = new CouponChannelConfig();
        if (request.getId() > 0) {
            channel = CouponChannelConfigRepository.queryOne(Criteria.where("_id").is(request.getId()));
            if (channel == null) {
                throw new BizException(0, "未找到数据");
            }
            channel = channel.CreateEntity();
        } else {
            var count = CouponChannelConfigRepository.count(Criteria.where("ChannelId").is(request.getChannelId()));
            if (count > 0) {
                throw new BizException(0, String.format("已存在%d的渠道", request.getChannelId()));
            }
            channel = CouponChannelConfig.CreateEntity(CouponChannelConfig.class);
        }
        channel.setChannelId(request.getChannelId());
        channel.setChannelName(request.getChannelName());
        channel.setMallIds(request.getMallIds());
        defaualVal(channel);
        CouponChannelConfigRepository.saveEntity(channel);
        return true;
    }

    public List<CouponChannelListResponse> CouponChannelBRList(CouponChannelListRequest request) {
        var where = Criteria.where("MallIds").is(request.getMallID());
        if (!StrUtil.isEmpty(request.getChannelName())) {
            contain(where, "ChannelName", request.getChannelName());
        }
        return CouponChannelConfigRepository.query(where, CouponChannelListResponse.class);
    }

    public Pager<RewardConfigResponse> RewardConfigList(RewardConfigRequest request) {
        var where = createMallIdCriteria(request);
        if (request.getOrderId() != null) {
            where.and("OrderId").is(request.getOrderId());
        }
        if (!StrUtil.isBlank(request.getMobile())) {
            where.and("Mobile").is(request.getMobile());
        }
        if (request.getRewardConfigId() != null) {
            where.and("RewardConfigId").is(request.getRewardConfigId());
        }
        if (request.getRewardType() != null) {
            where.and("RewardType").is(request.getRewardType());
        }
        return RewardRecordRepository.getPage(request.getPageModel(), where, RewardConfigResponse.class);
    }
}
