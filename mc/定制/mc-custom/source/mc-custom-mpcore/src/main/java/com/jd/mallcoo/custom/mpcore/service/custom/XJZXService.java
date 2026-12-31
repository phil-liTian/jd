package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.utils.QRCodeUtil;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.base.UpdateStatusRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xjzx.XJZXQRUpgradeConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.xjzx.XJZXQRUpgradeRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xjzx.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xjzx.XJZXQRUpgradeConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xjzx.XJZXQRUpgradeRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xjzx.XJZXQRUpgradeConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.xjzx.XJZXQRUpgradeRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import javax.imageio.ImageIO;
import java.io.ByteArrayOutputStream;
import java.security.SecureRandom;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import java.util.regex.Pattern;
import java.util.zip.ZipEntry;
import java.util.zip.ZipOutputStream;

/**
 * 新嘉中心 - 扫码升级会员等级业务服务
 */
@Service
public class XJZXService extends ServiceBase {

    @Autowired
    private XJZXQRUpgradeConfigRepository configRepository;

    @Autowired
    private XJZXQRUpgradeRecordRepository recordRepository;

    @org.springframework.beans.factory.annotation.Value("${custom.api.url}")
    private String customApiUrl;

    private static final String CHARS = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private static final int VCODE_LENGTH = 8;
    /** 二维码链接固定路径模板: {customApiUrl}/a/custom/{mallId}/XJZX/QRActivity?code={vCode} */
    private static final String QR_URL_TEMPLATE = "%sa/custom/%d/XJZX/QRActivity?code=%s";

    //region 活动配置管理

    /**
     * 分页查询活动配置列表
     */
    public Pager<XJZXQRUpgradeConfigDto> getQRUpgradeConfigList(XJZXQRUpgradeConfigListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (StringUtils.isNotEmpty(request.getName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("Name").regex(pattern);
        }
        if (request.getStatus() != null) {
            criteria = criteria.and("Status").is(request.getStatus());
        }
        if (request.getStartTime() != null) {
            criteria = criteria.and("StartTime").gte(request.getStartTime());
        }
        if (request.getEndTime() != null) {
            criteria = criteria.and("EndTime").lte(request.getEndTime());
        }
        return configRepository.getPage(request.getPageIndex(), request.getPageSize(),
                criteria, XJZXQRUpgradeConfigDto.class, DBConsts.CREATE_TIME);
    }

    /**
     * 获取单个活动配置详情
     */
    public XJZXQRUpgradeConfigDto getQRUpgradeConfig(IdRequest request) {
        var config = configRepository.getConfig(request.getMallID(), request.getId());
        if (config == null) {
            throw new BizException(0, "未找到配置信息");
        }
        return ModelConverterUtil.toVo(config, XJZXQRUpgradeConfigDto.class);
    }

    /**
     * 新增/编辑活动配置
     */
    public Boolean saveQRUpgradeConfig(XJZXSaveQRUpgradeConfigRequest request) {
        if (request.getId() > 0) {
            // 编辑：基于已存在记录更新业务字段（必须显式调用 setter，业务字段才会进入 changeMap 参与 update）
            var existing = configRepository.getConfig(request.getMallID(), request.getId());
            if (existing == null) {
                throw new BizException(0, "配置不存在");
            }
            XJZXQRUpgradeConfig dbConfig = existing.CreateEntity();
            dbConfig.setMallid(request.getMallID());
            dbConfig.setName(request.getName());
            dbConfig.setStartTime(request.getStartTime());
            dbConfig.setEndTime(request.getEndTime());
            dbConfig.setTargetCardTypeId(request.getTargetCardTypeId());
            dbConfig.setTargetCardTypeName(request.getTargetCardTypeName());
            dbConfig.setTargetCardTypeLevel(request.getTargetCardTypeLevel());
            // 赠送积分值（积分礼遇）；为空表示不赠送
            dbConfig.setPointValue(request.getPointValue());
            // Status 和 ExportedNum 编辑时不变更
            defaualVal(dbConfig);
            configRepository.saveEntity(dbConfig);
        } else {
            // 新增
            XJZXQRUpgradeConfig config = XJZXQRUpgradeConfig.CreateEntity(XJZXQRUpgradeConfig.class);
            config.setMallid(request.getMallID());
            config.setName(request.getName());
            config.setStartTime(request.getStartTime());
            config.setEndTime(request.getEndTime());
            config.setTargetCardTypeId(request.getTargetCardTypeId());
            config.setTargetCardTypeName(request.getTargetCardTypeName());
            config.setTargetCardTypeLevel(request.getTargetCardTypeLevel());
            // 赠送积分值（积分礼遇）；为空表示不赠送
            config.setPointValue(request.getPointValue());
            config.setStatus(1);
            config.setExportedNum(0);
            defaualVal(config);
            configRepository.saveEntity(config);
            if (config.getId() <= 0) {
                throw new BizException(0, "新增失败");
            }
        }
        return true;
    }

    /**
     * 更新活动状态
     */
    public Boolean updateQRUpgradeConfigStatus(UpdateStatusRequest request) {
        if (request.getStatus() != 0 && request.getStatus() != 1) {
            throw new BizException(0, "状态值无效，仅支持0（禁用）和1（启用）");
        }
        var config = configRepository.getConfig(request.getMallID(), request.getId());
        if (config == null) {
            throw new BizException(0, "配置不存在");
        }
        configRepository.updateStatus(request.getId(), request.getStatus());
        return true;
    }

    //endregion

    //region 二维码生成导出

    /**
     * 批量生成二维码记录并返回二维码图片ZIP压缩包
     * @return ZIP压缩包字节数组
     */
    public byte[] generateQRCodes(XJZXExportQRCodesRequest request) {
        if (request.getExportNum() <= 0 || request.getExportNum() >= 1000) {
            throw new BizException(0, "导出数量必须大于0且小于1000");
        }
        var config = configRepository.getConfig(request.getMallID(), request.getConfigID());
        if (config == null) {
            throw new BizException(0, "活动配置不存在");
        }

        // 生成唯一VCode
        Set<String> vCodeSet = new HashSet<>();
        List<XJZXQRUpgradeRecord> records = new ArrayList<>();
        SecureRandom random = new SecureRandom();

        while (records.size() < request.getExportNum()) {
            String vCode = generateVCode(random);
            String salt = generateVCode(random);
            if (vCodeSet.contains(vCode)) {
                continue;
            }
            // 查库验证是否已存在，避免跨次调用重复
            if (recordRepository.getByVCode(vCode) != null) {
                continue;
            }
            vCodeSet.add(vCode);

            XJZXQRUpgradeRecord record = new XJZXQRUpgradeRecord();
            record.setMallid(request.getMallID());
            record.setConfigID(request.getConfigID());
            record.setVCode(vCode);
            record.setSalt1(salt);
            record.setUse(false);
            record.setNewCard(false);
            record.setCreateTime(LocalDateTime.now());
            record.setCreator(getCurrUser().getName());
            record.setCreatorId(getCurrUser().getId());
            record.setIsDel(false);
            records.add(record);
        }

        // 批量保存
        recordRepository.batchInsert(records);

        // 更新已导出数量
        config.setExportedNum(config.getExportedNum() + request.getExportNum());
        configRepository.updateExportedNum(config.getId(), config.getExportedNum());

        // 生成二维码图片并打包为ZIP
        try {
            ByteArrayOutputStream zipBaos = new ByteArrayOutputStream();
            ZipOutputStream zos = new ZipOutputStream(zipBaos);

            for (XJZXQRUpgradeRecord record : records) {
                String qrContent = String.format(QR_URL_TEMPLATE, customApiUrl, request.getMallID(), record.getVCode());
                var bufferedImage = QRCodeUtil.getBufferedImage(qrContent);

                ByteArrayOutputStream imgBaos = new ByteArrayOutputStream();
                ImageIO.write(bufferedImage, "png", imgBaos);

                ZipEntry entry = new ZipEntry(record.getVCode() + ".png");
                zos.putNextEntry(entry);
                zos.write(imgBaos.toByteArray());
                zos.closeEntry();
            }

            zos.close();
            return zipBaos.toByteArray();
        } catch (Exception e) {
            throw new BizException(0, "生成二维码压缩包失败：" + e.getMessage());
        }
    }

    /**
     * 生成8位随机字符串
     */
    private String generateVCode(SecureRandom random) {
        StringBuilder sb = new StringBuilder(VCODE_LENGTH);
        for (int i = 0; i < VCODE_LENGTH; i++) {
            sb.append(CHARS.charAt(random.nextInt(CHARS.length())));
        }
        return sb.toString();
    }

    //endregion

    //region 参与记录管理

    /**
     * 分页查询参与记录列表
     */
    public Pager<XJZXQRUpgradeRecordDto> getQRUpgradeRecordList(XJZXQRUpgradeRecordListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (request.getConfigID() != null && request.getConfigID() > 0) {
            criteria = criteria.and("ConfigID").is(request.getConfigID());
        }
        if (request.getIsUse() != null) {
            criteria = criteria.and("IsUse").is(request.getIsUse() == 1);
        }
        if (request.getUpgradeStatus() != null) {
            criteria = criteria.and("UpgradeStatus").is(request.getUpgradeStatus());
        }
        if (StringUtils.isNotEmpty(request.getMobile())) {
            criteria = criteria.and("Mobile").is(request.getMobile());
        }
        if (request.getStartTime() != null && request.getEndTime() != null) {
            criteria = criteria.and("CreateTime").gte(request.getStartTime()).lt(request.getEndTime());
        } else if (request.getStartTime() != null) {
            criteria = criteria.and("CreateTime").gte(request.getStartTime());
        } else if (request.getEndTime() != null) {
            criteria = criteria.and("CreateTime").lt(request.getEndTime());
        }
        var pager = recordRepository.getPage(request.getPageIndex(), request.getPageSize(),
                criteria, XJZXQRUpgradeRecordDto.class, DBConsts.CREATE_TIME);
        // 回填 ConfigName
        fillConfigName(request.getMallID(), pager.getData());
        return pager;
    }

    /**
     * 根据 ConfigID 批量查询配置，回填 ConfigName
     */
    private void fillConfigName(long mallID, List<XJZXQRUpgradeRecordDto> records) {
        if (records == null || records.isEmpty()) {
            return;
        }
        var configIds = records.stream()
                .map(XJZXQRUpgradeRecordDto::getConfigID)
                .filter(id -> id > 0)
                .distinct()
                .collect(java.util.stream.Collectors.toList());
        if (configIds.isEmpty()) {
            return;
        }
        var configs = configRepository.queryById(mallID, configIds);
        if (configs == null || configs.isEmpty()) {
            return;
        }
        java.util.Map<Long, String> configMap = new java.util.HashMap<>(configs.size());
        for (var c : configs) {
            configMap.put(c.getId(), c.getName());
        }
        records.forEach(r -> r.setConfigName(configMap.get(r.getConfigID())));
    }

    /**
     * 导出参与记录（不分页）。
     * 与列表查询共用 {@link XJZXQRUpgradeRecordDto}，时间字段在 DTO setter 内自动格式化为 String 镜像字段供 Excel 写入。
     */
    public List<XJZXQRUpgradeRecordDto> getQRUpgradeRecordExportList(XJZXQRUpgradeRecordListRequest request) {
        // 复用列表查询条件，强制不分页
        request.setPageIndex(0);
        var pager = getQRUpgradeRecordList(request);
        if (pager == null || pager.getData() == null) {
            return new ArrayList<>();
        }
        return pager.getData();
    }

    //endregion
}