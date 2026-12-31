package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.dto.ChannelExtendInfo;
import com.jd.mallcoo.tuan.api.contract.request.QueryEnterpriseConfigRequest;
import com.jd.mallcoo.tuan.api.contract.response.QueryEnterpriseConfigResponse;
import com.jd.mallcoo.tuan.api.core.repository.mongo.EnterpriseConfigRepository;
import com.jd.mallcoo.tuan.api.core.repository.mongo.EnterpriseConfigRuleRepository;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.enums.GoodsJoinType;
import com.jd.mallcoo.tuan.common.enums.PageLocationType;
import com.jd.mallcoo.tuan.common.enums.PeriodType;
import com.jd.mallcoo.tuan.common.exception.BizException;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

@Service
public class EnterpriseService {

    @Value("${EnterpriseBusinessCode:0}")
    private Integer EnterpriseBusinessCode;
    @Autowired
    private EnterpriseConfigRepository enterpriseConfigRep;
    @Autowired
    private EnterpriseConfigRuleRepository enterpriseConfigRuleRep;

    /**
     * 查询企业配置
     *
     * @param request 查询请求参数
     * @return 查询企业配置响应
     */
    public ResultVO<QueryEnterpriseConfigResponse> queryEnterpriseConfig(QueryEnterpriseConfigRequest request) {
        if (request.getMallId() <= 0 || request.getTuanId() <= 0 || request.getPageLocation() == PageLocationType.None.getCode()) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR);
        }

        QueryEnterpriseConfigResponse responseData = new QueryEnterpriseConfigResponse();
        EnterpriseConfig enterpriseConfig = null;
        // 获取设置指定商品的规则
        var rule = enterpriseConfigRuleRep.getEffectRuleByTuanId(request.getMallId(), request.getTuanId());
        if (rule != null && rule.getId() > 0) {
            enterpriseConfig = enterpriseConfigRep.getConfig(request.getMallId(), rule.getBusinessConfigId(), GoodsJoinType.None.getCode());
        }

        if (checkAvailability(enterpriseConfig, request.getPageLocation())) {
            responseData.setBusinessConfigId(enterpriseConfig.getBusinessConfigId());
            responseData.setBusinessCode(EnterpriseBusinessCode);

            ChannelExtendInfo extend = new ChannelExtendInfo();
            extend.setMainTitle(enterpriseConfig.getMainTitle() != null ? enterpriseConfig.getMainTitle() : "");
            extend.setSubTitle(enterpriseConfig.getSubTitle() != null ? enterpriseConfig.getSubTitle() : "");
            responseData.setExtend(extend);

            return ResultVOUtil.success(responseData);
        }

        // 获取全部团购参与配置
        enterpriseConfig = enterpriseConfigRep.getAllTuanConfig(request.getMallId(), request.getPageLocation());
        // 展示入口
        if (enterpriseConfig != null) {
            responseData.setBusinessConfigId(enterpriseConfig.getBusinessConfigId());
            responseData.setBusinessCode(EnterpriseBusinessCode);

            ChannelExtendInfo extend = new ChannelExtendInfo();
            extend.setMainTitle(enterpriseConfig.getMainTitle() != null ? enterpriseConfig.getMainTitle() : "");
            extend.setSubTitle(enterpriseConfig.getSubTitle() != null ? enterpriseConfig.getSubTitle() : "");
            responseData.setExtend(extend);
        }
        return ResultVOUtil.success(responseData);
    }

    /**
     * 验证有效性
     * @param config 企业配置
     * @param type 页面位置类型
     * @return 是否有效
     */
    private boolean checkAvailability(EnterpriseConfig config, Integer type) {
        LocalDateTime now = LocalDateTime.now();
        // 校验时间是否有效以及展示入口
        return config != null && config.getAllowShowPages().contains(type) &&
                (config.getPeriodType() == PeriodType.LongTerm.getCode() ||
                        (config.getShowBeginTime().isBefore(now) && config.getShowEndTime().isAfter(now)));
    }
}
