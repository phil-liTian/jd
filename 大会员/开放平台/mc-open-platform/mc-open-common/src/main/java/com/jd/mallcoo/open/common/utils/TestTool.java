package com.jd.mallcoo.open.common.utils;

public class TestTool {

    /**
     * 环境类型（测试|0，预生产|1，生产|2，本地|10）
     */
    private static int environmentType=2;

    /**
     * 主机地址
     */
    private static String hostUrl;


    public static int getEnvironmentType() {
        return environmentType;
    }

    public static void setEnvironmentType(int environmentType) {
        TestTool.environmentType = environmentType;
    }

    public static String getHostUrl() {
        return hostUrl;
    }

    public static void setHostUrl(String hostUrl) {
        TestTool.hostUrl = hostUrl;
    }

    /**
     * isTestDB
     * @return
     */
    public static boolean isTestDB() {
        if(environmentType==1 || environmentType==2)
        {
            return false;
        }

        return true;
    }

    /**
     * init
     */
    public static void init(){

        switch (environmentType){
            case 0:
                setHostUrl("http://mall2.service-t.mallcoo.cn/");
                break;
            case 1:
                setHostUrl("http://mall2.service-p.mallcoo.cn/");
                break;
            case 2:
                setHostUrl("http://mall2.service.mallcoo.cn/");
                break;
            case 10:
                setHostUrl("http://mall2.service-d.mallcoo.cn:8080/");
                break;
            default:
                break;

        }
    }


    /**
     * TestTool
     */
    public TestTool() {

    }

}
