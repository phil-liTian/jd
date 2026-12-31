package com.jdd.mallcoo.crm.risk.control.mp.config;

import com.jdd.mallcoo.crm.risk.control.mp.service.common.*;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.impl.*;
import com.jdd.mallcoo.risk.control.common.constant.BizConstant;
import org.springframework.boot.autoconfigure.condition.ConditionalOnProperty;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Configuration
@ConditionalOnProperty(prefix = "crm", name = "version", havingValue = BizConstant.CRM_V2)
public class ServiceV2Config {
    @Bean
    public ShopDataService shopDataService() {
        return new ShopDataServiceV2Impl();
    }

    @Bean
    public CategoryDataService categoryDataService() {
        return new CategoryDataServiceV2Impl();
    }

    @Bean
    public UserDataService userDataService() {
        return new UserDataServiceV2Impl();
    }

    @Bean
    public RiskBonusDataService riskBonusDataService() {
        return new RiskBonusDataServiceV2Impl();
    }

    @Bean
    public ProjectDataService projectDataService() {
        return new ProjectDataServiceV2Impl();
    }
}
