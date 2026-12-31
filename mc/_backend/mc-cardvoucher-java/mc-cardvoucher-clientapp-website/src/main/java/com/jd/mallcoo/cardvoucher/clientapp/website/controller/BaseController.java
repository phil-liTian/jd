//package com.jd.mallcoo.cardvoucher.clientapp.website.controller;
//
//import com.jd.mallcoo.user.login.LoginUtil;
//import io.swagger.v3.oas.annotations.tags.Tag;
//import jakarta.servlet.http.Cookie;
//import jakarta.servlet.http.HttpServletRequest;
//import org.springframework.stereotype.Controller;
//import org.springframework.web.bind.annotation.RequestMapping;
//import org.springframework.web.context.request.RequestContextHolder;
//import org.springframework.web.context.request.ServletRequestAttributes;
//
//import java.io.UnsupportedEncodingException;
//
///**
// * 基础控制器
// * 为Web页面Controller提供基础功能
// * 对应C#: Mc.CardVoucher.ClientApp.WebSite.Controllers.BaseController
// * @author mallcoo
// */
//@Controller
//@RequestMapping("/")
//@Tag(name = "基础控制器", description = "基础控制器")
//public class BaseController {
//
//    /**
//     * Cookie分隔符
//     */
//    private static final char[] COOKIE_SPLIT = new char[]{','};
//
//
//
//    /**
//     * 获取当前登录用户ID（别名方法）
//     * @return 用户ID
//     */
//    protected Long getUserId() {
//        return LoginUtil.getUserId();
//    }
//
//
////    /**
////     * 生成微信JS-SDK权限配置
////     * 对应C#: BaseController.GetWxConfig_Async()
////     * @param url 请求页面url
////     * @return 微信配置参数
////     */
////    protected Map<String, String> getWxConfigAsync(String url) {
////        Map<String, String> parameters = new HashMap<>();
////
////        if (url == null || url.isEmpty()) {
////            return parameters;
////        }
////
////        //  调用OPService获取微信配置
////        // 1. 创建SigParamsPostRequest
////        // 2. 设置MallID, SigUrl
////        // 3. 调用opServiceClient.getSigParams(req)
////        // 4. 将结果放入parameters
////
////        return parameters;
////    }
//
//    /**
//     * 跳转到错误页面
//     * 对应C#: BaseController.GotoError()
//     * @param msg 错误消息
//     * @param callBackUrl 回调URL
//     * @return 重定向URL
//     */
//    protected String gotoError(String msg, String callBackUrl) {
//        if (msg == null || msg.isEmpty()) {
//            msg = "未知错误";
//        }
//        
//        if (callBackUrl == null || callBackUrl.isEmpty()) {
//            //  获取站点域名和商场ID构建回调URL（不处理）
//            callBackUrl = "/";
//        }
//        
//        try {
//            String redirectUrl = String.format("/error?msg=%s&callbackUrl=%s", 
//                    java.net.URLEncoder.encode(msg, "UTF-8"),
//                    java.net.URLEncoder.encode(callBackUrl, "UTF-8"));
//            return "redirect:" + redirectUrl;
//        } catch (UnsupportedEncodingException e) {
//            return "redirect:/error?msg=" + msg;
//        }
//    }
//
//    /**
//     * 跳转到错误页面（简化版）
//     * @param msg 错误消息
//     * @return 重定向URL
//     */
//    protected String gotoError(String msg) {
//        return gotoError(msg, "");
//    }
//
//    /**
//     * 获取当前HttpServletRequest
//     * @return HttpServletRequest
//     */
//    protected HttpServletRequest getRequest() {
//        return ((ServletRequestAttributes) RequestContextHolder.getRequestAttributes()).getRequest();
//    }
//
//    /**
//     * 从Cookie中获取值
//     * @param request 请求
//     * @param name Cookie名称
//     * @return Cookie值
//     */
//    protected String getCookieValue(HttpServletRequest request, String name) {
//        if (request.getCookies() != null) {
//            for (Cookie cookie : request.getCookies()) {
//                if (cookie.getName().equals(name)) {
//                    return cookie.getValue();
//                }
//            }
//        }
//        return null;
//    }
//}
