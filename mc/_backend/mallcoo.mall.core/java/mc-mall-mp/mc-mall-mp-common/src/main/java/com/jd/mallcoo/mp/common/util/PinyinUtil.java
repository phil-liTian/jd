package com.jd.mallcoo.mp.common.util;

import net.sourceforge.pinyin4j.PinyinHelper;
import net.sourceforge.pinyin4j.format.HanyuPinyinOutputFormat;
import net.sourceforge.pinyin4j.format.HanyuPinyinToneType;
import net.sourceforge.pinyin4j.format.exception.BadHanyuPinyinOutputFormatCombination;

import java.util.regex.Pattern;

/**
 * 拼音工具类
 * 对应 C#: Mc.Web.Util.Common
 */
public class PinyinUtil {

    private static final Pattern CHINESE_PATTERN = Pattern.compile("[\\u4e00-\\u9fa5]");

    /**
     * 判断是否包含中文字符
     */
    public static boolean isContainsChineseLetter(String str) {
        if (str == null || str.isEmpty()) {
            return false;
        }
        return CHINESE_PATTERN.matcher(str).find();
    }

    /**
     * 将中文转换为拼音
     *
     * @param chinese 中文字符串
     * @param firstLetter 是否只取首字母
     * @param containsChinese 是否包含中文
     * @return 拼音字符串
     */
    public static String convertChineseToPinyin(String chinese, boolean firstLetter, boolean containsChinese) {
        if (chinese == null || chinese.isEmpty()) {
            return "";
        }

        if (!containsChinese) {
            return chinese;
        }

        StringBuilder pinyin = new StringBuilder();
        HanyuPinyinOutputFormat format = new HanyuPinyinOutputFormat();
        format.setToneType(HanyuPinyinToneType.WITHOUT_TONE);

        for (char c : chinese.toCharArray()) {
            if (CHINESE_PATTERN.matcher(String.valueOf(c)).matches()) {
                try {
                    String[] pinyinArray = PinyinHelper.toHanyuPinyinStringArray(c, format);
                    if (pinyinArray != null && pinyinArray.length > 0) {
                        if (firstLetter) {
                            pinyin.append(pinyinArray[0].charAt(0));
                        } else {
                            pinyin.append(pinyinArray[0]);
                        }
                    }
                } catch (BadHanyuPinyinOutputFormatCombination e) {
                    pinyin.append(c);
                }
            } else {
                pinyin.append(c);
            }
        }

        return pinyin.toString();
    }

    /**
     * 获取中文拼音（完整拼音，不带音调）
     */
    public static String getPinyin(String chinese) {
        return convertChineseToPinyin(chinese, false, isContainsChineseLetter(chinese));
    }

    /**
     * 获取中文拼音首字母
     */
    public static String getFirstLetters(String chinese) {
        return convertChineseToPinyin(chinese, true, isContainsChineseLetter(chinese));
    }

    public static boolean containsChinese(String shopName) {
        return isContainsChineseLetter(shopName);
    }
}
