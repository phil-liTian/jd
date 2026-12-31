package com.jdd.mallcoo.crm.risk.control.mp.config;

import com.jdd.mallcoo.crm.risk.control.mp.service.common.*;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.impl.*;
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
    public ShopDataService shopDataService() {
        return new ShopDataServiceV3Impl();
    }

    @Bean
    public CategoryDataService categoryDataService() {
        return new CategoryDataServiceV3Impl();
    }

    @Bean
    public UserDataService userDataService() {
        return new UserDataServiceV3Impl();
    }

    @Bean
    public RiskBonusDataService riskBonusDataService() {
        return new RiskBonusDataServiceV3Impl();
    }

    @Bean
    public ProjectDataService projectDataService() {
        return new ProjectDataServiceV3Impl();
    }
}
