package com.jd.mallcoo.open.api.web.controllers;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.web.context.request.RequestContextHolder;
import org.springframework.web.context.request.ServletRequestAttributes;

import javax.servlet.http.HttpServletRequest;

/**
 * 基础控制器
 * @author fanweihua3
 */
public class BaseController {

    protected static final Logger logger = LoggerFactory.getLogger(BaseController.class);

    private static final String BASIC_INFO = "BasicInfo";

    /**
     * 获取基础信息
     * 从请求属性中获取（由认证过滤器设置）
     * @return BasicInfo
     */
    protected BasicInfo getBasicInfo() {
        try {

            var basicInfoStr = (String) MyThreadLocalHelper.get(BASIC_INFO);
            return JsonUtil.parseObject(basicInfoStr, BasicInfo.class);
        } catch (Exception e) {
            logger.error("获取BasicInfo失败", e);
            return null;
        }
    }
}
