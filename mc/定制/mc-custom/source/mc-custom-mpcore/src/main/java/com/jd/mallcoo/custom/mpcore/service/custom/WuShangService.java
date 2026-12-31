package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.wushang.*;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomClient;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.ThirdApi;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.MemberCardConfigModel;
import com.jd.mallcoo.custom.mpcore.repository.mongo.wushang.WSActivityCodeRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.wushang.WSCardScheduleConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.wushang.WSMISCouponConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.wushang.WSMISCouponRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.wushang.WSActivityCode;
import com.jd.mallcoo.custom.pojo.mongo.custom.wushang.WSCardScheduleConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.wushang.WSMISCouponConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.wushang.WSActivityCode.CouponConfig;

import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Service
public class WuShangService extends ServiceBase {
    @Autowired
    private WSMISCouponConfigRepository wsmisCouponConfigRepository;

    @Autowired
    private ThirdApi thirdClient;

    @Autowired
    private WSCardScheduleConfigRepository wsCardScheduleConfigRepository;
    @Autowired
    private WSActivityCodeRepository wsActivityCodeRepository;

    @Autowired
    private ClientUser clientUser;
    @Autowired
    private WSMISCouponRecordRepository wsmisCouponRecordRepository;

    public Pager<MisCouponRecordListResponse> misCouponRecordList(MisCouponRecordListRequest request) {
        var where = createMallIdCriteria(request);
        where = contain(where, "RuleNo", request.getRuleNo());
        where = contain(where, "Mobile", request.getMobile());
        if (request.getStatus() != null) {
            where.and("Status").is(request.getStatus());
        }
        return wsmisCouponRecordRepository.getPage(request.getPageModel(), where, MisCouponRecordListResponse.class);
    }

    public Boolean retryMisCoupon(IdRequest request) {
        var entity = wsmisCouponRecordRepository.queryById(request.getId());
        if (entity != null) {
            if (entity.getStatus() != 2) {
                throw new BizException(0, "领取状态错误");
            }
            try {
                var mappingConfig = wsmisCouponConfigRepository
                        .queryOne(Criteria.where("RuleNo").is(entity.getRuleNo()).and("MallID").is(entity.getMallid()));
                var WS_FromOrgIdConfig = customExtConfigClient
                        .GetMallExtentionConfig(new GetMallExtentionConfigRequest("WS_FromOrgId", request.getMallID()));
                String WS_FromOrgId = "102";
                if (WS_FromOrgIdConfig.getCode() == 1) {
                    WS_FromOrgId = WS_FromOrgIdConfig.getData().getConfigValue();
                }
                var vcode = entity.getvCode();
                CouponIssueVTDTO sendRequest = new CouponIssueVTDTO();
                sendRequest.setMemberId(entity.getRefId());
                sendRequest.setOccuredAt(WS_FromOrgId);
                sendRequest.setOccuredTime(LocalDateTime.now());
                sendRequest.setOrgCode(WS_FromOrgId);
                sendRequest.setOwnerActivity("猫酷触发发券");
                sendRequest.setTerminal("猫酷");
                sendRequest.setTransId(entity.getTraceID());
                sendRequest.setLines(new ArrayList<>() {
                    {
                        add(new CouponIssueVTDTO.IssueLine() {
                            {
                                setAmount(mappingConfig.getAmount());
                                setCode(vcode);
                                setCategoryCode(mappingConfig.getMisCouponCode());
                                setCount(1);
                            }
                        });
                    }
                });
                var sendResp = thirdClient.AnyMallCard(new AnyRequest("CouponIssue",
                        new ArrayList<>() {
                            {
                                add(JsonUtil.obj2String(sendRequest));
                            }
                        }, request.getMallID()));
                entity = entity.CreateEntity();
                if (sendResp.getCode() == 1) {
                    entity.setStatus(1);
                    return true;
                } else {
                    entity.setStatus(2);
                    throw new BizException(sendResp.getCode(), sendResp.getMessage());
                }
            } finally {
                defaualVal(entity, request);
                wsmisCouponRecordRepository.saveEntity(entity);
            }
        }
        throw new BizException(0, "未找到数据");
    }

    public Pager<CouponMappingListResponse> couponMappingList(CouponMappingListRequest request) {
        var where = createMallIdCriteria(request);
        if (request.getCouponId() != null) {
            where.and("CouponId").is(request.getCouponId());
        }
        if (!StrUtil.isEmpty(request.getMisCouponId())) {
            where.and("MisCouponId").is(request.getMisCouponId());
        }
        return wsmisCouponConfigRepository.getPage(request.getPageModel(), where, CouponMappingListResponse.class);
    }

    public Boolean saveCouponMapping(SaveCouponMappingRequest request) {
        if (request.getId() == 0) {
            var where = createMallIdCriteria(request);
            where.and("RuleNo").is(request.getRuleNo());
            var count = wsmisCouponConfigRepository.count(where);
            if (count > 0) {
                throw new BizException(0, "您选择的猫酷券模板已经被映射过，请原映射或重新选择猫酷券模板");
            }
        }
        WSMISCouponConfig entity = WSMISCouponConfig.CreateEntity(WSMISCouponConfig.class);
        BeanUtils.copyProperties(request, entity);
        defaualVal(entity, request);
        wsmisCouponConfigRepository.saveEntity(entity);
        return true;
    }

    public Boolean delCouponMapping(IdRequest request) {
        return del(wsmisCouponConfigRepository, new WSMISCouponConfig(), request);
    }

    public List<MISCouponResponse.CouponResponse> getMisCouponCategory(BaseMallIDRequest request) {
        var thirdResp = thirdClient
                .AnyMallCard(new AnyRequest("Coupon_categoryValids", new ArrayList<>(), request.getMallID()));
        if (thirdResp.getCode() == 1) {
            var data = thirdResp.getFormatData(MISCouponResponse.class);
            return data.getData();
        } else {
            throw new BizException(thirdResp.getCode(), thirdResp.getMessage());
        }
    }

    public CardScheduleConfigResponse getcardScheduleConfig(BaseMallIDRequest request) {
        var where = createMallIdCriteria(request);
        var entity = wsCardScheduleConfigRepository.queryOne(where);
        if (entity == null) {
            entity = new WSCardScheduleConfig();
            entity.setScheduleConfigs(new ArrayList<>());
        }
        var cardConfigData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
        if (cardConfigData.getCode() != 1) {
            throw new BizException(cardConfigData.getCode(), cardConfigData.getMessage());
        }
        for (MemberCardConfigModel item : cardConfigData.getData()) {
            var count = entity.getScheduleConfigs().stream().filter(x -> x.getCardId() == item.getId()).count();
            if (count == 0) {
                entity.getScheduleConfigs().add(new WSCardScheduleConfig.ScheduleConfig() {
                    {
                        setCardId(item.getId());
                        setCardName(item.getTitle());
                        setStart(0d);
                        setEnd(0d);
                    }
                });
            }
        }
        return ModelConverterUtil.toVo(entity, CardScheduleConfigResponse.class);
    }

    public Boolean savecardScheduleConfig(SaceCardScheduleConfigRequest request) {
        var entity = ModelConverterUtil.toVo(request, WSCardScheduleConfig.class);
        entity = entity.CreateEntity(true);
        defaualVal(entity, request);
        wsCardScheduleConfigRepository.saveEntity(entity);
        return true;
    }

    public Pager<ActivityCodeListResponse> activityCodeList(ActivityCodeListRequest request) {
        var where = createMallIdCriteria(request);
        where = contain(where, "Crmactcode", request.getCrmactcode());
//        where = contain(where, "CRMActivityName", request.getCrmActivityName());
        return wsActivityCodeRepository.getPage(request.getPageModel(), where, ActivityCodeListResponse.class);
    }

    public Boolean saveActivityCode(SaveActivityCodeRequest request) {
        var where = createMallIdCriteria(request);
        where.and("Type").is(request.getType());
        if (request.getType() <= 2) {
            where.and("MpActivityId").is(request.getMpActivityId());
        } else {
            where = timeconflict(where, "Begin", "End", request.getBegin(), request.getEnd());
        }
        if(request.getId()!=0){
            where.and(DBConsts.ID).ne(request.getId());
        }
        var count = wsActivityCodeRepository.count(where);
        if (count > 0) {
            throw new BizException(0, request.getType() == 3 ? "车场时间冲突" : (request.getType() == 1 ? "团购" : "积分换礼") + request.getMpActivityName() + "配置重复");
        }
        WSActivityCode entity = WSActivityCode.CreateEntity(WSActivityCode.class);
        BeanUtils.copyProperties(request, entity);
        if(request.getCouponConfig()!=null&&!request.getCouponConfig().isEmpty()){
            entity.setCouponConfig(new ArrayList<>());
            for(var reqconfig :request.getCouponConfig()){
                CouponConfig c=new CouponConfig();
                BeanUtils.copyProperties(reqconfig,c);
                entity.getCouponConfig().add(c);
            }
        }
        defaualVal(entity, request);
        entity.setStatus(1);
        wsActivityCodeRepository.saveEntity(entity);
        return true;
    }

    public Boolean upActivityCodeStatus(StatusRequest request) {
        var entity = wsActivityCodeRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到数据");
        }
        entity = entity.CreateEntity();
        entity.setStatus(request.getStatus());
        return true;
    }

    public Boolean delActivityCode(IdRequest request) {
        return del(wsActivityCodeRepository, new WSActivityCode(), request);
    }

    public ActinfoResponse getActinfo(BaseMallIDRequest request) {
        var response = thirdClient.AnyMallCard(new AnyRequest() {
            {
                setMallID(request.getMallID());
                setArgs(new ArrayList<>());
                setMethod("getActinfo");
            }
        });
        if (response.getCode() == 1) {
            return response.getFormatData(ActinfoResponse.class);
        } else {
            throw new BizException(response.getCode(), response.getMessage());
        }

    }
}
