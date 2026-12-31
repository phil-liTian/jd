package cn.mallcoo.ai.gateway.security;

import com.jd.mallcoo.mp.user.auth.AuthContext;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import jakarta.servlet.http.HttpServletRequest;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 从 mpuser 鉴权 ThreadLocal（LoginInterceptor 设置）+ 请求参数解析当前运营人员。
 *
 * <p>用法：Controller 注入后调用 {@link #resolve(HttpServletRequest)}，未登录返回 null。
 *
 * <p>dev 旁路模式（{@code mallcoo.auth.bypass.enabled=true}）下跳过 ThreadLocal，
 * 直接从配置读 operatorId/operatorName，dto 传 null（{@link cn.mallcoo.ai.gateway.controller.AuthController} 需兼容）。
 */
@Component
public class CurrentUserResolver {

    /** dev 认证旁路开关：true 时跳过 mpuser 鉴权，从配置读操作人 */
    @Value("${mallcoo.auth.bypass.enabled:false}")
    private boolean bypassAuth;

    /** 旁路时的假操作人 ID（仅 dev.properties 填值） */
    @Value("${mallcoo.auth.bypass.operator-id:}")
    private String bypassOperatorId;

    /** 旁路时的假操作人姓名（仅 dev.properties 填值） */
    @Value("${mallcoo.auth.bypass.operator-name:}")
    private String bypassOperatorName;

    public CurrentUser resolve(HttpServletRequest req) {
        // dev 旁路：跳过 AuthContextUtil，直接从配置读操作人
        if (bypassAuth) {
            Long mallId = resolveMallId(req, null);
            return new CurrentUser(bypassOperatorId, bypassOperatorName, mallId, null);
        }
        CMSUserDTO u = AuthContextUtil.getCurrentUser();
        if (u == null) {
            return null;
        }
        String operatorId = String.valueOf(u.getId());
        String operatorName = pickName(u);
        Long mallId = resolveMallId(req, u);
        return new CurrentUser(operatorId, operatorName, mallId, u);
    }

    private static String pickName(CMSUserDTO u) {
        String rn = u.getRealName();
        if (rn != null && !rn.isBlank()) {
            return rn;
        }
        String nm = u.getName();
        return nm == null ? "" : nm;
    }

    private static Long resolveMallId(HttpServletRequest req, CMSUserDTO u) {
        // 优先 URL 查询参数 mallID（Mallcoo SaaS 约定，路径常带 ?mallID=10008）
        String p = req.getParameter("mallID");
        if (p != null && !p.isBlank()) {
            try {
                return Long.parseLong(p.trim());
            } catch (NumberFormatException ignored) {
                // 非数字，降级走下一级
            }
        }
        // 旁路模式无 CMSUserDTO，mallId 只能从 URL 参数取
        if (u == null) {
            return null;
        }
        // 其次 LoginInterceptor 解析出的当前商场（请求参数/请求头）
        AuthContext ctx = AuthContextUtil.getContext();
        if (ctx != null && ctx.MallID != 0L) {
            return ctx.MallID;
        }
        // 最后用户关联商场列表首项（List<Long>，元素可能为 null）
        List<Long> list = u.getMallIdList();
        if (list != null && !list.isEmpty()) {
            Long first = list.get(0);
            if (first != null) {
                return first;
            }
        }
        return null;
    }
}
