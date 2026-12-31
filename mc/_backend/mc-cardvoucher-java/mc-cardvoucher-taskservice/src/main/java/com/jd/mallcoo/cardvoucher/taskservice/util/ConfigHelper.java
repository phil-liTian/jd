package com.jd.mallcoo.cardvoucher.taskservice.util;

import lombok.Data;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

/**
 * 配置帮助类
 * 对应原 C#: Mc.CardVoucher.TaskService.Util.ConfigHelper
 * 
 * 提供环境配置和系统配置访问
 * 
 * @author Migration Tool
 * @version 1.0.0
 * @since 2026-03-07
 */
@Component
@Data
public class ConfigHelper {

    /**
     * 环境类型
     * 0 = 生产环境
     * 1 = 预发布环境
     * 对应 C#: ConfigHelper.EnvironmentType
     */
    @Value("${environment.type:0}")
    private int environmentType;

    /**
     * 服务名称
     * 对应 C#: IniFileHelper.ReadFile("ServiceName")
     */
    @Value("${service.name:Mc.CardVoucher.TaskService}")
    private String serviceName;

    /**
     * 服务显示名称
     * 对应 C#: IniFileHelper.ReadFile("DisplayName")
     */
    @Value("${service.display-name:卡券任务服务}")
    private String displayName;

    @Value("${max_export_count}")
    private String maxExportCount;

    @Value("${single_query_count}")
    private String singleQueryCount;

    @Value("${upload_base_key}")
    private String uploadBaseKey;


    @Value("${coupon_mp_url}")
    private String couponMpUrl;


    @Value("${email_account}")
    private String emailAccount;

    /**
     * 获取环境类型
     * 
     * @return 环境类型 (0=生产, 1=预发布)
     */
    public int getEnvironmentType() {
        return environmentType;
    }

    /**
     * 获取服务名称
     * 
     * @return 服务名称
     */
    public String getServiceName() {
        return serviceName;
    }

    /**
     * 获取服务显示名称
     * 
     * @return 显示名称
     */
    public String getDisplayName() {
        return displayName;
    }

    /**
     * 是否是生产环境
     * 
     * @return true 如果是生产环境
     */
    public boolean isProduction() {
        return environmentType == 0;
    }

    /**
     * 是否是预发布环境
     * 
     * @return true 如果是预发布环境
     */
    public boolean isPreRelease() {
        return environmentType == 1;
    }
}
