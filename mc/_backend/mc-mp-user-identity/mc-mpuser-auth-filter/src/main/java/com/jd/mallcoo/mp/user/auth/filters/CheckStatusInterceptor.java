package com.jd.mallcoo.mp.user.auth.filters;


import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.AuthConst;
import com.jd.mallcoo.mp.user.auth.AuthHelper;
import com.jd.mallcoo.mp.user.auth.client.proxy.AuthApiClientProxy;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.PlatformDTO;
import com.jd.mallcoo.rpc.rest.entity.ErrorDataType;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.web.method.HandlerMethod;
import org.springframework.web.servlet.handler.HandlerInterceptorAdapter;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.PrintWriter;

@Component
public class CheckStatusInterceptor extends HandlerInterceptorAdapter {
    @Autowired
    private AuthApiClientProxy clientProxy;

    @Override
    public boolean preHandle(HttpServletRequest request, HttpServletResponse response, Object handler) throws Exception {

        if (handler instanceof HandlerMethod) {
            HandlerMethod handlerMethod = (HandlerMethod) handler;
            var ignoreCheck = handlerMethod.hasMethodAnnotation(IgnoreCheckStatus.class);
            if (ignoreCheck) {
                return super.preHandle(request, response, handler);
            }
        }
        var context = AuthContextUtil.getContext();
        if (context.GroupID == 0 && context.MallID == 0 && context.ShopID == 0) {
            return super.preHandle(request, response, handler);
        }
        PlatformDTO platform = clientProxy.getPlatformInfo(context.ShopID, context.MallID, context.GroupID);
        if (platform == null) {
            return super.preHandle(request, response, handler);
        }
        context.MallName = StringUtils.isNotBlank(platform.getMallName()) ? platform.getMallName() : StringUtils.EMPTY;
        context.ShopName = StringUtils.isNotBlank(platform.getShopName()) ? platform.getShopName() : StringUtils.EMPTY;
        context.GroupName = StringUtils.isNotBlank(platform.getGroupName()) ? platform.getGroupName() : StringUtils.EMPTY;
        if (context.IsMallPlatform && !platform.isMallEffective()) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.MALL_EXPIRE, String.format("商场【(%d)%s】过期", context.MallID, context.MallName));
            handleJson(response, resultVO);
            return false;
        }
        if (context.IsShopPlatform) {
            if (!platform.isShopEffective()) {
                ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.SHOP_EXPIRE, String.format("店铺【(%d)%s】过期", context.ShopID, context.ShopName));
                handleJson(response, resultVO);
                return false;
            }
            if (!platform.isMallEffective()) {
                ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.MALL_EXPIRE, String.format("商场【(%d)%s】过期", context.MallID, context.MallName));
                handleJson(response, resultVO);
                return false;
            }
        }
        if (context.IsGroupPlatform && context.GroupID != 0 && !AuthHelper.checkGroupPermission(context.CMSUser, context.GroupID)) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.NOT_GROUP_PERMISSION, String.format("您未开通集团【(%d)%s】的权限", context.GroupID, context.GroupName));
            handleJson(response, resultVO);
            return false;
        }
        if (context.IsMallPlatform && !AuthHelper.checkMallPermission(context.CMSUser, context.MallID)) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.NOT_PROJECT_PERMISSION, String.format("您未开通商场【(%d)%s】的权限", context.MallID, context.MallName));
            handleJson(response, resultVO);
            return false;
        }
        if (context.IsShopPlatform && !AuthHelper.checkShopPermission(context.CMSUser, context.ShopID, platform)) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.NOT_SHOP_PERMISSION, String.format("您未开店铺【(%d)%s】的权限", context.ShopID, context.ShopName));
            handleJson(response, resultVO);
            return false;
        }
//        if (context.MallID > 0) {
//            var maintenanceResult = clientProxy.getMaintenanceByMallId(context.MallID);
//            if (!maintenanceResult) {
//                ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.MALL_EXPIRE, "您的系统维保服务已到期,请立即联系客户经理续保");
//                handleJson(response, resultVO);
//                return false;
//            }
//        }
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
