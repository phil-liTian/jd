package com.jd.mallcoo.mp.user.auth.filters;


import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.AuthConst;
import com.jd.mallcoo.mp.user.auth.AuthContext;
import com.jd.mallcoo.mp.user.auth.AuthHelper;
import com.jd.mallcoo.mp.user.auth.client.proxy.AuthApiClientProxy;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.ErrorDataType;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.web.servlet.handler.HandlerInterceptorAdapter;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.PrintWriter;

/**
 * @author zzc
 */
@Component
public class LoginInterceptor extends HandlerInterceptorAdapter {
    @Autowired
    private AuthApiClientProxy clientProxy;

    @Override
    public boolean preHandle(HttpServletRequest request, HttpServletResponse response, Object handler) throws Exception {
        String token = AuthHelper.getToken(request);
        if (StringUtils.isBlank(token)) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.USER_TOKEN_ERROR, "请先登录MP后台");
            handleJson(response, resultVO);
            return false;
        }
        CMSUserDTO cmsUser = clientProxy.getUser(token);
        if (cmsUser == null) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.USER_NOT_EXIST, "用户已失效，请重新登录");
            handleJson(response, resultVO);
            return false;
        }
        AuthContext context = AuthHelper.buildContext(request, cmsUser);
        context.token = token;
        AuthContextUtil.setContext(context);

        //添加销控参数
        if (cmsUser.getUserType() != 1) {
            request.setAttribute("Mallcoo-MallID", context.MallID);
            request.setAttribute("Mallcoo-GroupID", context.GroupID);
            request.setAttribute("Mallcoo-ProjectID", request.getHeader("Mallcoo-BI-ProjectID"));
        }

        return super.preHandle(request, response, handler);
    }

    private static <T> void handleJson(HttpServletResponse response, ResultVO<T> resultVO) throws Exception {
        response.setCharacterEncoding("UTF-8");
        response.setContentType("application/json; charset=utf-8");
        PrintWriter writer = response.getWriter();
        writer.print(JsonUtil.serialize(resultVO));
        writer.close();
        response.flushBuffer();
    }

    @Override
    public void afterCompletion(HttpServletRequest request, HttpServletResponse response, Object handler, Exception ex) throws Exception {
        AuthContextUtil.remove();
        super.afterCompletion(request, response, handler, ex);
    }
}
