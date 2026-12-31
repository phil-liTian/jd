package com.jd.mallcoo.crm.web.interceptors;

import com.google.common.base.Strings;
import com.google.common.primitives.Longs;
import com.jd.mallcoo.crm.common.utils.EncryptUtil;
import com.jd.mallcoo.crm.enums.CodeEnum;
import com.jd.mallcoo.crm.pojo.AppKey;
import com.jd.mallcoo.crm.service.AppKeyService;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.ErrorDataType;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.io.IOUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.web.servlet.handler.HandlerInterceptorAdapter;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.PrintWriter;
import java.nio.charset.StandardCharsets;

/**
 * @author zzc
 * 验签
 */
@Component
public class CheckKeyAuthInterceptor extends HandlerInterceptorAdapter {

    private static final String PUBLIC_KEY = "PublicKey";
    private static final String SIGN = "Sign";
    private static final String TIMESTAMP = "TimeStamp";
    private static final long OFFSET = 1800;

    @Autowired
    private AppKeyService appKeyService;

    @Override
    public boolean preHandle(HttpServletRequest request, HttpServletResponse response, Object handler) throws Exception {
        String publicKey = request.getHeader(PUBLIC_KEY);
        String sign = request.getHeader(SIGN);
        String timestampStr = request.getHeader(TIMESTAMP);
        String requestJson = IOUtils.toString(request.getInputStream(), StandardCharsets.UTF_8);
        if (Strings.isNullOrEmpty(publicKey) || Strings.isNullOrEmpty(sign) || Strings.isNullOrEmpty(timestampStr)) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(CodeEnum.ParamsError.getCode(), CodeEnum.ParamsError.getDesc());
            handleJson(response, resultVO);
            return false;
        }
        AppKey appKey = appKeyService.getByPublicKey(publicKey);
        if (appKey == null) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(CodeEnum.SIGN_ERR.getCode(), CodeEnum.SIGN_ERR.getDesc());
            handleJson(response, resultVO);
            return false;
        }
        Long timestamp = Longs.tryParse(timestampStr);
        if (timestamp != null) {
            if (!validateTimestamp(timestamp, OFFSET)) {
                ResultVO<ErrorDataType> resultVO = new ResultVO<>(CodeEnum.REQUEST_EXPIRE.getCode(), CodeEnum.REQUEST_EXPIRE.getDesc());
                handleJson(response, resultVO);
                return false;
            }
        } else {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(CodeEnum.REQUEST_EXPIRE.getCode(), CodeEnum.REQUEST_EXPIRE.getDesc());
            handleJson(response, resultVO);
            return false;
        }
        String encryptStr = "{PublicKey:" + appKey.getPublicKey() + ",TimeStamp:" + timestampStr + ",Data:" + requestJson + ",PrivateKey:" + appKey.getPrivateKey() + "}";
        String signLocal = EncryptUtil.md5EncryptTo16(encryptStr);
        if (!sign.equalsIgnoreCase(signLocal)) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(CodeEnum.SIGN_ERR.getCode(), CodeEnum.SIGN_ERR.getDesc());
            handleJson(response, resultVO);
            return false;
        }
        response.setContentType("application/json; charset=utf-8");
        return super.preHandle(request, response, handler);
    }

    private boolean validateTimestamp(long timestamp, long offset) {
        long timestampNow = System.currentTimeMillis() / 1000;
        if (timestampNow > (timestamp - offset) && timestampNow < (timestamp + offset)) {
            return true;
        } else {
            return false;
        }
    }

    @Override
    public void afterCompletion(HttpServletRequest request, HttpServletResponse response, Object handler, Exception ex) throws Exception {
        super.afterCompletion(request, response, handler, ex);
    }

    private <T> void handleJson(HttpServletResponse response, ResultVO<T> resultVO) throws Exception {
        response.setContentType("application/json; charset=utf-8");
        PrintWriter writer = response.getWriter();
        writer.print(JsonUtil.serialize(resultVO));
        writer.close();
        response.flushBuffer();
    }
}
