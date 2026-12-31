package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.jm.*;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomClient;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.AddMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.Mall2Client;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.UpdateCategoryStatusRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.BonusAction3rd;
import com.jd.mallcoo.custom.mpcore.repository.mongo.jm.JMBonusConvertRecordRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.jm.JMBounActionMappingRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.jm.JMConvertDateConfigRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.jm.JMBounActionMapping;
import com.jd.mallcoo.custom.pojo.mongo.custom.jm.JMCategoryMapping;
import com.jd.mallcoo.custom.pojo.mongo.custom.jm.JMConvertDateConfig;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.ui.context.Theme;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Objects;

@Service
public class JinMaoService extends ServiceBase {
    @Autowired
    private JMBonusConvertRecordRepository jmBonusConvertRecordRepository;
    @Autowired
    private JMConvertDateConfigRepository jmConvertDateConfigRepository;
    @Autowired
    private JMBounActionMappingRepository jmBounActionMappingRepository;
    @Autowired
    private CustomClient customClient;
    @Resource
    private Mall2Client mall2Client;
    @Resource(name = "JMCategoryMappingRepository")
    private BaseRepository<JMCategoryMapping> jmCategoryMappingRepository;

    public ActivationTimeResponse getActivationTime(BaseMallIDRequest request) {
        var entity = jmConvertDateConfigRepository.queryOneByMallId(request.getMallID());
        if (entity == null) {
            return null;
        }
        ActivationTimeResponse result = new ActivationTimeResponse();
        BeanUtils.copyProperties(entity, result);
        return result;
    }

    public Boolean saveActivationTime(SaveActivationTimeRequest request) {
        JMConvertDateConfig entity = JMConvertDateConfig.CreateEntity(JMConvertDateConfig.class);
        BeanUtils.copyProperties(request, entity);
        defaualVal(entity, request);
        jmConvertDateConfigRepository.saveEntity(entity);
        return true;
    }

    public Pager<BonusConvertRecordResponse> bonusConvertRecord(BonusConvertRecordRequest request) {
        Criteria where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getMobile())) {
            where = contain(where, "Mobile", request.getMobile());
        }
        if (!StrUtil.isEmpty(request.getCardNo())) {
            where = contain(where, "CardNo", request.getCardNo());
        }
        if (request.getResult() != null) {
            where.and("OperateResult").is(request.getResult());
        }
        if (request.getBegin() != null && request.getEnd() != null) {
            where.andOperator(Criteria.where("CreateTime").gte(request.getBegin()).lt(request.getEnd()));
        }
        return jmBonusConvertRecordRepository.getPage(request.getPageModel(), where, BonusConvertRecordResponse.class);
    }

    public Pager<JmBounActionMappingListResponse> jmBounActionMappingList(JmBounActionMappingListRequest request) {
        var where = createMallIdCriteria(request);
        if (request.getMallcooActionKey() != null) {
            where.and("MallcooActionKey").is(request.getMallcooActionKey());
        }
        if (request.getAccountId() != null) {
            where.and("AccountId").is(request.getAccountId());
        }
        if (request.getTaskId() != null) {
            where.and("TaskId").is(request.getTaskId());
        }
        return jmBounActionMappingRepository.getPage(request.getPageModel(), where, JmBounActionMappingListResponse.class);
    }

    public Boolean saveBounActionMapping(SaveBounActionMappingRequest request) {
        var entity = jmBounActionMappingRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到配置");
        }
        var curruser = getCurrUser();
        var changeConfigRes = customClient.AddMallExtentionConfig(new AddMallExtentionConfigRequest() {{
            setMallID(request.getMallID());
            setConfigKey("积分动作映射_" + entity.getTrdCodeId() + entity.getChangeMethod() + (entity.getTrdchannelId() == null ? "" : entity.getTrdchannelId()));
            setConfigValue(String.format("%d|%d", request.getTaskId(), request.getAccountId()));
            setOpetorID(curruser.getId());
            setOpertor(curruser.getName());
            setDescription(String.format("猫酷积分动作%s(%s)映射腾讯大会员任务类型与积分账户", entity.getMallcooActionName(), entity.getChangeMethod() == 1 ? "增加" : "减少"));
        }});
        if (changeConfigRes.getCode() == 1) {
            JMBounActionMapping dbentity = entity.CreateEntity();
            JMBounActionMapping tempentity = new JMBounActionMapping();
            BeanUtils.copyProperties(entity, tempentity);
            tempentity.setLogs(null);

            dbentity.setLogs(entity.getLogs());
            dbentity.setTaskId(request.getTaskId());
            dbentity.setAccountId(request.getAccountId());
            var tempentity2 = new JMBounActionMapping();
            BeanUtils.copyProperties(dbentity, tempentity2);
            tempentity2.setLogs(null);
            String history = JsonUtil.obj2String(tempentity);
            String curr = JsonUtil.obj2String(tempentity2);
            var log = new JMBounActionMapping.JMBounActionMappingLog() {{
                setHistory(history);
                setCurr(curr);
                setLog(new OperateLog(curruser.getId(), curruser.getName(), LocalDateTime.now(), ""));
            }};
            dbentity.getLogs().add(log);
            defaualVal(dbentity, request);
            jmBounActionMappingRepository.saveEntity(dbentity);
            return true;
        } else {
            throw new BizException(changeConfigRes.getCode(), changeConfigRes.getMessage());
        }
    }

    public Boolean addBounActionMapping(AddBounActionMappingRequest request) {
        var where = createMallIdCriteria(request);
        where.and("MallcooActionKey").is(request.getMallcooActionKey())
                .and("ChangeMethod").is(request.getChangeMethod())
                .and("ChannelId").is(request.getChannelId());
        var count = jmBounActionMappingRepository.count(where);
        if (count > 0) {
            throw new BizException(0, String.format("已存在%s的%s积分", request.getMallcooActionName(), request.getChangeMethod() == 1 ? "加积分" : "减积分"));
        }
        JMBounActionMapping entity = JMBounActionMapping.CreateEntity(JMBounActionMapping.class);
        var map = BonusAction3rd.getByBonusAction(request.getMallcooActionKey());
        var mapChannel = BonusAction3rd.getChannel(request.getChannelId());
        if (mapChannel != null) {
            entity.setTrdchannelId(mapChannel.getCode());
            entity.setTrdchannelEnName(mapChannel.getEn_code());
            entity.setTrdChannelDescription(mapChannel.getDescription());
        }
        entity.setTrdCodeId(map.getCode());
        entity.setTrdEnName(map.getEn_code());
        entity.setTrdDescription(map.getDescription());
        entity.setMallcooActionName(request.getMallcooActionName());
        entity.setMallcooActionKey(request.getMallcooActionKey());
        entity.setChangeMethod(request.getChangeMethod());
        entity.setChannelId(request.getChannelId());
        entity.setChannelName(request.getChannelName());
        defaualVal(entity, request);
        jmBounActionMappingRepository.saveEntity(entity);
        return true;
    }


    public com.jd.mallcoo.contract.Pager<CtegoryMappingListResponse> ctegoryMappingList(CtegoryMappingListRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getName())) {
            where = contain(where, "CategoryName", request.getName());
        }
        return jmCategoryMappingRepository.getPage(request.getPageModel(), where, CtegoryMappingListResponse.class);
    }

    public Boolean changeCtegoryMapping(ChangeCtegoryMappingRequest request) {
        if (!StrUtil.isEmpty(request.getCategoryParentId())) {
            var parentMap = jmCategoryMappingRepository.queryOne(createMallIdCriteria(request).and("CategoryId").is(request.getCategoryParentId()));
            if (parentMap == null) {
                throw new BizException(0, "父级业态不存在");
            }
        }
        var map = jmCategoryMappingRepository.queryOne(createMallIdCriteria(request).and("_id").is(request.getId()));
        if (map == null) {
            throw new BizException(0, "未找到映射的业态");
        }
        map = map.CreateEntity();
        map.setCategoryParentId(request.getCategoryParentId());
        map.setCategoryName(request.getCategoryName());
        map.setCategoryId(request.getCategoryId());
        jmCategoryMappingRepository.saveEntity(map);
        return true;
    }

    public Boolean delJMCategoryMap(IdRequest request) {
        var map = jmCategoryMappingRepository.queryById(request.getId());
        if (map != null) {
//            if (map.getMallCooCategoryHashMap() != null && !map.getMallCooCategoryHashMap().isEmpty()) {
//                for (Long mallid : map.getMallCooCategoryHashMap().keySet()) {
//                    mall2Client.updateCategoryStatus(new UpdateCategoryStatusRequest() {{
//                        setMallId(mallid);
//                        setId(map.getMallCooCategoryHashMap().get(mallid).getId().intValue());
//                        setStatus(-1);
//                        setUpdator("接口删除");
//                        setUpdatorId(10000L);
//                    }});
//                }
//            }
            return jmCategoryMappingRepository.delById(request.getId());
        }
        throw new BizException(0, "映射不存在");
    }
}