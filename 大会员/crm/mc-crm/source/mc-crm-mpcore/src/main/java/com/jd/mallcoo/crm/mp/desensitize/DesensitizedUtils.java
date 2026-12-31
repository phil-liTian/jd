package com.jd.mallcoo.crm.mp.desensitize;

import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import org.apache.commons.lang3.StringUtils;

/**
 * @author yuanchengman
 * @date 2021-01-25
 */
public class DesensitizedUtils {

    public static String desensivize(SensitiveTypeEnum type, String value) {
        switch (type) {
            case CHINESE_NAME: {
                return DesensitizedUtils.chineseName(value);
            }
            case ID_CARD: {
                return DesensitizedUtils.idCardNum(value);
            }
            case FIXED_PHONE: {
                return DesensitizedUtils.fixedPhone(value);
            }
            case MOBILE_PHONE: {
                return DesensitizedUtils.mobilePhone(value);
            }
            case ADDRESS: {
                return DesensitizedUtils.address(value, 3);
            }
            case EMAIL: {
                return DesensitizedUtils.email(value);
            }
            case BANK_CARD: {
                return DesensitizedUtils.bankCard(value);
            }
            case CAR_NUMBER:{
                return DesensitizedUtils.carNumber(value);

            }
            default:
                return value;
        }
    }

    /**
     * 【中文姓名】只显示第一个汉字，其他隐藏为2个星号，比如：李**
     *
     * @param fullName
     * @return
     */
    public static String chineseName(String fullName) {
        if (StringUtils.isBlank(fullName)) {
            return "";
        }
        String name = StringUtils.left(fullName, 1);
        return StringUtils.rightPad(name, StringUtils.length(fullName), "*");
    }

    /**
     * 【身份证号】显示前三位和最后四位，其他隐藏。共计18位或者15位，比如：500**********1234
     *
     * @param id
     * @return
     */
    public static String idCardNum(String id) {
        if (StringUtils.isBlank(id)) {
            return "";
        }
        if (StringUtils.length(id) <= 7) {
            return id;
        }
        return StringUtils.left(id, 3).concat(StringUtils.removeStart(StringUtils.leftPad(StringUtils.right(id, 4), StringUtils.length(id), "*"), "***"));
    }

    /**
     * 【固定电话】 后四位，其他隐藏，比如1234
     *
     * @param num
     * @return
     */
    public static String fixedPhone(String num) {
        if (StringUtils.isBlank(num)) {
            return "";
        }
        return StringUtils.leftPad(StringUtils.right(num, 4), StringUtils.length(num), "*");
    }

    /**
     * 【手机号码】前三位，后两位，其他隐藏，比如135******10
     *
     * @param num
     * @return
     */
    public static String mobilePhone(String num) {
        if (StringUtils.isBlank(num)) {
            return "";
        }
        return StringUtils.left(num, 3).concat(StringUtils.removeStart(StringUtils.leftPad(StringUtils.right(num, 4), StringUtils.length(num), "*"), "***"));
    }

    /**
     * 【地址】只显示到地区，不显示详细地址，比如：北京市海淀区****
     *
     * @param address
     * @param displaySize 展示长度
     * @return
     */
    public static String address(String address, int displaySize) {
        if (StringUtils.isBlank(address)) {
            return "";
        }
        int length = StringUtils.length(address);
        return StringUtils.rightPad(StringUtils.left(address, displaySize), length, "*");
    }

    /**
     * <h3>电子邮箱脱敏。</h3>
     * 邮箱前缀显示前三个字符，若前缀不足3个字符，则默认在其后追加三个星号。
     * 若前缀超过3个字符，从第4个字符开始，用星号代替；@及后面的地址显示，比如：abc**@126.com。
     *
     * @param email
     * @return
     */
    public static String email(String email) {
        if (StringUtils.isBlank(email)) {
            return "";
        }
        int index = StringUtils.indexOf(email, "@");
        if (index <= 3) {
            return StringUtils.rightPad(StringUtils.left(email, index), index + 3, "*").concat(StringUtils.mid(email, index, StringUtils.length(email)));
        } else {
            return StringUtils.rightPad(StringUtils.left(email, 3), index, "*").concat(StringUtils.mid(email, index, StringUtils.length(email)));
        }
    }

    /**
     * 【银行卡号】前六位，后四位，其他用星号隐藏每位1个星号，比如：6222600**********1234>
     *
     * @param cardNum
     * @return
     */
    public static String bankCard(String cardNum) {
        if (StringUtils.isBlank(cardNum)) {
            return "";
        }
        return StringUtils.left(cardNum, 6).concat(StringUtils.removeStart(StringUtils.leftPad(StringUtils.right(cardNum, 4), StringUtils.length(cardNum), "*"), "******"));
    }

    /**
     * 【密码】密码的全部字符都用*代替，比如：******
     *
     * @param password
     * @return
     */
    public static String password(String password) {
        if (StringUtils.isBlank(password)) {
            return "";
        }
        String pwd = StringUtils.left(password, 0);
        return StringUtils.rightPad(pwd, StringUtils.length(password), "*");
    }

    /**
     * 【车牌号】前三位后一位，比如：苏M2****5
     *
     * @param carNumber
     * @return
     */
    public static String carNumber(String carNumber) {
        if (StringUtils.isBlank(carNumber)) {
            return "";
        }
        return StringUtils.left(carNumber, 3).
                concat(StringUtils.removeStart(StringUtils.leftPad(StringUtils.right(carNumber, 1), StringUtils.length(carNumber), "*"), "***"));

    }

}
