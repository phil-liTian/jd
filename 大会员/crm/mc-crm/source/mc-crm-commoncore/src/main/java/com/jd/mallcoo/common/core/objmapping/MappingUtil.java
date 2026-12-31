package com.jd.mallcoo.common.core.objmapping;

/**
 * @author yuanchengman
 * @date 2021-08-06
 */
public class MappingUtil {
    /**
     * 转换成用户中心的状态
     *
     * @param bizStatus 状态
     * @return
     */
    public static Integer convert2UserCenterBizStatus(Integer bizStatus) {
        if (bizStatus == null) {
            return 1;
        }

        switch (bizStatus) {
            case 2:
                return 0;
            case 3:
                return -1;
            default:
                return 1;
        }
    }
}
