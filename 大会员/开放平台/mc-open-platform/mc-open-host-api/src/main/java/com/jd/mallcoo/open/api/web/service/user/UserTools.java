package com.jd.mallcoo.open.api.web.service.user;

import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;

/**
 * 用户工具类（对应 C# Mc.OpenPlatform.ClientApp.Business.UserTools）
 */
public final class UserTools {

    private UserTools() {
    }

    /**
     * 重置会员接口返回的Code[会员专用]
     */
    public static APIResponse resetMemberAPICode(int code, String message) {
        APIResponse result = new APIResponse();
        switch (code) {
            case 311:
                result.setCode(ClientCode.USER_IS_NULL.getCode());
                result.setMessage(ClientCode.USER_IS_NULL.getDescription());
                break;
            case 403:
                result.setCode(ClientCode.NOT_MEMBER.getCode());
                result.setMessage(ClientCode.NOT_MEMBER.getDescription());
                break;
            default:
                result.setCode(ClientCode.FAIL.getCode());
                result.setMessage(message);
                break;
        }
        return result;
    }

    /**
     * 重置用户接口返回的Code[用户专用]
     */
    public static APIResponse resetUserAPICode(int code, String message) {
        APIResponse result = new APIResponse();
        switch (code) {
            case 311:
                result.setCode(ClientCode.USER_IS_NULL.getCode());
                result.setMessage(ClientCode.USER_IS_NULL.getDescription());
                break;
            default:
                result.setCode(ClientCode.FAIL.getCode());
                result.setMessage(message);
                break;
        }
        return result;
    }

    /**
     * 重置会员异步开卡状态
     */
    public static APIResponse resetAsyncCreateCardState(int code, String message) {
        APIResponse result = new APIResponse();
        switch (code) {
            case 3:
                result.setCode(ClientCode.USER_UPGRADE_FAIL.getCode());
                result.setMessage(ClientCode.USER_UPGRADE_FAIL.getDescription());
                break;
            case 0:
                result.setCode(ClientCode.NOT_MEMBER.getCode());
                result.setMessage(ClientCode.NOT_MEMBER.getDescription());
                break;
            case 1:
                result.setCode(ClientCode.USER_IN_THE_UPGRADE.getCode());
                result.setMessage(ClientCode.USER_IN_THE_UPGRADE.getDescription());
                break;
            case 2:
                result.setCode(ClientCode.SUCCESS.getCode());
                result.setMessage(ClientCode.SUCCESS.getDescription());
                break;
            default:
                break;
        }
        return result;
    }

    /**
     * 生成外网头像地址
     */
    public static String generateAnExtranetAvatarAddress(String url) {
        if (url == null || url.isEmpty()) {
            return null;
        }
        if (url.contains("http://") || url.contains("https://")) {
            return url;
        }
        // C#: Mc.Web.Util.ImageUtility.GetPhotoByUrl(url)
        // Java: 复用项目内 ImageUtil 或直接返回 url（保持内网地址透传）
        return url;
    }
}
