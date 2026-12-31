package com.jd.mallcoo.crm.common.utils;

/**
 * @author yuanchengman
 * @date 2021-11-30
 */
public class BizStatusUtil {
    /**
     * crm数据状态转换成MP数据状态
     *
     * @param bizStatus crm数据状态
     * @return
     */
    public static Integer toMpStatus(Integer bizStatus) {
        if (bizStatus == null) {
            return 1;
        }

        switch (bizStatus) {
            case 0:
            case 1:
                // 正常
                return 1;
            case 2:
                // 冻结
                return 0;
            default:
                // 删除
                return -1;
        }
    }
}
