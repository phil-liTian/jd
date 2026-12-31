package com.jd.mallcoo.cardvoucher.taskservice.core;

import com.jd.mallcoo.cardvoucher.client.auth.AuthClient;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.taskservice.config.ServiceConfig;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * 认证通用类
 * <p>
 * 对应 C#: AuthCommon
 * </p>
 */
@Slf4j
@Component
public class AuthCommon {



    @Autowired
    private ServiceConfig serviceConfig;

    //  需要注入AuthService客户端
     @Autowired
     private AuthClient authApiClient;

    /**
     * 验证用户是否有导出敏感数据的权限
     *
     * @param userID 导出操作的用户ID
     * @return Tuple<是否有权限, 错误信息>
     */
    public Tuple<Boolean,String> sensitiveDataExportCheck(Long userID) {
        String errMsg = "";
        boolean haveSensitiveDataExport = false;

        try {
            // 临时返回false
            Integer siteId = Integer.valueOf(serviceConfig.getMpStandardEditionSiteID());
            ResultVO<Boolean> res = authApiClient.appointHavePermission(
                    userID,
                    serviceConfig.getSensitiveDataExportPermission(),
                    siteId
            );
            haveSensitiveDataExport=Boolean.TRUE.equals(res.data);
            log.warn("AuthCommon.sensitiveDataExportCheck: 认证服务客户端未完全实现");
            haveSensitiveDataExport = false;

        } catch (Exception ex) {
            errMsg = String.format("验证用户权限异常（%s）", ex.getMessage());
            log.error("SensitiveDataExportCheck error", ex);
        }

        return new Tuple(haveSensitiveDataExport, errMsg);
    }

    /**
     * 根据用户ID获取其对应的后台用户信息
     *
     * @param userID 用户ID
     * @return 后台用户信息
     */
    public CMSUserDTO getCmsUserById(Long userID) {
        // 临时返回null
        ResultVO<CMSUserDTO> res = (ResultVO<CMSUserDTO>) authApiClient.getCmsUserByID(userID);
        log.warn("AuthCommon.getCmsUserById: 认证服务客户端未完全实现");
        return res.data;
    }


}
