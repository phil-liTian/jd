package com.jd.mallcoo.crm.common.utils;

import net.sourceforge.pinyin4j.PinyinHelper;
import net.sourceforge.pinyin4j.format.HanyuPinyinCaseType;
import net.sourceforge.pinyin4j.format.HanyuPinyinOutputFormat;
import net.sourceforge.pinyin4j.format.HanyuPinyinToneType;
import org.apache.commons.lang3.ArrayUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.util.Arrays;
import java.util.List;

/**
 * 汉字转拼音
 *
 * @author YUANCHENGMAN
 * @date 2020-09-28
 */
public class PinyinUtil {

    private static final Logger LOGGER = LoggerFactory.getLogger(PinyinUtil.class);

    /**
     * 获取汉字首字母，英文字符不变
     *
     * @param chinese 汉字
     * @return
     */
    public static String getEachFirstSpell(String chinese) {
        StringBuffer pybf = new StringBuffer();
        char[] arr = chinese.toCharArray();
        HanyuPinyinOutputFormat defaultFormat = new HanyuPinyinOutputFormat();
        defaultFormat.setCaseType(HanyuPinyinCaseType.LOWERCASE);
        defaultFormat.setToneType(HanyuPinyinToneType.WITHOUT_TONE);
        for (int i = 0; i < arr.length; i++) {
            //匹配是否是汉字
            if (Character.toString(arr[i]).matches("[\\u4E00-\\u9FA5]+")) {
                try {
                    String[] temp = PinyinHelper.toHanyuPinyinStringArray(arr[i], defaultFormat);
                    if (ArrayUtils.isNotEmpty(temp)) {
                        pybf.append(temp[0].charAt(0));
                    }
                } catch (Exception e) {
                    LOGGER.error("getEachFirstSpell exception", e);
                }
            } else {
                pybf.append(arr[i]);
            }
        }
        return pybf.toString().replaceAll("\\W", "").trim();
    }

    /**
     * 获取汉字全拼，英文字母不变
     *
     * @param chinese 汉字
     * @return
     */
    public static String getFullSpell(String chinese) {
        StringBuffer pybf = new StringBuffer();
        char[] arr = chinese.toCharArray();
        HanyuPinyinOutputFormat defaultFormat = new HanyuPinyinOutputFormat();
        defaultFormat.setCaseType(HanyuPinyinCaseType.LOWERCASE);
        defaultFormat.setToneType(HanyuPinyinToneType.WITHOUT_TONE);
        for (int i = 0; i < arr.length; i++) {
            //匹配是否是汉字
            if (Character.toString(arr[i]).matches("[\\u4E00-\\u9FA5]+")) {
                try {
                    String[] pyStrings = PinyinHelper.toHanyuPinyinStringArray(arr[i], defaultFormat);
                    if (ArrayUtils.isNotEmpty(pyStrings)) {
                        pybf.append(pyStrings[0]);
                    }
                } catch (Exception e) {
                    LOGGER.error("getFullSpell exception", e);
                }
            } else {
                pybf.append(arr[i]);
            }
        }
        return pybf.toString();
    }

    /**
     * 获取汉字全拼和首字母
     *
     * @param chinese 汉字
     * @return
     */
    public static List<String> getFullAndFirstSpell(String chinese) {
        String pinyin = PinyinUtil.getFullSpell(chinese);
        String py = PinyinUtil.getEachFirstSpell(chinese);
        return Arrays.asList(pinyin, py);
    }
}
