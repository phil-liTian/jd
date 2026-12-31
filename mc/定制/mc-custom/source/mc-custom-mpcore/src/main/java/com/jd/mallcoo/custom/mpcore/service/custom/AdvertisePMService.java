package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.date.LocalDateTimeUtil;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.dto.advertise.DataBoardExportDTO;
import com.jd.mallcoo.custom.contract.request.advertise.AdvertisePMSaveRequest;
import com.jd.mallcoo.custom.contract.request.advertise.DataBoardQueryRequest;
import com.jd.mallcoo.custom.contract.request.advertise.AdvertisePMQueryRequest;
import com.jd.mallcoo.custom.contract.response.BasicDataResponse;
import com.jd.mallcoo.custom.contract.response.advertise.AdvertisePMModifyLogResponse;
import com.jd.mallcoo.custom.contract.response.advertise.AdvertisePMResponse;
import com.jd.mallcoo.custom.contract.response.advertise.DataBoardResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.advertise.AdvertisePMLogRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.advertise.AdvertiseProjectManagementRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.advertise.AdvertiseSharingRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.service.comm.BasicDataService;
import com.jd.mallcoo.custom.pojo.mongo.custom.advertise.AdvertiseProjectManagement;
import com.jd.mallcoo.custom.pojo.mongo.custom.advertise.AdvertiseProjectManagementLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.advertise.AdvertiseSharingRecord;
import org.apache.commons.lang3.LocaleUtils;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDate;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @Description 广告投放项目管理服务
 * @Author qianbingshun.1
 * @Date 2026/1/5 15:33
 **/
@Service
public class AdvertisePMService extends ServiceBase {
    private static final Logger logger = LoggerFactory.getLogger(AdvertisePMService.class);

    @Autowired
    private AdvertiseProjectManagementRepository advertiseProjectManagementRepository;

    @Autowired
    private AdvertiseSharingRecordRepository advertiseSharingRecordRepository;

    @Autowired
    private AdvertisePMLogRepository advertisePMLogRepository;

    @Autowired
    private BasicDataService basicDataService;

    /**
     * 保存广告投放项目
     */
    public Long saveAdvertisePM(AdvertisePMSaveRequest request) {
        logger.info("advertisePMSaveRequest : {}", JSON.toJSONString(request));
        String validate = request.validate();
        if (StringUtils.isNotBlank(validate)) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), validate);
        }

        AdvertiseProjectManagement entity;
        AdvertiseProjectManagementLog log = new AdvertiseProjectManagementLog();

        if (request.getId() != null && request.getId() > 0) {
            // 更新操作
            entity = advertiseProjectManagementRepository.findById(request.getId());
            if (entity == null) {
                throw new BizException(CodeEnum.FAIL.getCode(), "数据不存在");
            }
            // 修改操作，记录前置数据
            AdvertiseProjectManagementLog.ModifyDTO before = new AdvertiseProjectManagementLog.ModifyDTO();
            before.setOpenScreenAdvertiseCode(entity.getOpenScreenAdvertiseCode());
            before.setProjectSharingRatio(entity.getProjectSharingRatio());
            before.setEnableStatus(entity.getEnableStatus());
            log.setBefore(before);

            entity = entity.CreateEntity();
            entity.setProjectSharingRatio(request.getProjectSharingRatio());
            entity.setOpenScreenAdvertiseCode(request.getOpenScreenAdvertiseCode());
        } else {
            // 新增操作
            // 前置唯一性校验：项目+广告渠道+C端类型+小程序appid
            List<AdvertiseProjectManagement> existingProjects =
                advertiseProjectManagementRepository.findByMallIdAndChannelAndCTypeAndMiniProgramAppId(
                    request.getMallID(), request.getChannel(), request.getcType(), request.getMiniProgramAppId(), null);
            
            if (!existingProjects.isEmpty()) {
                throw new BizException(CodeEnum.FAIL.getCode(), "请勿重复创建");
            }
            
            entity = new AdvertiseProjectManagement();
            // 设置属性
            entity.setMallid(request.getMallID());
            entity.setMallName(request.getMallName());
            entity.setChannel(request.getChannel());
            entity.setcType(request.getcType());
            entity.setMiniProgramAppId(request.getMiniProgramAppId());
            entity.setMiniProgramName(request.getMiniProgramName());
            entity.setProjectSharingRatio(request.getProjectSharingRatio());
            entity.setOpenScreenAdvertiseCode(request.getOpenScreenAdvertiseCode());
            entity.setEnableStatus(0);
        }
        // 设置创建人、修改人信息
        defaualVal(entity);

        AdvertiseProjectManagement addResultDomain = advertiseProjectManagementRepository.saveEntity(entity);
        logger.info("saveAdvertisePM success, id: {}, mallID: {}", entity.getId(), request.getMallID());
        long id = (null == addResultDomain) ? entity.getId() : addResultDomain.getId();
        addResultDomain = advertiseProjectManagementRepository.queryById(id, true);

        // 记录修改后数据
        AdvertiseProjectManagementLog.ModifyDTO after = new AdvertiseProjectManagementLog.ModifyDTO();
        after.setOpenScreenAdvertiseCode(addResultDomain.getOpenScreenAdvertiseCode());
        after.setProjectSharingRatio(addResultDomain.getProjectSharingRatio());
        after.setEnableStatus(addResultDomain.getEnableStatus());
        log.setAfter(after);

        // 修改记录
        log.setAdvertiseProjectManagementId(id);
        defaualVal(log);

        // 记录修改信息
        advertisePMLogRepository.saveEntity(log);
        return id;
    }

    /**
     * 查询广告投放项目管理列表（分页）
     */
    public Pager<AdvertisePMResponse> queryAdvertisePM(AdvertisePMQueryRequest request) {
        logger.info("queryAdvertisePM request: {}", JSON.toJSONString(request));

        // 调用repository进行分页查询，获取AdvertiseProjectManagement实体
        Pager<AdvertiseProjectManagement> entityPager = advertiseProjectManagementRepository.queryAdvertisePM(request);

        // 将实体转换为响应对象
        List<AdvertisePMResponse> responseList = entityPager.getData().stream()
                .map(entity -> {
                    AdvertisePMResponse response = new AdvertisePMResponse();
                    BeanUtils.copyProperties(entity, response);
                    response.setMallID(entity.getMallid());
                    response.setCreatorId(entity.getCreatorId());
                    response.setCreator(entity.getCreator());
                    response.setCreateTime(entity.getCreateTime());
                    response.setUpdatorId(entity.getUpdatorId());
                    response.setUpdator(entity.getUpdator());
                    response.setUpdateTime(entity.getUpdateTime());
                    return response;
                })
                .collect(Collectors.toList());

        // 创建新的分页结果
        Pager<AdvertisePMResponse> responsePager = new Pager<>(entityPager.getPageIndex(), entityPager.getPageSize(), entityPager.getTotalCount(), responseList);

        logger.info("queryAdvertisePM success, totalCount: {}", responsePager.getTotalCount());
        return responsePager;
    }

    /**
     * 根据ID查询单条数据详情
     */
    public AdvertisePMResponse getById(Long id) {
        AdvertiseProjectManagement entity = advertiseProjectManagementRepository.findById(id);
        if (entity == null) {
            return null;
        }

        AdvertisePMResponse response = new AdvertisePMResponse();
        BeanUtils.copyProperties(entity, response);
        response.setMallID(entity.getMallid());
        response.setCreatorId(entity.getCreatorId());
        response.setCreator(entity.getCreator());
        response.setCreateTime(entity.getCreateTime());
        response.setUpdatorId(entity.getUpdatorId());
        response.setUpdator(entity.getUpdator());
        response.setUpdateTime(entity.getUpdateTime());

        return response;
    }

    /**
     * 启用广告投放项目
     */
    public Boolean enable(Long id) {
        AdvertiseProjectManagement entity = advertiseProjectManagementRepository.findById(id);
        if (entity == null) {
            throw new BizException(CodeEnum.FAIL.getCode(), "广告投放项目不存在");
        }
        if (entity.getEnableStatus() == 1) {
            throw new BizException(CodeEnum.FAIL.getCode(), "广告投放项目已启用");
        }

        // 启用前校验mallid + miniProgramAppId的唯一性
        List<AdvertiseProjectManagement> existingEnabledProjects =
            advertiseProjectManagementRepository.findEnabledByMallIdAndMiniProgramAppId(
                entity.getMallid(),
                entity.getMiniProgramAppId(),
                id // 排除当前要启用的项目
            );
        
        if (!existingEnabledProjects.isEmpty()) {
            throw new BizException(CodeEnum.FAIL.getCode(),
                String.format("该商场(%s)下已存在启用的小程序(%s)广告投放项目，请先禁用其他项目后再启用",
                    entity.getMallid(), entity.getMiniProgramAppId()));
        }

        AdvertiseProjectManagement updateEntity = entity.CreateEntity();
        updateEntity.setEnableStatus(1); // 启用状态
        defaualVal(updateEntity);

        advertiseProjectManagementRepository.saveEntity(updateEntity);
        AdvertiseProjectManagement after = advertiseProjectManagementRepository.queryById(id, true);

        // 日志记录
        logAdvisor(entity, after);

        return true;
    }

    /**
     * 禁用广告投放项目
     */
    public Boolean disable(Long id) {
        AdvertiseProjectManagement entity = advertiseProjectManagementRepository.findById(id);
        if (entity == null) {
            throw new BizException(CodeEnum.FAIL.getCode(), "广告投放项目不存在");
        }
        if (entity.getEnableStatus() == 0) {
            throw new BizException(CodeEnum.FAIL.getCode(), "广告投放项目已禁用");
        }

        AdvertiseProjectManagement updateEntity = entity.CreateEntity();
        updateEntity.setEnableStatus(0); // 禁用状态
        defaualVal(updateEntity);

        advertiseProjectManagementRepository.saveEntity(updateEntity);
        AdvertiseProjectManagement after = advertiseProjectManagementRepository.queryById(id, true);

        // 日志记录
        logAdvisor(entity, after);

        return true;
    }

    /**
     * 运营层数据看板查询
     */
    public Pager<DataBoardResponse> queryDataBoardData(DataBoardQueryRequest request) {
        logger.info("dataBoardYyView request: {}", JSON.toJSONString(request));
        
        // 调用repository进行分页查询
        Pager<AdvertiseSharingRecord> result = advertiseSharingRecordRepository.queryDataBoardByPage(request);

        // 将实体转换为响应对象
        List<DataBoardResponse> responseList = result.getData().stream()
                .map(entity -> {
                    DataBoardResponse response = new DataBoardResponse();
                    response.setSharingDate(entity.getSharingDate());
                    response.setMallID(Optional.ofNullable(entity.getMallId()).orElse(0L));
                    response.setMallName(entity.getMallName());
                    response.setMiniProgramAppId(entity.getMiniProgramAppId());
                    response.setMiniProgramName(entity.getMiniProgramName());
                    response.setExposurePv(entity.getExposurePv());
                    response.setExposureUv(entity.getExposureUv());
                    response.setClickPv(entity.getClickPv());
                    response.setProjectSharingRatio(entity.getProjectSharingRatio());
                    response.setProjectIncome(entity.getProjectIncome());
                    response.setMallcooIncome(entity.getMallcooIncome());
                    response.setClickRate(entity.getClickRate());
                    response.setProjectEcpm(entity.getProjectEcpm());
                    response.setMallcooEcpm(entity.getMallcooEcpm());
                    response.setType(entity.getType());
                    response.setAdvertiseCode(entity.getAdvertiseCode());
                    response.setMediumName(entity.getMediumName());
                    response.setAdvertName(entity.getAdvertName());
                    return response;
                })
                .collect(Collectors.toList());

        // 创建新的分页结果
        Pager<DataBoardResponse> responsePager = new Pager<>(result.getPageIndex(), result.getPageSize(), result.getTotalCount(), responseList);

        logger.info("dataBoardYyView success, totalCount: {}", responsePager.getTotalCount());
        return responsePager;
    }


    /**
     * 运营层数据看板导出
     */
    public List<DataBoardExportDTO> queryDataBoardExportData(DataBoardQueryRequest request) {
        logger.info("dataBoardYyExport request: {}", JSON.toJSONString(request));
        if (null == request.getStartDate() || null == request.getEndDate()) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "请选择导出日期范围");
        }
        if (request.getStartDate().isAfter(request.getEndDate())) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "开始日期不能大于结束日期");
        }
        if (LocalDateTimeUtil.betweenPeriod(request.getStartDate(), request.getEndDate()).getMonths() > 3) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "导出日期范围不能超过3个月");
        }

        List<AdvertiseSharingRecord> dataList = advertiseSharingRecordRepository.queryDataBoardData(request);

        // 获取广告类型枚举值映射并构建Map缓存，添加异常处理和降级机制
        Map<String, String> adTypeMap = buildAdTypeMapWithFallback();
        
        // 将实体转换为导出DTO，添加单条数据异常处理，异常时丢弃该条数据
        List<DataBoardExportDTO> exportList = dataList.stream()
                .map(entity -> {
                    try {
                        return convertSingleEntity(entity, adTypeMap);
                    } catch (Exception e) {
                        logger.warn("转换单条数据异常, entity: {}, error: {}", JSON.toJSONString(entity), e.getMessage(), e);
                        // 发生异常时丢弃该条数据，返回null
                        return null;
                    }
                })
                .filter(Objects::nonNull) // 过滤掉null值
                .collect(Collectors.toList());

        logger.info("dataBoardYyExport success, data size: {}", exportList.size());
        return exportList;
    }

    /**
     * 构建广告类型映射Map，带异常处理和降级机制
     * @return 广告类型映射Map
     */
    private Map<String, String> buildAdTypeMapWithFallback() {
        try {
            List<BasicDataResponse> adTypeList = basicDataService.getBasicDataByCode("52");
            if (adTypeList != null && !adTypeList.isEmpty()) {
                return adTypeList.stream()
                        .collect(Collectors.toMap(BasicDataResponse::getCode, BasicDataResponse::getName));
            }
        } catch (Exception e) {
            logger.warn("获取广告类型枚举失败，使用降级方案, error: {}", e.getMessage());
        }
        // 降级返回空Map，后续会使用原始值
        return new HashMap<>();
    }

    /**
     * 转换单个实体为DTO
     * @param entity 广告分享记录实体
     * @param adTypeMap 广告类型映射
     * @return 数据看板导出DTO
     */
    private DataBoardExportDTO convertSingleEntity(AdvertiseSharingRecord entity, Map<String, String> adTypeMap) {
        DataBoardExportDTO dto = new DataBoardExportDTO();
        dto.setSharingDate(entity.getSharingDate() != null ? entity.getSharingDate().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")) : "");
        dto.setMallID(entity.getMallId() != null ? String.valueOf(entity.getMallId()) : "");
        dto.setMallName(entity.getMallName() != null ? entity.getMallName() : "");
        dto.setMiniProgramAppId(entity.getMiniProgramAppId() != null ? entity.getMiniProgramAppId() : "");
        dto.setMiniProgramName(entity.getMiniProgramName() != null ? entity.getMiniProgramName() : "");
        dto.setExposurePv(entity.getExposurePv() != null ? entity.getExposurePv() : "");
        dto.setExposureUv(entity.getExposureUv() != null ? entity.getExposureUv() : "");
        dto.setClickPv(entity.getClickPv() != null ? entity.getClickPv() : "");
        dto.setProjectSharingRatio(entity.getProjectSharingRatio());
        dto.setProjectIncome(entity.getProjectIncome() != null ? entity.getProjectIncome() : "");
        dto.setMallcooIncome(entity.getMallcooIncome() != null ? entity.getMallcooIncome() : "");
        dto.setClickRate(entity.getClickRate() != null ? entity.getClickRate() : "");
        dto.setProjectEcpm(entity.getProjectEcpm() != null ? entity.getProjectEcpm() : "");
        dto.setMallcooEcpm(entity.getMallcooEcpm() != null ? entity.getMallcooEcpm() : "");
        dto.setType(convertAdTypeName(entity.getType(), adTypeMap));
        dto.setAdvertiseCode(entity.getAdvertiseCode() != null ? entity.getAdvertiseCode() : "");
        dto.setMediumName(entity.getMediumName() != null ? entity.getMediumName() : "");
        dto.setAdvertName(entity.getAdvertName() != null ? entity.getAdvertName() : "");
        return dto;
    }

    /**
     * 转换广告类型名称
     * @param adTypeCode 广告类型编码
     * @param adTypeMap 广告类型枚举Map映射
     * @return 广告类型名称
     */
    private String convertAdTypeName(String adTypeCode, Map<String, String> adTypeMap) {
        if (StringUtils.isBlank(adTypeCode)) {
            return "";
        }
        
        return adTypeMap.getOrDefault(adTypeCode, adTypeCode);
    }


    public List<AdvertisePMModifyLogResponse> getModifyLog(Long id) {
        List<AdvertiseProjectManagementLog> logList = advertisePMLogRepository.findByAdvertiseProjectManagementId(id);
        
        return logList.stream()
                .map(log -> {
                    AdvertisePMModifyLogResponse response = new AdvertisePMModifyLogResponse();
                    response.setAdvertiseProjectManagementId(log.getAdvertiseProjectManagementId());
                    response.setCreatorId(log.getCreatorId());
                    response.setCreator(log.getCreator());
                    response.setCreateTime(log.getCreateTime());
                    
                    // 转换修改前数据
                    if (log.getBefore() != null) {
                        AdvertisePMModifyLogResponse.ModifyDTO before = new AdvertisePMModifyLogResponse.ModifyDTO();
                        before.setProjectSharingRatio(log.getBefore().getProjectSharingRatio());
                        before.setOpenScreenAdvertiseCode(log.getBefore().getOpenScreenAdvertiseCode());
                        before.setEnableStatus(log.getBefore().getEnableStatus());
                        response.setBefore(before);
                    }
                    
                    // 转换修改后数据
                    if (log.getAfter() != null) {
                        AdvertisePMModifyLogResponse.ModifyDTO after = new AdvertisePMModifyLogResponse.ModifyDTO();
                        after.setProjectSharingRatio(log.getAfter().getProjectSharingRatio());
                        after.setOpenScreenAdvertiseCode(log.getAfter().getOpenScreenAdvertiseCode());
                        after.setEnableStatus(log.getAfter().getEnableStatus());
                        response.setAfter(after);
                    }
                    
                    return response;
                })
                .collect(Collectors.toList());
    }

    public void logAdvisor(AdvertiseProjectManagement before, AdvertiseProjectManagement after) {
        AdvertiseProjectManagementLog log = new AdvertiseProjectManagementLog();
        log.setAdvertiseProjectManagementId(after.getId());
        // 修改操作，记录前置数据
        AdvertiseProjectManagementLog.ModifyDTO beforeModify = new AdvertiseProjectManagementLog.ModifyDTO();
        beforeModify.setOpenScreenAdvertiseCode(before.getOpenScreenAdvertiseCode());
        beforeModify.setProjectSharingRatio(before.getProjectSharingRatio());
        beforeModify.setEnableStatus(before.getEnableStatus());
        log.setBefore(beforeModify);
        // 记录修改后数据
        AdvertiseProjectManagementLog.ModifyDTO afterModify = new AdvertiseProjectManagementLog.ModifyDTO();
        afterModify.setOpenScreenAdvertiseCode(after.getOpenScreenAdvertiseCode());
        afterModify.setProjectSharingRatio(after.getProjectSharingRatio());
        afterModify.setEnableStatus(after.getEnableStatus());
        log.setAfter(afterModify);
        defaualVal(log);
        // 记录修改信息
        advertisePMLogRepository.saveEntity(log);
    }

}
