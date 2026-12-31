package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.crypto.digest.MD5;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import com.jd.mallcoo.custom.contract.dto.advertise.AdvertiseCodeDTO;
import com.jd.mallcoo.custom.contract.dto.advertise.AdvertiseProjectManagementQuery;
import com.jd.mallcoo.custom.core.client.advertise.AdvertiseQxsClient;
import com.jd.mallcoo.custom.core.client.advertise.dto.AdvertResponse;
import com.jd.mallcoo.custom.core.client.advertise.dto.AdvertiseRequest;
import com.jd.mallcoo.custom.core.client.advertise.dto.DailyDataResponse;
import com.jd.mallcoo.custom.core.client.advertise.dto.ResponseDTO;
import com.jd.mallcoo.custom.core.repository.mongo.advertise.AdvertisePMLogRepository;
import com.jd.mallcoo.custom.core.repository.mongo.advertise.AdvertiseProjectManagementRepository;
import com.jd.mallcoo.custom.core.repository.mongo.advertise.AdvertiseSharingRecordRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.advertise.AdvertiseProjectManagement;
import com.jd.mallcoo.custom.pojo.mongo.custom.advertise.AdvertiseProjectManagementLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.advertise.AdvertiseSharingRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.text.SimpleDateFormat;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @Description 广告
 * @Author qianbingshun.1
 * @Date 2026/1/4 16:09
 **/
@Service
public class AdvertiseService extends ServiceBase {

    public static final BigDecimal PERCENTAGE = new BigDecimal("0.01");

    @Value("${advertise.qxs.username:}")
    private String qxsUserName;

    @Value("${advertise.qxs.password:}")
    private String qxsPassword;

    @Autowired
    private AdvertiseProjectManagementRepository advertiseProjectManagementRepository;

    @Autowired
    private AdvertisePMLogRepository advertisePMLogRepository;

    @Autowired
    private AdvertiseSharingRecordRepository advertiseSharingRecordRepository;

    @Autowired
    private AdvertiseQxsClient advertiseQxsClient;

    public Boolean checkProjectAdvertiseStatus(AdvertiseProjectManagementQuery request) {
        logger.info("checkProjectAdvertiseStatus request:{}", JSON.toJSONString(request));
        List<AdvertiseProjectManagement> advertiseProjectManagements = advertiseProjectManagementRepository.find(request);
        Optional<AdvertiseProjectManagement> any = advertiseProjectManagements.stream()
                .filter(x -> 1 == x.getEnableStatus())
                .findAny();
        if (any.isPresent()) {
            logger.info("checkProjectAdvertiseStatus return true, match：{}", JSON.toJSONString(any.get()));
            return true;
        }
        logger.info("checkProjectAdvertiseStatus return false");
        return false;
    }

    public AdvertiseCodeDTO getProjectAdvertise(AdvertiseProjectManagementQuery request) {
        logger.info("getProjectAdvertise request:{}", JSON.toJSONString(request));
        List<AdvertiseProjectManagement> advertiseProjectManagements = advertiseProjectManagementRepository.find(request);
        Optional<AdvertiseProjectManagement> any = advertiseProjectManagements.stream()
                .filter(x -> 1 == x.getEnableStatus())
                .findAny();
        if (any.isPresent()) {
            AdvertiseProjectManagement advertiseProjectManagement = any.get();
            logger.info("getProjectAdvertise match:{}", JSON.toJSONString(advertiseProjectManagement));
            AdvertiseCodeDTO advertiseCodeDTO = new AdvertiseCodeDTO();
            advertiseCodeDTO.setMallId(advertiseProjectManagement.getMallid());
            advertiseCodeDTO.setMiniProgramAppId(advertiseProjectManagement.getMiniProgramAppId());
            advertiseCodeDTO.setEnableStatus(1 == advertiseProjectManagement.getEnableStatus());
            advertiseCodeDTO.setOpenScreenAdvertiseCode(advertiseProjectManagement.getOpenScreenAdvertiseCode());
            logger.info("getProjectAdvertise return {}", JSON.toJSONString(advertiseCodeDTO));
            return advertiseCodeDTO;
        }
        logger.info("getProjectAdvertise return null");
        return null;
    }

    /**
     * 查询T-1趣实现广告收入
     */
    public void syncQuShiXianAdvertiseIncome(LocalDate date) {
        logger.info("开始同步趣实现广告收入数据: {}", date);
        if (null == date) {
            logger.warn("趣实现广告收入同步日期为空，无需同步");;
            return;
        }

        try {

            // 2. 构建请求参数
            AdvertiseRequest advertiseRequest = buildAdvertiseRequest(date);

            // 3. 调用API获取趣实现广告收入数据
            List<DailyDataResponse> dailyDataList = fetchDailyData(advertiseRequest);
            if (CollectionUtils.isEmpty(dailyDataList)) {
                logger.info("趣实现广告投放数据为空，无需同步");
                return;
            }

            // 4. 调用API获取趣实现媒体广告位列表
            Map<Integer, AdvertResponse> advertMap = fetchAdvertData(advertiseRequest);

            // 5. 匹配广告投放项目配置
            Map<String, List<AdvertiseProjectManagement>> advertisePMMap = matchAdvertiseProjectConfig(dailyDataList);

            // 6. 构建广告分享记录
            List<AdvertiseSharingRecord> sharingRecords = buildAdvertiseSharingRecords(dailyDataList, advertMap, advertisePMMap, date);

            // 7. 保存数据
            saveAdvertiseSharingRecords(sharingRecords, date);

            logger.info("趣实现广告收入数据同步完成，共处理 {} 条记录", sharingRecords.size());
        } catch (Exception e) {
            logger.warn("同步趣实现广告收入数据失败", e);
            throw new BizException(CodeEnum.FAIL.getCode(), "同步趣实现广告收入数据失败: " + e.getMessage());
        }
    }

    /**
     * 计算昨天的日期
     */
    public LocalDate calculateYesterday() {
        LocalDate now = LocalDate.now();
        return now.minusDays(1);
    }

    /**
     * 构建趣实现API请求参数
     */
    private AdvertiseRequest buildAdvertiseRequest(LocalDate date) {
        String dateStr = date.format(DateTimeFormatter.ISO_LOCAL_DATE);

        AdvertiseRequest advertiseRequest = new AdvertiseRequest();
        advertiseRequest.setUserName(qxsUserName);
        advertiseRequest.setPassword(qxsPassword);
        advertiseRequest.setDate(dateStr);
        advertiseRequest.setSign(MD5.create().digestHex(qxsUserName + "_" + dateStr));

        logger.info("构建趣实现API请求参数: {}", JSON.toJSONString(advertiseRequest));
        return advertiseRequest;
    }

    /**
     * 调用API获取趣实现广告收入数据
     */
    private List<DailyDataResponse> fetchDailyData(AdvertiseRequest advertiseRequest) {
        logger.info("开始调用趣实现API获取广告收入数据");
        var dailyDataResponse = advertiseQxsClient.queryDailyData(advertiseRequest);
        logger.info("趣实现API返回广告收入数据: {}", JSON.toJSONString(dailyDataResponse));

        if (null == dailyDataResponse) {
            throw new BizException(CodeEnum.FAIL.getCode(), "查询趣实现广告收入失败");
        }
        if (!Boolean.TRUE.equals(dailyDataResponse.getSuccess()) || dailyDataResponse.getCode() != 200) {
            throw new BizException(CodeEnum.FAIL.getCode(), "查询趣实现广告收入失败：" + dailyDataResponse.getMessage());
        }

        return dailyDataResponse.getObj();
    }

    /**
     * 调用API获取趣实现媒体广告位列表
     */
    private Map<Integer, AdvertResponse> fetchAdvertData(AdvertiseRequest advertiseRequest) {
        logger.info("开始调用趣实现API获取媒体广告位列表");
        ResponseDTO<List<AdvertResponse>> advertResponse = advertiseQxsClient.getAdvert(advertiseRequest);
        logger.info("趣实现API返回媒体广告位列表: {}", JSON.toJSONString(advertResponse));

        if (null == advertResponse) {
            throw new BizException(CodeEnum.FAIL.getCode(), "查询趣实现媒体广告位列表失败");
        }
        if (!Boolean.TRUE.equals(advertResponse.getSuccess()) || advertResponse.getCode() != 200) {
            throw new BizException(CodeEnum.FAIL.getCode(), "查询趣实现媒体广告位列表失败：" + advertResponse.getMessage());
        }

        List<AdvertResponse> advertDataList = advertResponse.getObj();
        return advertDataList.stream().collect(Collectors.toMap(AdvertResponse::getId, x -> x));
    }

    /**
     * 匹配广告投放项目配置
     */
    private Map<String, List<AdvertiseProjectManagement>> matchAdvertiseProjectConfig(List<DailyDataResponse> dailyDataList) {
        logger.info("开始匹配广告投放项目配置，共 {} 条数据", dailyDataList.size());

        List<String> miniProgramAppIds = dailyDataList.stream()
                .map(DailyDataResponse::getMiniProgramAppId)
                .filter(StringUtils::isNotBlank)
                .distinct()
                .collect(Collectors.toList());

        logger.info("需要匹配的小程序AppId列表: {}", JSON.toJSONString(miniProgramAppIds));

        // 根据小程序appid查询广告投放项目配置
        List<AdvertiseProjectManagement> advertisePMList = advertiseProjectManagementRepository.findByMiniProgramAppIdIn(miniProgramAppIds);
        Map<String, List<AdvertiseProjectManagement>> advertisePMMap = advertisePMList.stream()
                .collect(Collectors.groupingBy(AdvertiseProjectManagement::getMiniProgramAppId));

        logger.info("匹配到的广告投放项目配置: {}", advertisePMMap.size());
        return advertisePMMap;
    }

    /**
     * 构建广告分享记录
     */
    private List<AdvertiseSharingRecord> buildAdvertiseSharingRecords(
            List<DailyDataResponse> dailyDataList,
            Map<Integer, AdvertResponse> advertMap,
            Map<String, List<AdvertiseProjectManagement>> advertisePMMap,
            LocalDate date) {

        logger.info("开始构建广告分享记录");
        List<AdvertiseSharingRecord> sharingRecords = new ArrayList<>();

        for (DailyDataResponse dailyData : dailyDataList) {
            try {
                AdvertiseSharingRecord record = buildSingleAdvertiseSharingRecord(dailyData, advertMap, advertisePMMap, date);
                sharingRecords.add(record);
            } catch (Exception e) {
                logger.warn("构建广告分享记录失败，数据: {}", JSON.toJSONString(dailyData), e);
            }
        }

        logger.info("构建完成，共 {} 条广告分享记录", sharingRecords.size());
        return sharingRecords;
    }

    /**
     * 构建单条广告分享记录
     */
    private AdvertiseSharingRecord buildSingleAdvertiseSharingRecord(
            DailyDataResponse dailyData,
            Map<Integer, AdvertResponse> advertMap,
            Map<String, List<AdvertiseProjectManagement>> advertisePMMap,
            LocalDate date) {

        AdvertiseSharingRecord advertiseSharingRecord = new AdvertiseSharingRecord();
        // 设置实体字段
        advertiseSharingRecord.setIsDel(Boolean.FALSE);
        advertiseSharingRecord.setBizStatus(1);
        advertiseSharingRecord.setCreateTime(LocalDateTime.now());
        // 默认有效
        advertiseSharingRecord.setValidFlag(Boolean.TRUE);

        advertiseSharingRecord.setSharingDate(date);
        advertiseSharingRecord.setMiniProgramAppId(dailyData.getMiniProgramAppId());
        advertiseSharingRecord.setExposurePv(dailyData.getExposurePv());
        advertiseSharingRecord.setExposureUv(dailyData.getExposureUv());
        advertiseSharingRecord.setClickPv(dailyData.getClickPv());
        advertiseSharingRecord.setIncome(dailyData.getIncome());
        advertiseSharingRecord.setClickRate(dailyData.getClickRate());
        advertiseSharingRecord.setEcpm(dailyData.getEcpm());
        advertiseSharingRecord.setAdvertId(dailyData.getAdvertId());
        Integer advertId = Integer.valueOf(dailyData.getAdvertId());
        AdvertResponse advert = advertMap.get(advertId);
        if (null != advert) {
            advertiseSharingRecord.setType(advert.getAccessType());
            advertiseSharingRecord.setAdvertiseCode(advert.getResourceChannelCode());
        }
        advertiseSharingRecord.setMediumName(dailyData.getMediumName());
        advertiseSharingRecord.setAdvertName(dailyData.getAdvertName());

        List<AdvertiseProjectManagement> advertiseProjectManagements = advertisePMMap.get(dailyData.getMiniProgramAppId());
        if (CollectionUtils.isEmpty(advertiseProjectManagements)) {
            logger.warn("未找到小程序AppId {} 对应的广告投放项目配置", dailyData.getMiniProgramAppId());
            advertiseSharingRecord.setValidFlag(Boolean.FALSE);
            advertiseSharingRecord.setValidDesc("小程序APPID未匹配到相应的广告投放项目配置");
            return advertiseSharingRecord;
        }

        // 优先取启用状态，若存在多条启用状态数据，取启用时间最近的一条
        AdvertiseProjectManagement leastEnableItem = advertiseProjectManagements.stream()
                .filter(x -> 1 == x.getEnableStatus())
                .max(Comparator.comparing(AdvertiseProjectManagement::getEnableTime))
                .orElse(null);

        // 若都是禁用状态，则取禁用状态最近的一条
        if (null == leastEnableItem) {
            leastEnableItem = advertiseProjectManagements.stream()
                    .filter(x -> 0 == x.getEnableStatus())
                    .max(Comparator.comparing(AdvertiseProjectManagement::getEnableTime))
                    .orElse(null);
        }

        if (null == leastEnableItem) {
            logger.warn("未找到小程序AppId {} 对应的有效广告投放项目配置", dailyData.getMiniProgramAppId());
            advertiseSharingRecord.setValidFlag(Boolean.FALSE);
            advertiseSharingRecord.setValidDesc("小程序APPID未匹配到相应的有效广告投放项目配置");
            return advertiseSharingRecord;
        }

        // 对比leastEnableItem的创建时间和date是否同一天
        boolean isSameDay = false;
        if (leastEnableItem.getCreateTime() != null) {
            LocalDate createDate = leastEnableItem.getCreateTime().toLocalDate();
            isSameDay = createDate.isEqual(date);
        }

        AdvertiseProjectManagementLog leastModifyLog = advertisePMLogRepository.findFirstByPmIdAndDate(leastEnableItem.getId(), date, isSameDay);
        if (null == leastModifyLog || null == leastModifyLog.getAfter()) {
            logger.warn("未查询到广告投放项目配置修改日志，广告投放项目配置id：{}", leastEnableItem.getId());
            advertiseSharingRecord.setValidFlag(Boolean.FALSE);
            advertiseSharingRecord.setValidDesc("未获取到分成比例");
            return advertiseSharingRecord;
        }

        advertiseSharingRecord.setMallId(leastEnableItem.getMallid());
        advertiseSharingRecord.setMallName(leastEnableItem.getMallName());
        advertiseSharingRecord.setMiniProgramName(leastEnableItem.getMiniProgramName());

        // 计算收益分配
        calculateIncomeDistribution(advertiseSharingRecord, leastModifyLog);

        return advertiseSharingRecord;
    }

    /**
     * 计算收益分配
     */
    private void calculateIncomeDistribution(AdvertiseSharingRecord advertiseSharingRecord, AdvertiseProjectManagementLog modifyLog) {
        // 项目分成比例（百分比）
        Integer projectSharingRatio = modifyLog.getAfter().getProjectSharingRatio();
        advertiseSharingRecord.setProjectSharingRatio(projectSharingRatio);

        // 乘以0.01
        BigDecimal ratio = PERCENTAGE.multiply(new BigDecimal(projectSharingRatio));

        // 项目收益、猫酷收益、项目ecpm、猫酷ecpm 按项目分成比例计算，保留2位小数，若除不尽，则项目向下取数，猫酷向上取数
        BigDecimal income = new BigDecimal(advertiseSharingRecord.getIncome());
        BigDecimal projectIncome = income.multiply(ratio).setScale(2, RoundingMode.DOWN);
        advertiseSharingRecord.setProjectIncome(projectIncome.toPlainString());
        advertiseSharingRecord.setMallcooIncome(income.subtract(projectIncome).toPlainString());

        BigDecimal ecpm = new BigDecimal(advertiseSharingRecord.getEcpm());
        BigDecimal projectEcpm = ecpm.multiply(ratio).setScale(2, RoundingMode.DOWN);
        advertiseSharingRecord.setProjectEcpm(projectEcpm.toPlainString());
        advertiseSharingRecord.setMallcooEcpm(ecpm.subtract(projectEcpm).toPlainString());
    }

    /**
     * 保存广告分享记录
     */
    private void saveAdvertiseSharingRecords(List<AdvertiseSharingRecord> sharingRecords, LocalDate date) {
        logger.info("开始保存广告分享记录，共 {} 条", sharingRecords.size());

        try {
            // 先删除该日期的数据
            advertiseSharingRecordRepository.removeBySharingDate(date);
            logger.info("已删除日期 {} 的旧数据", date);

            // 批量保存新数据
            if (!CollectionUtils.isEmpty(sharingRecords)) {
                advertiseSharingRecordRepository.batchSave(sharingRecords);
                logger.info("成功保存 {} 条广告分享记录", sharingRecords.size());
            }
        } catch (Exception e) {
            logger.warn("保存广告分享记录失败", e);
            throw new BizException(CodeEnum.FAIL.getCode(), "保存广告分享记录失败: " + e.getMessage());
        }
    }

}
