package com.jd.mallcoo.crm.mp.test;

import com.jd.mallcoo.crm.common.utils.PinyinUtil;
import net.sourceforge.pinyin4j.format.exception.BadHanyuPinyinOutputFormatCombination;
import org.junit.Test;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-28
 */
public class SpellHelperTest {
    @Test
    public void chineseToPinyin() throws BadHanyuPinyinOutputFormatCombination {
        String chinese = "陈长shi还";
        String pinyin = PinyinUtil.getFullSpell(chinese);
        String py = PinyinUtil.getEachFirstSpell(chinese);

        System.out.println(pinyin);
        System.out.println(py);
    }
}
