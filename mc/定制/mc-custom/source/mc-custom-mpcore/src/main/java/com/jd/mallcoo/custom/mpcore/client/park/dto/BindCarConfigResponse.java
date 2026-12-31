package com.jd.mallcoo.custom.mpcore.client.park.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-01-15
 */
public class BindCarConfigResponse {
    /**
     * BindCarSetting
     */
    @JsonProperty("BindCarSetting")
    private BindCarSetting  bindCarSetting;
    public  static  class  BindCarSetting{
        /**
         * 绑定车牌的数量
         */
        @JsonProperty("BindCarNumber")
        private  int bindCarNumber;
        /**
         * 每月绑定的最大次数
         */
        @JsonProperty("NumberLimited")
        private int numberLimited;

        public int getBindCarNumber() {
            return bindCarNumber;
        }

        public void setBindCarNumber(int bindCarNumber) {
            this.bindCarNumber = bindCarNumber;
        }

        public int getNumberLimited() {
            return numberLimited;
        }

        public void setNumberLimited(int numberLimited) {
            this.numberLimited = numberLimited;
        }
    }

    public BindCarSetting getBindCarSetting() {
        return bindCarSetting;
    }

    public void setBindCarSetting(BindCarSetting bindCarSetting) {
        this.bindCarSetting = bindCarSetting;
    }
}
