package com.jd.mallcoo.cardvoucher.client.hangfire.request;

import cn.hutool.core.util.NumberUtil;

import java.text.MessageFormat;

/**
 * @author yuanchengman
 * @date 2022-05-30
 */
public class StagingRequestHeader {
    private long time;

    private String client;

    private String version;

    private StagingRequestMode mode;

    public boolean isUsedMultiMallMode() {
        return mode == StagingRequestMode.MultiMall;
    }

    public String getRaw() {
        return MessageFormat.format("t:{0},c:{1},v:{2},m:{3}", time, client, version, mode.getCode());
    }

    public long getTime() {
        return time;
    }

    public void setTime(long time) {
        this.time = time;
    }

    public String getClient() {
        return client;
    }

    public void setClient(String client) {
        this.client = client;
    }

    public String getVersion() {
        return version;
    }

    public void setVersion(String version) {
        this.version = version;
    }

    public StagingRequestMode getMode() {
        return mode;
    }

    public void setMode(StagingRequestMode mode) {
        this.mode = mode;
    }

    private String[] getVersionSplit() {
        if (version != null) {
            return version.split("\\.");
        }
        return null;
    }

    private int getMajorVersion() {
        try {
            var versionArray = getVersionSplit();
            if (versionArray == null) {
                return 0;
            }
            int result = NumberUtil.parseInt(versionArray[0]);
            return Math.max(result, 0);

        } catch (Exception e) {
            return 0;
        }
    }


}
