package com.jd.mallcoo.open.core.mp.mongo.open.service;

import java.io.DataOutputStream;
import java.io.IOException;
import java.net.HttpURLConnection;
import java.net.URL;

/**
 * @author zhangzhiheng19
 */
public class HttpService {

    /**
     * 判断http地址是否连通
     *
     * @param url
     * @return
     */
    public static boolean testUrlConnection(String url) {


        if (url == null ||!url.toLowerCase().startsWith("http")) {
            return false;
        }

        boolean flag = false;
        HttpURLConnection connection = null;

        try {
            URL netUrl = new URL(url);
            connection = (HttpURLConnection) netUrl.openConnection();
            connection.setConnectTimeout(5000);
            connection.setReadTimeout(5000);
            connection.setRequestMethod("POST");
            connection.setDoOutput(true);

            DataOutputStream out = new DataOutputStream(connection.getOutputStream());
            out.writeBytes("{}");
            out.flush();
            out.close();

            if (HttpURLConnection.HTTP_OK == connection.getResponseCode()) {
                flag = true;
            }
        } catch (IOException e) {
            return false;
        } finally {
            if (connection!= null) {
                connection.disconnect();
            }
        }

        return flag;
    }
}
