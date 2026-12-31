package com.jd.mallcoo.ccb.util;

import com.ccb.sdk.Config;
import com.ccb.sdk.aes.exception.SDKException;
import com.ccb.sdk.aes.exception.SDKExceptionEnums;
import com.ccb.sdk.aes.utils.HintHelper;
import org.apache.commons.io.FileUtils;
import org.springframework.core.io.ClassPathResource;

import java.io.*;
import java.util.Properties;

public class ConfigUtil {
    /**
     * 重新加载配置
     * @return
     */
    public static void loadCert(String confpath) throws SDKException, IOException {
        ClassPathResource resource = new ClassPathResource(confpath);
        Properties var1 = new Properties();
        String ka_cert = "/tmp/ccb/";
        String ca_cert = "/tmp/ccb/";
        try {
            var1.load(resource.getInputStream());
            // 读取证书文件
            var caPath = var1.getProperty("CA_PATH");
            ClassPathResource ca_resource = new ClassPathResource(caPath);
            var caFilePath = ca_cert+caPath;
            createFile(caFilePath,ca_resource.getInputStream());
            Config.setCAPATH(caFilePath);

            Config.setCACONTENT("");
            Config.setPUBLICKEY(var1.getProperty("PUBLIC_KEY"));
            Config.setAPPKEY(var1.getProperty("APP_KEY"));

            // 读取证书文件
            var keyPath = var1.getProperty("KEY_PATH");
            ClassPathResource key_resource = new ClassPathResource(keyPath);
            var keyFilePath = ka_cert+keyPath;
            createFile(keyFilePath,key_resource.getInputStream());
            Config.setKEYPATH(keyFilePath);

            Config.setKEYCONTENT("");
            Config.setMPUBLICURL(var1.getProperty("PUBLIC_URL"));
            Config.setCONNECT_TIMEOUT(5000);
            Config.setREAD_TIMEOUT(5000);
            Config.setPRIVATEKEY(var1.getProperty("PRIVATE_KEY"));

            String var3 = var1.getProperty("FILE_SERVER_URL");
            if (null != var3 && !"".equals(var3)) {
                var3 = var3.endsWith("/") ? var3.substring(0, var3.length() - 1) : var3;
            } else {
                var3 = "https://file.open.ccb.com";
            }
            Config.setFILESERVERURL(var3);
        } catch (FileNotFoundException var10) {
            HintHelper.setErrorByMode("properties文件找不到", "初始配置文件不存在@请检查[" + confpath + "]文件是否存在", var10);
            throw new SDKException(SDKExceptionEnums.INITIALIZE_PROPERTIES_ERROR, "初始配置文件不存在@请检查[" + confpath + "]文件是否存在");
        } catch (IOException var11) {
            HintHelper.setErrorByMode("properties文件读取失败", "初始配置文件读取失败@请检查[" + confpath + "]格式是否正确", var11);
            throw new SDKException(SDKExceptionEnums.INITIALIZE_PROPERTIES_READ_ERROR, "初始配置文件读取失败@请检查[" + confpath + "]格式是否正确");
        } catch (NullPointerException var12) {
            HintHelper.setErrorByMode("config.properties 配置文件中参数[" + var12.getMessage() + "]为空！", "字段校验异常@请检查[" + var12.getMessage() + "]不能为空");
            throw new SDKException(SDKExceptionEnums.PARAMTER_ERROR, "字段校验异常@请检查[" + var12.getMessage() + "]不能为空");
        } finally {
        }
    }

    public static  void createFile(String path, InputStream stream) throws IOException {
        File file = new File(path);
        if(file.exists())
            return;
        if(!file.getParentFile().exists()){
            file.getParentFile().mkdirs();
        }
        file.createNewFile();
        FileUtils.copyToFile(stream, file);
    }
}
