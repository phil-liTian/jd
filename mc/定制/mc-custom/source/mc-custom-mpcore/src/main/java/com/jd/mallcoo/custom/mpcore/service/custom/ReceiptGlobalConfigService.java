package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.request.receipt.SaveGlobalConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.receipt.GlobalConfigResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.custom.receipt.ReceiptGlobalConfigRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.ReceiptGlobalConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

/**
 * 全局配置服务类
 * 
 * @author JoyCode
 * @date 2025-10-15
 */
@Service
public class ReceiptGlobalConfigService extends ServiceBase {

    @Autowired
    private ReceiptGlobalConfigRepository receiptGlobalConfigRepository;

    /**
     * 保存全局配置（新增/编辑）
     */
    public Boolean saveGlobalConfig(SaveGlobalConfigRequest request) {
        try {

            //实体构建
            ReceiptGlobalConfig entity = ModelConverterUtil.toVo(request, ReceiptGlobalConfig.class);
            entity = entity.CreateEntity(true);
            entity.setMallid(request.getMallID());

            // 检查同一商场下统计类型是否重复
            Criteria typeCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
            ReceiptGlobalConfig existingConfig = receiptGlobalConfigRepository.queryOne(typeCriteria);
            if (existingConfig != null) {
                entity.setId(existingConfig.getId());
            }
            
            defaualVal(entity);
            //修改或新增
            ReceiptGlobalConfig savedEntity = receiptGlobalConfigRepository.saveEntity(entity);
            if (savedEntity == null) {
                throw new BizException(0, "操作失败，请稍后重试！");
            }

            return true;
        } catch (Exception e) {
            logger.warn("保存全局配置异常", e);
            throw new BizException(0, "操作失败，请稍后重试！");
        }
    }

    /**
     * 获取全局配置
     */
    public GlobalConfigResponse getGlobalConfig(Long mallId) {
        try {
            // 构建查询条件
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId);

            // 查询配置
            ReceiptGlobalConfig config = receiptGlobalConfigRepository.queryOne(criteria);
            if (config == null) {
                return null;
            }

            // 转换为响应对象
            GlobalConfigResponse response = ModelConverterUtil.toVo(config, GlobalConfigResponse.class);
            return response;
        } catch (Exception e) {
            logger.warn("查询全局配置异常", e);
            return null;
        }
    }
}