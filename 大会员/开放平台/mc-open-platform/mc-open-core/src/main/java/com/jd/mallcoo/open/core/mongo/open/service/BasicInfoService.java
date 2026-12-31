package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.contract.openapi.pojo.ApiParamSim;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;

import java.lang.reflect.Method;
import java.text.MessageFormat;

/**
 * 开放平台 BasicInfo 基础数据处理
 */
@Service
public class BasicInfoService {

    private static final String BasicInfoPrefix = "BasicInfo_";
    private static final String BASIC_INFO = "BasicInfo";
    private static final String Updater = "开放平台({0})";

    private static final Logger logger = LoggerFactory.getLogger(BasicInfoService.class);

    /**
     * 校验配置的参数是否是BasicInfo公共参数
     */
    public boolean checkIsBasicInfo(ApiParamSim apiParamSim) {

        String name = apiParamSim.getName();
        return apiParamSim.getIsPublic() && name.startsWith(BasicInfoPrefix);
    }

    /**
     * BasicInfo参数取值
     */
    public Object convertPublicBasicInfo(BasicInfo basicInfo, ApiParamSim apiParamSim) {

        String name = apiParamSim.getName().substring(BasicInfoPrefix.length());

        // 后台接口可能需要更新人信息，这里取得是应用ID
        if (name.equals("Updater")) {
            var updater = MessageFormat.format(Updater, basicInfo.getAppID());
            return updater;
        }

        Method[] methods = basicInfo.getClass().getMethods();
        for (Method method : methods) {
            if (("get" + name).equalsIgnoreCase(method.getName())) {
                try {
                    return method.invoke(basicInfo);
                } catch (Exception e) {
                    logger.error("Exception", e);
                    throw new BizException(BizCodeEnum.DATA_FORMAT_ERROR);
                }
            }
        }
        return null;
    }

    /**
     * 获取应用基础信息
     *
     * @return
     */
    public BasicInfo getBasicInfo() {

        var basicInfoStr = (String) MyThreadLocalHelper.get(BASIC_INFO);
        return JsonUtil.parseObject(basicInfoStr, BasicInfo.class);
    }

}
