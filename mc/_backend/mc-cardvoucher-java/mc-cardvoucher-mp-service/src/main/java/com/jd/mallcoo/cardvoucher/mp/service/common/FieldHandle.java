package com.jd.mallcoo.cardvoucher.mp.service.common;

import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.rule.DailyPartTime;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.DateCycleType;
import com.jd.mallcoo.cardvoucher.enums.Basic.IndateType;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;

/**
 * 特殊字段处理
 * 对应 C#: Mc.CardVoucher.MP.Service.Common.FieldHandle
 */
@Component
public class FieldHandle {

    /**
     * 场次券类型对于券模板的转换
     *
     * @param cvr 卡券模板
     * @return 转换后的卡券模板
     */
    public static CardVoucherRule entranceVoucherConvert(CardVoucherRule cvr) {
        if (cvr.getType() == CardVoucherType.EntranceVoucher.getCode()) {
            cvr.setIndateType(IndateType.Empty.getCode());
            cvr.setFixedDateBegin(TimeUtil.getLocalDateTimeMin());
            cvr.setFixedDateEnd(TimeUtil.getLocalDateTimeMin());
            cvr.setDelayEffectiveDays(0);
            cvr.setEffectiveDays(0);
            cvr.setDelayEffectiveTime(LocalTime.MIDNIGHT);
            cvr.setEffectiveTime(LocalTime.MIDNIGHT);
            cvr.setDateCycleType(DateCycleType.None.getCode());
            cvr.setDptList(new ArrayList<DailyPartTime>());
        }
        return cvr;
    }

    /**
     * XSS 替换处理
     *
     * @param value 原始值
     * @return 处理后的值
     */
    public static String xssReplace(String value) {
        if (value == null || value.trim().isEmpty()) {
            return value;
        }
        return value.replace("<script>", htmlEncode("<script>"))
                .replace("</script>", htmlEncode("</script>"));
    }

    /**
     * HTML 编码
     *
     * @param input 输入字符串
     * @return HTML 编码后的字符串
     */
    private static String htmlEncode(String input) {
        if (input == null) {
            return null;
        }
        StringBuilder encoded = new StringBuilder();
        for (char c : input.toCharArray()) {
            switch (c) {
                case '<':
                    encoded.append("&lt;");
                    break;
                case '>':
                    encoded.append("&gt;");
                    break;
                case '&':
                    encoded.append("&amp;");
                    break;
                case '"':
                    encoded.append("&quot;");
                    break;
                case '\'':
                    encoded.append("&#x27;");
                    break;
                default:
                    encoded.append(c);
            }
        }
        return encoded.toString();
    }
}
