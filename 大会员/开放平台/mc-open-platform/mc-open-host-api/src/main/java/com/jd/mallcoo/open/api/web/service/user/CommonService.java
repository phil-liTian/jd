package com.jd.mallcoo.open.api.web.service.user;

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/**
 * 通用服务工具（对应 C# Mc.OpenPlatform.ClientApp.Service.Common.CommonService）
 */
public final class CommonService {

    private CommonService() {
    }

    private static final ObjectMapper MAPPER = new ObjectMapper();

    /**
     * UserInfo字段集合（全量）
     */
    public static final List<String> USER_INFO_FIELD_LIST_ALL = Arrays.asList(
            "UserName", "Gender", "Age", "Birthday", "IDNum", "Email", "Education", "Marital", "HasChildren", "ChildrenCount",
            "Address", "Business", "Income", "Conveyance", "Wechat", "Reference", "InviteCode", "HobbyList", "ThirdCardNo", "IsPostal",
            "FocusInfoList", "AcceptInfoTypeList", "ShoppingInterestList", "ActiveInterestList", "CarNO",
            "Remark1", "Remark2", "Remark3", "Remark4", "Remark5", "Remark6", "Remark7", "Remark8", "Remark9", "Remark10",
            "Remark11", "Remark12", "Remark13", "Remark14", "Remark15", "Remark16", "Remark17", "Remark18", "Remark19", "Remark20",
            "ProvincialAreas"
    );

    /**
     * 筛选不包含的字段
     */
    public static String getNoneContainsField(String userInfoJson) {
        if (userInfoJson == null || userInfoJson.isEmpty()) {
            return "";
        }
        StringBuilder noFields = new StringBuilder();
        try {
            JsonNode node = MAPPER.readTree(userInfoJson);
            List<String> fieldNames = new ArrayList<>();
            node.fieldNames().forEachRemaining(fieldNames::add);
            for (String name : fieldNames) {
                if (!USER_INFO_FIELD_LIST_ALL.contains(name)) {
                    noFields.append(name).append(",");
                }
            }
        } catch (Exception e) {
            return "";
        }
        if (noFields.length() > 0) {
            noFields.deleteCharAt(noFields.length() - 1);
        }
        return noFields.toString();
    }

    /**
     * 获取国际手机号区号
     */
    public static String getInternationalMobileCode(String mobile) {
        if (mobile == null || mobile.trim().isEmpty()) {
            return "";
        }
        if (!mobile.contains("-")) {
            return "";
        }
        try {
            return mobile.split("-")[0];
        } catch (Exception e) {
            return "";
        }
    }
}
