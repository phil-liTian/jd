package com.jd.mallcoo.mp.task.core.config;

import jakarta.annotation.PostConstruct;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.io.File;

/**
 * 配置信息管理
 */
@Component
public class ConfigHelper {

    @Value("${environment.type:1}")
    private int environmentTypeValue;

    @Value("${call.generate.code.time:60000}")
    private double callGenerateCodeTimeValue;

    @Value("${generate.code.pdf.time:60000}")
    private double generateCodePDFTimeValue;

    @Value("${service.op.service:}")
    private String serviceOPServiceValue;

    @Value("${generate.code.restart.time:300}")
    private int generateCodeRestartTimeValue;

    @Value("${site.upload:}")
    private String siteUploadValue;

    @Value("${site.upload3:}")
    private String siteUpload3Value;

    @Value("${site.coupon:}")
    private String siteCouponValue;

    @Value("${pdf.temp.path:}")
    private String pdfTempPathValue;

    @Value("${max.export.count:10000}")
    private int maxExportCountValue;

    @Value("${single.query.count:1000}")
    private int singleQueryCountValue;

    @Value("${tengxun.map.key:}")
    private String tengXunMapKeyValue;

    @Value("${tengxun.map.secret.key:}")
    private String tengXunMapSecretKeyValue;

    @Value("${tengxun.map.realm.name:}")
    private String tengXunMapRealmNameValue;

    @Value("${tengxun.map.web.service.api.path:}")
    private String tengXunMapWebServiceAPIPathValue;

    private static String baseDirectory;

    public static int EnvironmentType;
    public static double CallGenerateCodeTime;
    public static double GenerateCodePDFTime;
    public static String Service_OPService;
    public static int GenerateCodeRestartTime;
    public static String ExportPDFPath;
    public static String Site_Upload;
    public static String Site_Upload3;
    public static String Site_Coupon;
    public static String ExportPath;
    public static String PDFTempPath;
    public static int MaxExportCount;
    public static int SingleQueryCount;
    public static String TengXunMapKey;
    public static String TengXunMapSecretKey;
    public static String TengXunMapRealmName;
    public static String TengXunMapWebServiceAPIPath;

    @PostConstruct
    public void init() {
        baseDirectory = System.getProperty("user.dir");

        EnvironmentType = environmentTypeValue;
        CallGenerateCodeTime = callGenerateCodeTimeValue;
        GenerateCodePDFTime = generateCodePDFTimeValue;
        Service_OPService = serviceOPServiceValue;
        GenerateCodeRestartTime = generateCodeRestartTimeValue;
        ExportPDFPath = baseDirectory + File.separator + "files";
        Site_Upload = siteUploadValue;
        Site_Upload3 = siteUpload3Value;
        Site_Coupon = siteCouponValue;
        ExportPath = baseDirectory + File.separator + "DeliveryPoint" + File.separator;
        PDFTempPath = pdfTempPathValue;
        MaxExportCount = maxExportCountValue;
        SingleQueryCount = singleQueryCountValue;
        TengXunMapKey = tengXunMapKeyValue;
        TengXunMapSecretKey = tengXunMapSecretKeyValue;
        TengXunMapRealmName = tengXunMapRealmNameValue;
        TengXunMapWebServiceAPIPath = tengXunMapWebServiceAPIPathValue;
    }
}
