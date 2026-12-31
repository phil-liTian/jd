package com.jd.mallcoo.mp.mp.core.business.meituan;

import com.jd.mallcoo.mp.common.client.meituan.MeiTuanClient;
import com.jd.mallcoo.mp.common.client.meituan.dto.request.AppKeyRequest;
import com.jd.mallcoo.mp.common.client.meituan.dto.request.SessionAuthorizationRequest;
import com.jd.mallcoo.mp.common.client.meituan.dto.response.AppKeyModel;
import com.jd.mallcoo.mp.common.enums.meituan.MeituanStatus;
import com.jd.mallcoo.mp.mp.core.config.MeituanConfig;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.io.UnsupportedEncodingException;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;

/**
 * 美团业务类
 */
@Component
public class MeituanBusiness {

    @Autowired
    private MeiTuanClient meiTuanClient;

    @Autowired
    private MeituanConfig meituanConfig;

    /**
     * 生成美团授权URL
     *
     * @param mallID     商场ID
     * @param siteDomain 站点域名
     * @return 授权URL
     */
    public String getMeituanAuthUrl(Long mallID, String siteDomain) {
        String encodeRedirectUrl = urlEncode(getMeituanCallbackUrl(mallID, siteDomain));
        return MeituanConfig.MEITUAN_AUTH_URL
                + "?app_key=" + meituanConfig.getMeituanIsvAppKey()
                + "&state=" + MeituanConfig.STATE_KEY
                + "&redirect_url=" + encodeRedirectUrl;
    }

    /**
     * 获取授权信息
     *
     * @param mallID 商场ID
     * @return 授权信息视图模型
     */
    public MeituanAuthInfoViewModel getAuthInfo(Long mallID) {
        MeituanAuthInfoViewModel meituanViewModel = null;
        try {
            AppKeyRequest request = new AppKeyRequest();
            request.setMallID(mallID);

            ClientResponse<AppKeyModel> mtRes = meiTuanClient.getAppKey(request);

            AppKeyModel meiTuanAuthInfo = (mtRes != null 
                    && mtRes.getData() != null
                    && mtRes.getData().getStatus() == MeituanStatus.Normal.getValue())
                    ? mtRes.getData() : null;

            if (meiTuanAuthInfo != null) {
                boolean isExpired = meiTuanAuthInfo.getIsExpired() != null ? meiTuanAuthInfo.getIsExpired() : false;
                meituanViewModel = new MeituanAuthInfoViewModel();
                meituanViewModel.setBID(meiTuanAuthInfo.getBid() != null ? Long.valueOf(meiTuanAuthInfo.getBid()) : null);
                meituanViewModel.setAuthorized(true);
                meituanViewModel.setExpired(isExpired);
                meituanViewModel.setAboutToExpired(!isExpired && meiTuanAuthInfo.getRemainRefreshCount() < 3);
            }
        } catch (Exception e) {
            // 静默处理异常
        }

        if (meituanViewModel == null) {
            meituanViewModel = new MeituanAuthInfoViewModel();
        }

        if (meituanViewModel.isAuthorized()) {
            meituanViewModel.setStatusDescription("已绑定授权");
            if (meituanViewModel.isExpired()) {
                meituanViewModel.setStatusDescription("已过期");
                meituanViewModel.setStatusCss("background-color: #aaa !important;");
            } else if (meituanViewModel.isAboutToExpired()) {
                meituanViewModel.setStatusDescription("即将过期");
                meituanViewModel.setStatusCss("background-color: #fcb322 !important;");
            }
        }

        return meituanViewModel;
    }

    /**
     * 美团授权
     *
     * @param mallID     商场ID
     * @param authCode   授权码
     * @param redirectUrl 重定向URL
     * @return 错误信息，成功返回空字符串
     */
    public String authrizeMeituan(Long mallID, String authCode, String redirectUrl) {
        String msg = "";
        try {
            if (authCode == null || authCode.trim().isEmpty()) {
                return msg;
            }

            String encodedRedirectUrl = urlEncode(getMeituanCallbackUrl(mallID, redirectUrl));

            SessionAuthorizationRequest request = new SessionAuthorizationRequest();
            request.setMallID(mallID);
            request.setAuthCode(authCode);
            request.setRedirectUrl(encodedRedirectUrl);

            ClientResponse<Void> res = meiTuanClient.sessionAuthorization(request);
            if (res.getCode() != 1) {
                msg = res.getMessage();
            }
        } catch (Exception ex) {
            msg = ex.getMessage();
        }

        return msg;
    }

    /**
     * 生成美团回调URL
     *
     * @param mallID     商场ID
     * @param siteDomain 站点域名
     * @return 回调URL
     */
    public String getMeituanCallbackUrl(Long mallID, String siteDomain) {
        return siteDomain + "Weixin/WeixinEmpower/?mallID=" + mallID + "&groupID=4&meituan_callback=";
    }

    /**
     * URL编码辅助方法
     *
     * @param value 待编码的字符串
     * @return 编码后的字符串
     */
    private String urlEncode(String value) {
        try {
            return URLEncoder.encode(value, StandardCharsets.UTF_8.name());
        } catch (UnsupportedEncodingException e) {
            // UTF-8 总是支持的，不会发生此异常
            return value;
        }
    }

    /**
     * 美团授权信息视图模型
     */
    public static class MeituanAuthInfoViewModel {
        private Long BID;
        private boolean isAuthorized;
        private boolean isExpired;
        private boolean isAboutToExpired;
        private String statusDescription;
        private String statusCss;

        public Long getBID() {
            return BID;
        }

        public void setBID(Long BID) {
            this.BID = BID;
        }

        public boolean isAuthorized() {
            return isAuthorized;
        }

        public void setAuthorized(boolean authorized) {
            isAuthorized = authorized;
        }

        public boolean isExpired() {
            return isExpired;
        }

        public void setExpired(boolean expired) {
            isExpired = expired;
        }

        public boolean isAboutToExpired() {
            return isAboutToExpired;
        }

        public void setAboutToExpired(boolean aboutToExpired) {
            isAboutToExpired = aboutToExpired;
        }

        public String getStatusDescription() {
            return statusDescription;
        }

        public void setStatusDescription(String statusDescription) {
            this.statusDescription = statusDescription;
        }

        public String getStatusCss() {
            return statusCss;
        }

        public void setStatusCss(String statusCss) {
            this.statusCss = statusCss;
        }
    }
}
