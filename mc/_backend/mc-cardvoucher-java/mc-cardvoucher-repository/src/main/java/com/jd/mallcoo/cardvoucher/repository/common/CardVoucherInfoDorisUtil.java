package com.jd.mallcoo.cardvoucher.repository.common;

import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * 券表 Doris 查询帮助类
 */
@Component
public class CardVoucherInfoDorisUtil {

    /**
     * 券表通用的使用状态查询条件拼接
     *
     * @param sql      全部查询条件
     * @param useState 券使用状态
     */
    public static void getUseStateFilter(StringBuilder sql, UseCouponState useState) {
        if (useState == UseCouponState.None) {
            return;
        }

        // 券使用状态查询
        switch (useState) {
            case Normal: // 未使用券的应该要未到过期时间
                sql.append(String.format(" and %s = %d ", "UseState", UseCouponState.Normal.getCode()));
                sql.append(String.format(" and %s > '%s' ", "OverdueTime",
                        LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))));
                break;
            case Expire:
                /**
                 * 已过期的券有两种情况
                 * 1. 已处于过期状态
                 * 2. 处于未使用但是到了过期时间
                 */
                // 两层嵌套：and (UseState = Expire or (UseState = Normal and OverdueTime <= now))
                sql.append(String.format(" and (%s = %d ", "UseState", UseCouponState.Expire.getCode()));
                sql.append(String.format(" or ( %s = %d ", "UseState", UseCouponState.Normal.getCode()));
                sql.append(String.format(" and %s <= '%s' ) ) ", "OverdueTime",
                        LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))));
                break;
            default:
                sql.append(String.format(" and %s = %d ", "UseState", useState.getCode()));
                break;
        }
    }
}
