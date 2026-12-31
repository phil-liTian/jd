package com.jd.mallcoo.common.core.userinfochangehistory;

import com.jd.mallcoo.crm.contract.response.dto.UserInfoChangeItemDTO;
import com.jd.mallcoo.crm.enums.*;
import org.springframework.util.StringUtils;

import java.util.Arrays;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 需要记录变更的字段
 *
 * @author yuanchengman
 * @date 2021-09-01
 */
public class UserInfoChangeFieldConfig {

    public static final LinkedHashMap<String, String> UserInfo_ChangeFieldMap = new LinkedHashMap<String, String>() {{
        put("user_name", "姓名");
        put("gender", "性别");
        put("age", "年龄");
        put("birthday", "生日");
        put("birth_year", "出生年");
        put("id_num", "身份证号");
        put("email", "邮箱");
        put("education", "学历");
        put("marital", "婚姻状况");
        put("has_children", "是否有子女");

        put("children_count", "子女个数");
        put("province_id", "省ID");
        put("province", "省");
        put("city_id", "市ID");
        put("city", "市");
        put("districts_id", "区ID");
        put("districts", "区");
        put("address", "详细地址");
        put("business", "职业");
        put("income", "收入");

        put("conveyance", "交通工具");
        put("wechat", "微信号");
        put("reference", "推荐人");
        put("invite_code", "授权码");
        put("hobby_list", "业余爱好");
        put("third_card_no", "第三方卡号");
        put("is_postal", "是否接受邮递");
        put("car_no", "车牌号");
        put("credentials_type", "证件类型");
        put("credentials", "证件号");

        put("child_birthday1", "子女生日1");
        put("child_birthday2", "子女生日2");
        put("child_birthday3", "子女生日3");
        put("focus_info_list", "关注信息");
        put("accept_info_type_list", "接受信息方式");
        put("shopping_interest_list", "购物喜好");
        put("active_interest_list", "活动喜好");
        put("remark1", "备注1");
        put("remark2", "备注2");
        put("remark3", "备注3");

        put("remark4", "备注4");
        put("remark5", "备注5");
        put("remark6", "备注6");
        put("remark7", "备注7");
        put("remark8", "备注8");
        put("remark9", "备注9");
        put("remark10", "备注10");
        put("remark11", "备注11");
        put("remark12", "备注12");
        put("remark13", "备注13");

        put("remark14", "备注14");
        put("remark15", "备注15");
        put("remark16", "备注16");
        put("remark17", "备注17");
        put("remark18", "备注18");
        put("remark19", "备注19");
        put("remark20", "备注20");

    }};

    public static final LinkedHashMap<String, String> UserInfo_SensitiveFieldMap = new LinkedHashMap<String, String>() {{
        put("user_name", "姓名");
        put("id_num", "身份证号");
        put("address", "详细地址");
        put("car_no", "车牌号");
        put("email", "邮箱");
    }};

    public static String autoFillValueDesc(String fieldName,String value)
    {
        if(!StringUtils.hasText(value)){
            return "";
        }
        
        try {
            switch (fieldName){
                case "gender":
                    value= CommonEnum.getEnum(Integer.valueOf(value), GenderEnum.class).getDesc();
                    break;
                case "education":
                    value=  EducationEnum.getEnum(Integer.valueOf(value)).getDesc();
                    break;
                case "marital":
                    value=  MaritalEnum.getEnum(Integer.valueOf(value)).getDesc();
                    break;
                case "has_children":
                    value=  HasChildrenEnum.getEnum(Integer.valueOf(value)).getDesc();
                    break;
                case "income":
                    value=  IncomeEnum.getEnum(Integer.valueOf(value)).getDesc();
                    break;
                case "conveyance":
                    value=  ConveyanceEnum.getEnum(Integer.valueOf(value)).getDesc();
                    break;
                case "is_postal":
                    value=  Integer.valueOf(value)==0?"":Integer.valueOf(value)==1?"否":"是";
                    break;
                case "credentials_type":
                    value=  CredentialTypeEnum.getEnum(Integer.valueOf(value)).getDesc();
                    break;
                case "hobby_list":
                    value = parseEnumListValues(value,HobbyEnum.class);
                    break;
                case "focus_info_list":
                    value = parseEnumListValues(value,FocusEnum.class);
                    break;
                case "accept_info_type_list":
                    value = parseEnumListValues(value,AcceptInfoTypeEnum.class);
                    break;
                case "shopping_interest_list":
                    value = parseEnumListValues(value,ShoppingInterestEnum.class);
                    break;
                case "active_interest_list":
                    value = parseEnumListValues(value,ActiveInterestEnum.class);
                    break;
                default:
                    break;
            }

        }catch (Exception exception){
            //失败后不做记录
            exception.printStackTrace();
        }

        return value;
    }

    private static <E extends Enum<E> & CommonEnum> String parseEnumListValues(String enumCodeListStr, Class<E> clazz) {

        if(!StringUtils.hasText(enumCodeListStr)){
            return enumCodeListStr;
        }
        try {
            List<Integer> codeList = Arrays.stream(enumCodeListStr.replaceAll("\\[|\\]", "").split(","))
                    .map(String::trim)
                    .filter(token -> !token.isEmpty())
                    .map(Integer::parseInt)
                    .collect(Collectors.toList());

            List<String> codeListStr = codeList.stream()
                    .map(code -> CommonEnum.getEnum(code, clazz).getDesc())
                    .collect(Collectors.toList());

            return String.join("、", codeListStr);
        }catch (Exception exception)
        {
            //失败后不做记录
            exception.printStackTrace();
        }

        return enumCodeListStr;
    }
}
