package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.zhgjt.AddFuelConsumptionRecordRequest;
import com.jd.mallcoo.custom.contract.request.zhgjt.AddRechargeRecordRequest;
import com.jd.mallcoo.custom.contract.response.zhgjt.IdentityDisplayItemResponse;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.repository.mongo.zhgjt.FuelConsumptionRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.zhgjt.RechargeRecordRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhgjt.FuelConsumptionRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhgjt.IdentityDisplayConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhgjt.RechargeRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.http.HttpEntity;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.stereotype.Service;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.client.RestTemplate;

import java.util.*;

/**
 * 中航油服务类
 * @author liuxiaoqing45
 * @date 2026-03-19
 */
@Service
public class ZHGJTService extends ServiceBase {

    private static final Logger logger = LoggerFactory.getLogger(ZHGJTService.class);

    @Autowired
    private FuelConsumptionRecordRepository fuelConsumptionRecordRepository;
    
    @Autowired
    private RechargeRecordRepository rechargeRecordRepository;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private MongoTemplate mongoTemplate;

    @Value("${useridentity.service.url}")
    private String userIdentityServiceUrl;

    private final RestTemplate restTemplate = new RestTemplate();
    private final ObjectMapper objectMapper = new ObjectMapper();

    /**
     * 新增消费记录
     */
    public BizResult addFuelConsumptionRecord(@RequestBody AddFuelConsumptionRecordRequest request) {
        // 创建消费记录
        FuelConsumptionRecord record = ModelConverterUtil.toVo(request,FuelConsumptionRecord.class);

        defaultVal(record);
        record.setMallid(request.getMallID());
        try {
            var cardRes=clientUser.getMallCard(new GetMallCardRequest(){
                {
                    setMallID(request.getMallID());
                    setMobile(request.getUserMobile());
                }
            });
            if(cardRes.getCode()==1&&cardRes.getData()!=null){
                record.setUserId(cardRes.getData().getUID());
                record.setCardNo(cardRes.getData().getCardNo());
            }
        }catch (Exception ex){

        }
        fuelConsumptionRecordRepository.saveEntity(record);
        
        return new BizResult();
    }

    /**
     * 新增充值记录
     */
    public BizResult addRechargeRecord(@RequestBody AddRechargeRecordRequest request) {
        // 创建充值记录
        RechargeRecord record = ModelConverterUtil.toVo(request,RechargeRecord.class);
        record.setMallid(request.getMallID());
        defaultVal(record);
        try {
            var cardRes=clientUser.getMallCard(new GetMallCardRequest(){
                {
                    setMallID(request.getMallID());
                    setMobile(request.getUserMobile());
                }
            });
            if(cardRes.getCode()==1&&cardRes.getData()!=null){
                record.setUserId(cardRes.getData().getUID());
                record.setCardNo(cardRes.getData().getCardNo());
            }
        }catch (Exception ex){

        }
        rechargeRecordRepository.saveEntity(record);

        return new BizResult();
    }

    // ========== 身份展示 C端 ==========

    /**
     * 获取用户需要展示的身份列表
     *
     * @param request 包含 mallID 和 userId
     * @return 按展示权重排序的身份展示列表
     */
    public List<IdentityDisplayItemResponse> getDisplayList(BaseUserIdRequest request) {
        Long mallId = request.getMallID();
        Long userId = request.getUserId();
        if (mallId == null || mallId <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }
        if (userId == null || userId <= 0) {
            throw new BizException(0, "用户未登录");
        }

        List<IdentityDisplayConfig> configs = mongoTemplate.find(
                new Query(Criteria.where("MallID").is(mallId)
                        .and("IsDel").ne(true)
                        .and("IsDisplay").is(true))
                        .with(Sort.by(Sort.Direction.DESC, "DisplayWeight")),
                IdentityDisplayConfig.class);

        if (configs.isEmpty()) {
            return Collections.emptyList();
        }

        List<IdentityDisplayItemResponse> result = new ArrayList<>();
        for (IdentityDisplayConfig config : configs) {
            boolean hasIdentity = checkUserHasIdentity(mallId, userId, config.getIdentityTypeCode());
            if (hasIdentity) {
                IdentityDisplayItemResponse item = new IdentityDisplayItemResponse();
                item.setIdentityTypeCode(config.getIdentityTypeCode());
                item.setDisplayText(config.getIdentityTypeName());
                item.setJumpLink(config.getJumpLink());
                item.setJumpSysId(config.getJumpSysId());
                item.setIconUrl(config.getIcon());
                item.setDisplayWeight(config.getDisplayWeight());
                result.add(item);
            }
        }

        return result;
    }

    /**
     * 检查用户是否拥有指定类型的有效身份
     */
    @SuppressWarnings("unchecked")
    private boolean checkUserHasIdentity(Long mallId, Long userId, String identityTypeCode) {
        try {
            String url = userIdentityServiceUrl + "/api/v1/identity/query/effective/by-user";
            HttpHeaders headers = new HttpHeaders();
            headers.setContentType(MediaType.APPLICATION_JSON);

            Map<String, Object> requestBody = new HashMap<>();
            requestBody.put("mallId", mallId);
            requestBody.put("userId", userId);
            requestBody.put("identityTypeCode", identityTypeCode);

            HttpEntity<Map<String, Object>> entity = new HttpEntity<>(requestBody, headers);
            String response = restTemplate.postForObject(url, entity, String.class);
            logger.info("查询用户有效身份: mallId={}, userId={}, code={}, response={}",
                    mallId, userId, identityTypeCode, response);

            if (response == null || response.isEmpty()) {
                return false;
            }

            Map<String, Object> root = objectMapper.readValue(response, Map.class);
            Map<String, Object> d = (Map<String, Object>) root.get("d");
            if (d == null) {
                return false;
            }
            Integer bizCode = (Integer) d.get("bizCode");
            if (bizCode == null || bizCode != 1) {
                return false;
            }
            List<?> dataList = (List<?>) d.get("data");
            return dataList != null && !dataList.isEmpty();
        } catch (Exception e) {
            logger.error("查询用户有效身份异常: mallId={}, userId={}, code={}, error={}",
                    mallId, userId, identityTypeCode, e.getMessage(), e);
        }
        return false;
    }
}