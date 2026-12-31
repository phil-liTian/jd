package com.jd.mallcoo.mp.user.auth.filters;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.AuthConst;
import com.jd.mallcoo.mp.user.auth.AuthHelper;
import com.jd.mallcoo.mp.user.auth.client.proxy.AuthApiClientProxy;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.ErrorDataType;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.web.method.HandlerMethod;
import org.springframework.web.servlet.handler.HandlerInterceptorAdapter;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.PrintWriter;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/24 12:02
 */
@Component
public class UserPermissionInterceptor extends HandlerInterceptorAdapter {

   private static Logger logger = LoggerFactory.getLogger(UserPermissionInterceptor.class);

   @Autowired
   private AuthApiClientProxy clientProxy;

   @Override
   public boolean preHandle(HttpServletRequest request,
                            HttpServletResponse response, Object handler) throws Exception {
      // 请求的方法是否有注解
      boolean haveAnnotation = handler.getClass().isAssignableFrom(HandlerMethod.class);
      if (!haveAnnotation) {
         return super.preHandle(request, response, handler);
      }
      if (handler instanceof HandlerMethod) {
         HandlerMethod handlerMethod = (HandlerMethod) handler;
         CheckPermission checkPermission = handlerMethod.getMethodAnnotation(CheckPermission.class);
         if (checkPermission != null) {
            String[] permissions = checkPermission.value();
            if (permissions.length > 0) {
               CMSUserDTO user = AuthContextUtil.getCurrentUser();
               if (user == null) {
                  ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.USER_TOKEN_ERROR, "请先登录MP后台");
                  handleJson(response, resultVO);
                  return false;
               }
               String token = AuthHelper.getToken(request);
               String permissionNames = String.join(",", permissions);
               try {
                  boolean hasPermission = clientProxy.hasPermission(token, permissionNames,checkPermission.siteId());
                  if (!hasPermission) {
                     ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.NO_PERMISSION, "没有权限！");
                     handleJson(response, resultVO);
                     return false;
                  }
               } catch (Exception ex) {
                  logger.error("GetPermissionErr", ex);
                  ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.NO_PERMISSION, "没有权限！");
                  handleJson(response, resultVO);
                  return false;
               }
            }
         }
      }
      return super.preHandle(request, response, handler);
   }

   private static <T> void handleJson(HttpServletResponse response, ResultVO<T> resultVO) throws Exception {
      response.setContentType("application/json; charset=utf-8");
      PrintWriter writer = response.getWriter();
      writer.print(JsonUtil.serialize(resultVO));
      writer.close();
      response.flushBuffer();
   }

}
