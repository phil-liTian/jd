package com.jd.mallcoo.cardvoucher.mp.business;

/**
 * 开关配置
 */
public final class SwitchBusiness {

    private SwitchBusiness() {
        // 工具类，禁止实例化
    }

    // region es/doris 切换配置

    /**
     * es/doris切换开关名
     */
    public static final String ES_DORIS_SWITCH_NAME = "es_doris";

    /**
     * es/doris切换到es状态
     */
    public static final String ES_DORIS_SWITCH_STATE_ES = "elasticsearch";

    /**
     * es/doris切换到doris状态
     */
    public static final String ES_DORIS_SWITCH_STATE_DORIS = "doris";

    // endregion
}
