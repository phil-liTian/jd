package com.jd.mallcoo.mp.user.auth;

import com.alibaba.fastjson.JSONObject;
import com.fasterxml.jackson.databind.JsonNode;
import com.google.common.base.Strings;
import com.google.common.collect.ImmutableSet;
import com.google.common.primitives.Longs;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.utils.AesUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PlatformDTO;
import org.apache.commons.codec.digest.DigestUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.util.CollectionUtils;

import javax.servlet.http.Cookie;
import javax.servlet.http.HttpServletRequest;
import java.io.IOException;
import java.util.Arrays;
import java.util.Locale;
import java.util.Optional;
import java.util.Set;


/**
 * @author zzc
 */
public class AuthHelper {

    private static final Set<Integer> useTypeSet = ImmutableSet.of(CMSUserType.MallUser.getCode(), CMSUserType.GroupMallUser.getCode(),
            CMSUserType.MallGroupUser.getCode(), CMSUserType.OperatingUser.getCode());

    private static String getTokenFromCookie(Cookie[] cookies) {
        String sessionStrFromCookie = Arrays.stream(cookies).filter(p -> p != null && AuthConst.SESSION_COOKIE_NAME.equals(p.getName())).map(p -> p.getValue())
                .findFirst().orElse("");
        if (StringUtils.isEmpty(sessionStrFromCookie)) {
            return null;
        }
        JsonNode jsonNode = parseSession(sessionStrFromCookie);
        String token = Optional.ofNullable(jsonNode).map(p -> p.get("Token")).filter(p -> p != null).map(p -> p.asText()).orElse(null);
        return token;
    }

    public static JsonNode parseSession(String sessionStrFromCookie) {
        String sessionStr = sessionStrFromCookie.substring(0, sessionStrFromCookie.length() - AuthConst.PASSWORD_LENGTH);
        String expectSign = sessionStrFromCookie.substring(sessionStrFromCookie.length() - AuthConst.PASSWORD_LENGTH);
        String md5HexStr = DigestUtils.md5Hex(sessionStr + AuthConst.SESSION_SIGN_KEY);
        String actualSign = md5HexStr.substring(8, 24).toUpperCase();
        if (!expectSign.equals(actualSign)) {
            return null;
        }
        String decryptStr = AesUtil.decryptCBC(sessionStr);
        JsonNode jsonNode = JsonUtil.parseJsonNode(decryptStr);
        return jsonNode;
    }

    public static String getToken(HttpServletRequest request) {
        if (request.getCookies() == null) {
            return "";
        }
        String token = getTokenFromCookie(request.getCookies());
        return token;
    }

    public static String getToken(Cookie[] cookies) {
        if (cookies == null) {
            return "";
        }
        String token = getTokenFromCookie(cookies);
        return token;
    }

    private static long parseLong(HttpServletRequest request, String param) {
        String str = request.getParameter(param);
        if (!Strings.isNullOrEmpty(str)) {
            Long mallId = Longs.tryParse(str);
            if (mallId != null && mallId > 0) {
                return mallId;
            }
        }
        return 0;
    }

    public static long parseGroupId(HttpServletRequest request) {
        long groupId = parseLong(request, "groupId");
        if (groupId > 0) {
            return groupId;
        }
        String strGroupId = request.getHeader("groupId");
        if (StringUtils.isNotBlank(strGroupId)) {
            return Long.parseLong(strGroupId.trim());
        }
        return 0;
    }

    public static long parseMallId(HttpServletRequest request) {
        long mallId = parseLong(request, "mallId");
        if (mallId > 0) {
            return mallId;
        }
        String strProjectId = request.getHeader("mallId");
        if (StringUtils.isNotBlank(strProjectId)) {
            return Long.parseLong(strProjectId.trim());
        }
        strProjectId = request.getParameter("mallId".toLowerCase(Locale.ROOT));
        if (StringUtils.isNotBlank(strProjectId)) {
            return Long.parseLong(strProjectId.trim());
        }
        return 0;
    }

    public static long parseShopId(HttpServletRequest request) {
        return parseLong(request, "shopId");
    }

    public static AuthContext buildContext(HttpServletRequest request, CMSUserDTO userDTO) throws IOException {
        AuthContext context = new AuthContext();
        context.CMSUser = userDTO;
        long groupId = parseGroupId(request);
        long mallId = parseMallId(request);
        long shopId = parseShopId(request);
        if (groupId > 0) {
            context.IsGroupPlatform = true;
            context.IsMallPlatform = false;
            context.IsShopPlatform = false;
            context.GroupID = groupId;
        }
        if (mallId > 0) {
            context.IsGroupPlatform = false;
            context.IsMallPlatform = true;
            context.IsShopPlatform = false;
            context.MallID = mallId;
        }
        if (shopId > 0) {
            context.IsGroupPlatform = false;
            context.IsMallPlatform = false;
            context.IsShopPlatform = true;
            context.ShopID = shopId;
            context.MallID = mallId;
        }
        var userType = userDTO.getUserType();
        if (!context.IsShopPlatform && !context.IsMallPlatform && !context.IsGroupPlatform) {
            if (userDTO.getUserType() == CMSUserType.MallGroupUser.getCode()) {
                if (!CollectionUtils.isEmpty(userDTO.getGroupIdList())) {
                    context.GroupID = userDTO.getGroupIdList().get(0);
                }
                context.IsGroupPlatform = true;
            }
            if (userType == CMSUserType.MallUser.getCode()) {
                if (!CollectionUtils.isEmpty(userDTO.getMallIdList())) {
                    context.MallID = userDTO.getMallIdList().get(0);
                }
                context.IsMallPlatform = true;
            }
            if (userType == CMSUserType.ShopUser.getCode()) {
                if (!CollectionUtils.isEmpty(userDTO.getMallIdList())) {
                    context.MallID = userDTO.getMallIdList().get(0);
                }
                if (!CollectionUtils.isEmpty(userDTO.getShopIDList())) {
                    context.ShopID = userDTO.getShopIDList().get(0);
                }
                context.IsShopPlatform = true;
            }
        }
        return context;
    }

    public static boolean checkGroupPermission(CMSUserDTO cmsUser, long groupId) {
        boolean flag = cmsUser.getUserType() == CMSUserType.InnerUser.getCode() ||
                (!CollectionUtils.isEmpty(cmsUser.getGroupIdList()) && cmsUser.getGroupIdList().contains(groupId));
        return flag;
    }

    public static boolean checkSubGroupPermission(CMSUserDTO cmsUser, long subGroupId) {
        boolean flag = cmsUser.getUserType() == CMSUserType.InnerUser.getCode() ||
                (!CollectionUtils.isEmpty(cmsUser.getSubGroupIDList()) && cmsUser.getSubGroupIDList().contains(subGroupId));
        return flag;
    }

    /**
     * 判断当前用户是否有权限操作相应商场
     *
     * @param cmsUser
     * @param mallId
     * @return
     */
    public static boolean checkMallPermission(CMSUserDTO cmsUser, long mallId) {
        boolean flag = cmsUser.getUserType() == CMSUserType.InnerUser.getCode() ||
                (!CollectionUtils.isEmpty(cmsUser.getMallIdList()) && cmsUser.getMallIdList().contains(mallId));
        return flag;
    }

    /**
     * @param cmsUser
     * @param shopId
     * @param platform
     * @return
     */
    public static boolean checkShopPermission(CMSUserDTO cmsUser, long shopId, PlatformDTO platform) {
        boolean flag = cmsUser.getUserType() == CMSUserType.InnerUser.getCode()
                || (!CollectionUtils.isEmpty(cmsUser.getShopIDList()) && cmsUser.getShopIDList().contains(shopId))
                || (useTypeSet.contains(cmsUser.getUserType()) && platform != null
                && cmsUser.getMallIdList() != null
                && cmsUser.getMallIdList().contains(platform.getMallID())
        );
        return flag;
    }
}
