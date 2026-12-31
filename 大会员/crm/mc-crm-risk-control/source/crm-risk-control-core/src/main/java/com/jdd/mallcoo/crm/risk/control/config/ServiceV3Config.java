package com.jdd.mallcoo.crm.risk.control.config;

import com.jdd.mallcoo.crm.risk.control.service.common.RiskBonusDataService;
import com.jdd.mallcoo.crm.risk.control.service.common.UserDataService;
import com.jdd.mallcoo.crm.risk.control.service.common.impl.RiskBonusDataServiceV3Impl;
import com.jdd.mallcoo.crm.risk.control.service.common.impl.UserDataServiceV3Impl;
import com.jdd.mallcoo.risk.control.common.constant.BizConstant;
import org.springframework.boot.autoconfigure.condition.ConditionalOnProperty;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
@Configuration
@ConditionalOnProperty(prefix = "crm", name = "version", havingValue = BizConstant.CRM_V3)
public class ServiceV3Config {
    @Bean
    public UserDataService userDataService() {
        return new UserDataServiceV3Impl();
    }

    @Bean
    public RiskBonusDataService riskBonusDataService() {
        return new RiskBonusDataServiceV3Impl();
    }
}