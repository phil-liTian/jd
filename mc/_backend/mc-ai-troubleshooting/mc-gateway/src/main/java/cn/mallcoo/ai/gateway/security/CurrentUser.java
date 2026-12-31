package cn.mallcoo.ai.gateway.security;

import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;

/**
 * 当前登录运营人员的解析结果。
 *
 * <p>operatorId 取 CMSUserDTO.id（long→String），作为各用户相关表的归属键；
 * mallId 取值优先级：URL 参数 mallID → AuthContext.MallID → 用户 mallIdList 首项 → 空。
 */
public record CurrentUser(String operatorId, String operatorName, Long mallId, CMSUserDTO dto) {
}
