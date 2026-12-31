package com.jd.mallcoo.mp.user.auth.filters;


import com.google.common.collect.ImmutableSet;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.AuthConst;
import com.jd.mallcoo.mp.user.auth.AuthContext;
import com.jd.mallcoo.mp.user.auth.AuthHelper;
import com.jd.mallcoo.mp.user.auth.client.proxy.AuthApiClientProxy;
import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PlatformDTO;
import com.jd.mallcoo.rpc.rest.entity.ErrorDataType;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
import org.springframework.web.servlet.handler.HandlerInterceptorAdapter;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.PrintWriter;
import java.util.Set;

/**
 * @author zzc
 */
@Component
public class LoginInterceptor extends HandlerInterceptorAdapter {
    @Autowired
    private AuthApiClientProxy clientProxy;

    @Value("${cloud.deploy:true}")
    private boolean cloudDeploy;
    @Value("${callCrm3:true}")
    private boolean callCrm3;

    private Set<Integer> useTypeSet = ImmutableSet.of(CMSUserType.ShopUser.getCode(), CMSUserType.MallUser.getCode(),
            CMSUserType.MallGroupUser.getCode());

    @Override
    public boolean preHandle(HttpServletRequest request, HttpServletResponse response, Object handler) throws Exception {
        long groupId = AuthHelper.parseGroupId(request);
        long mallId = AuthHelper.parseMallId(request);
        long shopId = AuthHelper.parseShopId(request);
        String token = AuthHelper.getToken(request);
        if (StringUtils.isBlank(token)) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.USER_TOKEN_ERROR, "请先登录MP后台");
            handleJson(response, resultVO);
            return false;
        }
        CMSUserDTO cmsUser = clientProxy.getUser(token);
        if (cmsUser == null) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.USER_NOT_EXIST, "该用户不存在");
            handleJson(response, resultVO);
            return false;
        }
//判断用户密码是否有效逻辑暂时去掉，需要明确调用的接口及契约
//        if (useTypeSet.contains(cmsUser.getUserType())) {
//            boolean valid = clientProxy.validatePassword(cmsUser);
//            if (!valid) {
//                ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.PASSWORD_ERROR, "请修改密码");
//                handleJson(response, resultVO);
//                return false;
//            }
//        }
        AuthContext context = AuthHelper.buildContext(request, cmsUser);
        if(!callCrm3){
            context.SubGroupID=context.GroupID;
            context.GroupID=0;
        }

        PlatformDTO platform = null;
        if (cloudDeploy && (groupId > 0 || mallId > 0 || shopId > 0)) {
            platform = clientProxy.getPlatformInfo(context.ShopID, context.MallID, context.GroupID);
            if (platform != null) {
                context.MallName = platform.getMallName();
                context.ShopName = platform.getShopName();
                context.GroupName = platform.getGroupName();
            }
            if (groupId == 0) {
                if (!platform.isMallEffective()) {
                    ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.MALL_EXPIRE, String.format("商场%d过期", context.MallID));
                    handleJson(response, resultVO);
                    return false;
                }
                if (!platform.isShopEffective()) {
                    ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.SHOP_EXPIRE, String.format("店铺%d过期", context.ShopID));
                    handleJson(response, resultVO);
                    return false;
                }
            }
        }
        if (context.IsGroupPlatform && context.GroupID!=0 &&!AuthHelper.checkGroupPermission(cmsUser, context.GroupID)) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.NOT_GROUP_PERMISSION, String.format("您未开通集团%d的权限", context.GroupID));
            handleJson(response, resultVO);
            return false;
        }
//        if (context.IsGroupPlatform && context.SubGroupID!=0 &&!AuthHelper.checkSubGroupPermission(cmsUser, context.SubGroupID)) {
//            ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.NOT_GROUP_PERMISSION, String.format("您未开通子集团%d的权限", context.SubGroupID));
//            handleJson(response, resultVO);
//            return false;
//        }

        if (context.IsMallPlatform && !AuthHelper.checkMallPermission(cmsUser, context.MallID)) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.NOT_PROJECT_PERMISSION, String.format("您未开通商场%d的权限", context.MallID));
            handleJson(response, resultVO);
            return false;
        }
        if (context.IsShopPlatform && !AuthHelper.checkShopPermission(cmsUser, context.ShopID, platform)) {
            ResultVO<ErrorDataType> resultVO = new ResultVO<>(AuthConst.NOT_SHOP_PERMISSION, String.format("您未开店铺%d的权限", context.ShopID));
            handleJson(response, resultVO);
            return false;
        }
        AuthContextUtil.setContext(context);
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
