package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.date.DateTime;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.zhgjt.FuelConsumptionRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhgjt.FuelConsumptionRecordExportDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhgjt.RechargeRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhgjt.RechargeRecordExportDto;
import com.jd.mallcoo.custom.mp.contract.request.zhgjt.FuelConsumptionRecordPageListRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhgjt.GetIdentityDisplayConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhgjt.RechargeRecordPageListRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhgjt.SaveIdentityDisplayConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.zhgjt.IdentityDisplayConfigItemDto;
import com.jd.mallcoo.custom.mp.contract.response.zhgjt.IdentityDisplayConfigListResponse;
import com.jd.mallcoo.custom.mpcore.client.mpMallClient.MpServiceClient;
import com.jd.mallcoo.custom.mpcore.client.useridentity.dto.AvailableIdentityTypeDTO;
import com.jd.mallcoo.custom.mpcore.repository.mongo.zhgjt.FuelConsumptionRecordRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.zhgjt.RechargeRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhgjt.IdentityDisplayConfig;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mall.contract.service.UpdateExportRequest;
import com.jd.mallcoo.mall.contract.service.dto.ExportSimDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.http.HttpEntity;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.stereotype.Service;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.client.RestTemplate;

import java.time.LocalDateTime;
import java.util.*;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * 中航油服务类
 * @author liuxiaoqing45
 * @date 2026-03-20
 */
@Service
public class ZHGJTService extends ServiceBase {

    private static final Logger logger = LoggerFactory.getLogger(ZHGJTService.class);

    @Autowired
    private FuelConsumptionRecordRepository fuelConsumptionRecordRepository;
    
    @Autowired
    private RechargeRecordRepository rechargeRecordRepository;
    
    @Autowired
    private AsyncService asyncService;
    
    @Autowired
    private CommonUploadUtil commonUploadUtil;
    
    @Autowired
    private MpServiceClient mpServiceClient;

    @Autowired
    private MongoTemplate mongoTemplate;

    @Value("${upload.service.url}")
    private String uploadServiceUrl;

    @Value("${useridentity.service.url}")
    private String userIdentityServiceUrl;

    private final RestTemplate restTemplate = new RestTemplate();
    private final ObjectMapper objectMapper = new ObjectMapper();
    
    private Integer exportType = 20134; // 消费记录导出类型
    private Integer rechargeExportType = 20135; // 充值记录导出类型

    /**
     * 分页获取消费记录数据
     * @param request 分页查询请求
     * @return 分页查询结果
     */
    public BizResult<Pager<FuelConsumptionRecordDto>> getFuelConsumptionRecordPageList(@RequestBody FuelConsumptionRecordPageListRequest request) {
        // 构建查询条件
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        
        // 根据加油站站点筛选
        if (StringUtils.isNotEmpty(request.getGasStation())) {
            Pattern pattern = Pattern.compile("^.*" + request.getGasStation() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("GasStation").regex(pattern);
        }
        
        // 根据油品筛选
        if (StringUtils.isNotEmpty(request.getOilType())) {
            Pattern pattern = Pattern.compile("^.*" + request.getOilType() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("OilType").regex(pattern);
        }
        
        // 根据手机号筛选
        if (StringUtils.isNotEmpty(request.getUserMobile())) {
            Pattern pattern = Pattern.compile("^.*" + request.getUserMobile() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("UserMobile").regex(pattern);
        }
        if (request.getTimeStart() != null&&request.getTimeEnd() != null) {
            criteria=criteria.and("RefuelOrderTime").gte(request.getTimeStart()).lt(request.getTimeEnd());
        }else if(request.getTimeStart() != null){
            criteria=criteria.and("RefuelOrderTime").gte(request.getTimeStart());
        }else if(request.getTimeEnd() != null){
            criteria=criteria.and("RefuelOrderTime").lt(request.getTimeEnd());
        }
        // 执行分页查询
        var result = fuelConsumptionRecordRepository.getPage(
            request.getPageIndex(), 
            request.getPageSize(),
            criteria, 
            FuelConsumptionRecordDto.class, 
            DBConsts.ID
        );
        
        return new BizResult<>(result);
    }

    /**
     * 分页获取充值记录数据
     * @param request 分页查询请求
     * @return 分页查询结果
     */
    public BizResult<Pager<RechargeRecordDto>> getRechargeRecordPageList(@RequestBody RechargeRecordPageListRequest request) {
        // 构建查询条件
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        
        // 根据手机号筛选
        if (StringUtils.isNotEmpty(request.getUserMobile())) {
            Pattern pattern = Pattern.compile("^.*" + request.getUserMobile() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("UserMobile").regex(pattern);
        }

        if (request.getTimeStart() != null&&request.getTimeEnd() != null) {
            criteria=criteria.and("RechargeDate").gte(request.getTimeStart()).lt(request.getTimeEnd());
        }else if(request.getTimeStart() != null){
            criteria=criteria.and("RechargeDate").gte(request.getTimeStart());
        }else if(request.getTimeEnd() != null){
            criteria=criteria.and("RechargeDate").lt(request.getTimeEnd());
        }
        // 执行分页查询
        var result = rechargeRecordRepository.getPage(
            request.getPageIndex(),
            request.getPageSize(),
            criteria,
            RechargeRecordDto.class,
            DBConsts.ID
        );
        
        return new BizResult<>(result);
    }

    /**
     * 导出消费记录
     * @param request 导出请求
     * @return 导出结果
     */
    public BizResult exportFuelConsumptionRecord(FuelConsumptionRecordPageListRequest request) {
        //region 创建导出任务
        //GetExportRequest getExportRequest = new GetExportRequest();
        //getExportRequest.setExportType(exportType);
        //ResultVO<BizResult<ExportDTO>> export = mpServiceClient.getExport(getExportRequest);
        long downloadId = 0;
        //if (export.code == 1 && export.data.bizCode == 1 && export.data.getData() != null) {
        //    downloadId = export.data.getData().getId();
        //} else {
        //
        //}
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(exportType);
        addExportRequest.setFilterExp(JsonUtil.obj2String(new HashMap<String, Object>() {{
            put("GasStation", request.getGasStation());
            put("OilType", request.getOilType());
            put("UserMobile", request.getUserMobile());
            put("MallID", request.getMallID());
            put("TimeStart", request.getTimeStart());
            put("TimeEnd", request.getTimeEnd());
        }}));
        addExportRequest.setGroupID(0L);
        ResultVO<BizResult<ExportSimDTO>> bizResultResultVO = mpServiceClient.addExport(addExportRequest);
        if (bizResultResultVO.code == 0 || bizResultResultVO.data.bizCode == 0 || bizResultResultVO.data.getData() == null) {
            throw new BizException(0, bizResultResultVO.data.getMsg());
        }
        downloadId = bizResultResultVO.data.getData().getId();
        if (downloadId == 0) {
            throw new BizException(0, bizResultResultVO.data.getData().getMsg());
        }
        long finalDownloadId = downloadId;
        //endregion

        //region 异步执行导出
        asyncService.asyncDo(() -> {
            try {
                // 构建查询条件
                Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());

                // 根据加油站站点筛选
                if (StringUtils.isNotEmpty(request.getGasStation())) {
                    Pattern pattern = Pattern.compile("^.*" + request.getGasStation() + ".*$", Pattern.CASE_INSENSITIVE);
                    criteria = criteria.and("GasStation").regex(pattern);
                }

                // 根据油品筛选
                if (StringUtils.isNotEmpty(request.getOilType())) {
                    Pattern pattern = Pattern.compile("^.*" + request.getOilType() + ".*$", Pattern.CASE_INSENSITIVE);
                    criteria = criteria.and("OilType").regex(pattern);
                }

                // 根据手机号筛选
                if (StringUtils.isNotEmpty(request.getUserMobile())) {
                    Pattern pattern = Pattern.compile("^.*" + request.getUserMobile() + ".*$", Pattern.CASE_INSENSITIVE);
                    criteria = criteria.and("UserMobile").regex(pattern);
                }
                if (request.getTimeStart() != null&&request.getTimeEnd() != null) {
                    criteria=criteria.and("RefuelOrderTime").gte(request.getTimeStart()).lt(request.getTimeEnd());
                }else if(request.getTimeStart() != null){
                    criteria=criteria.and("RefuelOrderTime").gte(request.getTimeStart());
                }else if(request.getTimeEnd() != null){
                    criteria=criteria.and("RefuelOrderTime").lt(request.getTimeEnd());
                }
                Query query=new Query(criteria);
                query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
                // 查询数据
                var data = fuelConsumptionRecordRepository.query(query);
                
                // 设置导出字段 - 仅包含用户要求的11个字段
                List<String> exportField = new ArrayList<String>() {{
                    add("refuelOrderNo");
                    add("oilType");
                    add("oilUnitPrice");
                    add("gunNo");
                    add("liter");
                    add("refuelOrderTime");
                    add("userMobile");
                    add("userName");
                    add("refuelAmount");
                    add("actualPayment");
                    add("gasStation");
                    add("userId");
                    add("cardNo");
                }};
                
                // 执行导出
                commonUploadUtil.exportExcel(
                    ModelConverterUtil.toVos(data, FuelConsumptionRecordExportDto.class),
                    finalDownloadId,
                    exportField,
                    "消费记录导出" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx",
                    FuelConsumptionRecordExportDto.class
                );
            } catch (Exception ex) {
                UpdateExportRequest updateExportRequest = new UpdateExportRequest();
                updateExportRequest.setId(finalDownloadId);
                updateExportRequest.setStatus(4);
                updateExportRequest.setDesc("导出失败：" + ex.getMessage());
                mpServiceClient.updateExport(updateExportRequest);
            }
        });
        //endregion
        
        return new BizResult();
    }

    /**
     * 导出充值记录
     * @param request 导出请求
     * @return 导出结果
     */
    public BizResult exportRechargeRecord(RechargeRecordPageListRequest request) {
        //region 创建导出任务
        //GetExportRequest getExportRequest = new GetExportRequest();
        //getExportRequest.setExportType(rechargeExportType);
        //ResultVO<BizResult<ExportDTO>> export = mpServiceClient.getExport(getExportRequest);
        long downloadId = 0;
        //if (export.code == 1 && export.data.bizCode == 1 && export.data.getData() != null) {
        //    downloadId = export.data.getData().getId();
        //} else {
            AddExportRequest addExportRequest = new AddExportRequest();
            addExportRequest.setUserID(getCurrUser().getId());
            addExportRequest.setUserName(getCurrUser().getName());
            addExportRequest.setMallID(request.getMallID());
            addExportRequest.setExportType(rechargeExportType);
            addExportRequest.setFilterExp(JsonUtil.obj2String(new HashMap<String, Object>() {{
                put("UserMobile", request.getUserMobile());
                put("TimeStart", request.getTimeStart());
                put("TimeEnd", request.getTimeEnd());
                put("MallID", request.getMallID());
            }}));
            addExportRequest.setGroupID(0L);
            ResultVO<BizResult<ExportSimDTO>> bizResultResultVO = mpServiceClient.addExport(addExportRequest);
            if (bizResultResultVO.code == 0 || bizResultResultVO.data.bizCode == 0 || bizResultResultVO.data.getData() == null) {
                throw new BizException(0, bizResultResultVO.data.getMsg());
            }
            downloadId = bizResultResultVO.data.getData().getId();
            if (downloadId == 0) {
                throw new BizException(0, bizResultResultVO.data.getMsg());
            }
        //}
        long finalDownloadId = downloadId;
        //endregion

        //region 异步执行导出
        asyncService.asyncDo(() -> {
            try {
                // 构建查询条件
                Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());

                // 根据手机号筛选
                if (StringUtils.isNotEmpty(request.getUserMobile())) {
                    Pattern pattern = Pattern.compile("^.*" + request.getUserMobile() + ".*$", Pattern.CASE_INSENSITIVE);
                    criteria = criteria.and("UserMobile").regex(pattern);
                }

                if (request.getTimeStart() != null&&request.getTimeEnd() != null) {
                    criteria=criteria.and("RechargeDate").gte(request.getTimeStart()).lt(request.getTimeEnd());
                }else if(request.getTimeStart() != null){
                    criteria=criteria.and("RechargeDate").gte(request.getTimeStart());
                }else if(request.getTimeEnd() != null){
                    criteria=criteria.and("RechargeDate").lt(request.getTimeEnd());
                }
                Query query=new Query(criteria);
                query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
                // 查询数据
                var data = rechargeRecordRepository.query(query);
                
                // 设置导出字段 - 仅包含用户要求的6个字段
                List<String> exportField = new ArrayList<String>() {{
                    add("rechargeOrderNo");
                    add("rechargeDate");
                    add("rechargeAmount");
                    add("actualAmount");
                    add("userName");
                    add("userMobile");
                    add("userId");
                    add("cardNo");
                }};
                
                // 执行导出
                commonUploadUtil.exportExcel(
                    ModelConverterUtil.toVos(data, RechargeRecordExportDto.class),
                    finalDownloadId,
                    exportField,
                    "充值记录导出" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx",
                    RechargeRecordExportDto.class
                );
            } catch (Exception ex) {
                UpdateExportRequest updateExportRequest = new UpdateExportRequest();
                updateExportRequest.setId(finalDownloadId);
                updateExportRequest.setStatus(4);
                updateExportRequest.setDesc("导出失败：" + ex.getMessage());
                mpServiceClient.updateExport(updateExportRequest);
            }
        });
        //endregion
        
        return new BizResult();
    }

    // ========== 身份展示配置 后台管理 ==========

    /**
     * 查询身份展示配置列表
     */
    public IdentityDisplayConfigListResponse getConfigList(GetIdentityDisplayConfigRequest request) {
        Long mallId = request.getMallID();
        if (mallId == null || mallId <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }

        List<IdentityDisplayConfig> configs = mongoTemplate.find(
                new Query(Criteria.where("MallID").is(mallId).and("IsDel").ne(true))
                        .with(Sort.by(Sort.Direction.ASC, "DisplayWeight")),
                IdentityDisplayConfig.class);

        List<IdentityDisplayConfigItemDto> list = new ArrayList<>();
        for (IdentityDisplayConfig config : configs) {
            IdentityDisplayConfigItemDto dto = new IdentityDisplayConfigItemDto();
            dto.setId(config.getId());
            dto.setIdentityTypeCode(config.getIdentityTypeCode());
            dto.setIdentityTypeName(config.getIdentityTypeName());
            dto.setIsDisplay(config.getIsDisplay() != null && config.getIsDisplay());
            dto.setJumpLink(config.getJumpLink());
            dto.setJumpSysId(config.getJumpSysId());
            dto.setIcon(config.getIcon());
            dto.setDisplayWeight(config.getDisplayWeight());
            dto.setIsConfigured(true);
            list.add(dto);
        }

        IdentityDisplayConfigListResponse response = new IdentityDisplayConfigListResponse();
        response.setList(list);
        return response;
    }

    /**
     * 保存身份展示配置（批量覆盖）
     */
    public Boolean saveConfig(SaveIdentityDisplayConfigRequest request) {
        Long mallId = request.getMallID();
        if (mallId == null || mallId <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }
        if (request.getConfigList() == null || request.getConfigList().isEmpty()) {
            throw new BizException(0, "配置列表不能为空");
        }

        for (SaveIdentityDisplayConfigRequest.ConfigItem item : request.getConfigList()) {
            if (item.getIsDisplay() != null && item.getIsDisplay()) {
                if (item.getDisplayWeight() == null) {
                    throw new BizException(0, "展示项「" + item.getIdentityTypeName() + "」未设置展示权重");
                }
            }
            if (item.getIdentityTypeCode() == null || item.getIdentityTypeCode().trim().isEmpty()) {
                throw new BizException(0, "身份类型编码不能为空");
            }
            if (item.getIdentityTypeName() == null || item.getIdentityTypeName().trim().isEmpty()) {
                throw new BizException(0, "身份类型名称不能为空");
            }
        }

        List<IdentityDisplayConfig> existingConfigs = mongoTemplate.find(
                new Query(Criteria.where("MallID").is(mallId).and("IsDel").ne(true)),
                IdentityDisplayConfig.class);

        Map<String, IdentityDisplayConfig> existingMap = existingConfigs.stream()
                .collect(Collectors.toMap(IdentityDisplayConfig::getIdentityTypeCode, c -> c, (a, b) -> a));

        LocalDateTime now = LocalDateTime.now();
        for (SaveIdentityDisplayConfigRequest.ConfigItem item : request.getConfigList()) {
            String code = item.getIdentityTypeCode();
            IdentityDisplayConfig existing = existingMap.get(code);

            if (existing != null) {
                Update update = new Update();
                update.set("IdentityTypeName", item.getIdentityTypeName());
                update.set("IsDisplay", item.getIsDisplay());
                update.set("JumpLink", item.getJumpLink());
                update.set("JumpSysId", item.getJumpSysId());
                update.set("Icon", item.getIcon());
                update.set("DisplayWeight", item.getDisplayWeight());
                update.set("ConfigTime", now);
                update.set("UpdateTime", now);
                update.set("UpdatorID", getCurrUser().getId());
                update.set("Updator", getCurrUser().getName());

                mongoTemplate.updateFirst(
                        new Query(Criteria.where("_id").is(existing.getId())),
                        update,
                        IdentityDisplayConfig.class);
            } else {
                IdentityDisplayConfig config = new IdentityDisplayConfig();
                config.setMallid(mallId);
                config.setIdentityTypeCode(code);
                config.setIdentityTypeName(item.getIdentityTypeName());
                config.setIsDisplay(item.getIsDisplay());
                config.setJumpLink(item.getJumpLink());
                config.setJumpSysId(item.getJumpSysId());
                config.setIcon(item.getIcon());
                config.setDisplayWeight(item.getDisplayWeight());
                config.setConfigTime(now);
                defaualVal(config, request);
                mongoTemplate.insert(config);
            }
        }

        return true;
    }

    /**
     * 删除身份展示配置（软删除）
     */
    public Boolean deleteConfig(Long mallId, Long id) {
        if (id == null || id <= 0) {
            throw new BizException(0, "记录ID不能为空");
        }
        mongoTemplate.updateFirst(
                new Query(Criteria.where("_id").is(id).and("MallID").is(mallId)),
                new Update().set("IsDel", true).set("UpdateTime", LocalDateTime.now()),
                IdentityDisplayConfig.class);
        return true;
    }

    /**
     * 查询第三方可用身份类型（返回全部，标记已配置的）
     */
    public List<AvailableIdentityTypeDTO> getAvailableIdentityTypes(GetIdentityDisplayConfigRequest request) {
        Long mallId = request.getMallID();
        if (mallId == null || mallId <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }

        List<AvailableIdentityTypeDTO> availableTypes = fetchAvailableIdentityTypes(mallId);
        if (availableTypes.isEmpty()) {
            return Collections.emptyList();
        }

        List<IdentityDisplayConfig> existingConfigs = mongoTemplate.find(
                new Query(Criteria.where("MallID").is(mallId).and("IsDel").ne(true)),
                IdentityDisplayConfig.class);
        Set<String> existingCodes = existingConfigs.stream()
                .map(IdentityDisplayConfig::getIdentityTypeCode)
                .collect(Collectors.toSet());

        for (AvailableIdentityTypeDTO type : availableTypes) {
            type.setIsConfigured(existingCodes.contains(type.getCode()));
        }

        return availableTypes;
    }

    /**
     * 调用外部身份服务获取可用身份类型
     */
    @SuppressWarnings("unchecked")
    private List<AvailableIdentityTypeDTO> fetchAvailableIdentityTypes(Long mallId) {
        try {
            String url = userIdentityServiceUrl + "/api/v1/identity/types/available";
            HttpHeaders headers = new HttpHeaders();
            headers.setContentType(MediaType.APPLICATION_JSON);

            Map<String, Object> requestBody = new HashMap<>();
            requestBody.put("mallId", mallId);

            HttpEntity<Map<String, Object>> entity = new HttpEntity<>(requestBody, headers);
            String response = restTemplate.postForObject(url, entity, String.class);
            logger.info("调用身份服务获取可用类型: mallId={}, response={}", mallId, response);

            if (response == null || response.isEmpty()) {
                return Collections.emptyList();
            }

            Map<String, Object> root = objectMapper.readValue(response, Map.class);
            Map<String, Object> d = (Map<String, Object>) root.get("d");
            if (d == null) {
                return Collections.emptyList();
            }
            Integer bizCode = (Integer) d.get("bizCode");
            if (bizCode == null || bizCode != 1) {
                logger.warn("身份服务返回 bizCode != 1: mallId={}, bizCode={}", mallId, bizCode);
                return Collections.emptyList();
            }
            List<Map<String, Object>> dataList = (List<Map<String, Object>>) d.get("data");
            if (dataList == null || dataList.isEmpty()) {
                return Collections.emptyList();
            }

            List<AvailableIdentityTypeDTO> result = new ArrayList<>();
            for (Map<String, Object> item : dataList) {
                AvailableIdentityTypeDTO dto = new AvailableIdentityTypeDTO();
                dto.setCode((String) item.get("code"));
                dto.setName((String) item.get("name"));
                result.add(dto);
            }
            return result;
        } catch (Exception e) {
            logger.error("调用身份服务获取可用类型异常: mallId={}, error={}", mallId, e.getMessage(), e);
        }
        return Collections.emptyList();
    }
}