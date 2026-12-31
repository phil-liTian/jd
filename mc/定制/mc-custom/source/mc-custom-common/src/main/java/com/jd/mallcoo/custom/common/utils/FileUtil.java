package com.jd.mallcoo.custom.common.utils;

import org.apache.commons.io.FileUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.io.File;
import java.io.FileWriter;
import java.io.IOException;
import java.net.MalformedURLException;
import java.net.URL;

/**
 *文件工具类
 * @author liuxiaoqing45
 * @date 2022-01-13
 */
@Component
public class FileUtil {
    public static  String dirFilePath;

    public static String ossPath;


    @Value("${tempFile.dir:}")
    public void setDirFilePath(String dirFilePath) {
        FileUtil.dirFilePath = dirFilePath;
    }
    @Value("${oss.url:}")
    public void setOssPath(String ossPath) {
        FileUtil.dirFilePath= ossPath;
    }

    private static final Logger logger = LoggerFactory.getLogger(FileUtil.class);
    /**
     * 递归删除文件夹及文件
     *
     * @param file
     */
    public static void deleteDir(File file) {
        if (file == null || !file.exists()) {
            return;
        }

        if (file.isFile() && file.exists()) {
            file.delete();
            logger.info("已删除文件");
        }

        File[] childFiles = file.listFiles();
        if (childFiles == null) {
            return;
        }

        for (File childFile : childFiles) {
            deleteDir(childFile);
            logger.info("已删除文件夹");
        }

        file.delete();
    }

    /**
     * 递归删除文件夹及文件
     *
     * @param file
     */
    public static void deleteFile(String filePath) {
        File file = new File(filePath);
        if (file == null || !file.exists()) {
            return;
        }

        if (file.isFile() && file.exists()) {
            file.delete();
        }

        File[] childFiles = file.listFiles();
        if (childFiles == null) {
            return;
        }

        for (File childFile : childFiles) {
            deleteDir(childFile);
        }

        file.delete();
    }

    public static void getdeleteDir(String dir){

    }

    /**
     * 保存文件，当文件夹不存在时将会创建文件夹
     *
     * @param fileAbsolutePath
     * @param content
     * @param logger
     * @throws IOException
     */
    public static void saveFile(String fileAbsolutePath, String content, Logger logger) throws IOException {
        File file = new File(fileAbsolutePath);
        if (logger != null) {
            logger.info("fileAbsolutePath: " + fileAbsolutePath);
            logger.info("file.getParent: " + file.getParent());
            logger.info("file.getName: " + file.getName());
            logger.info("file content: " + content);
        }

        // 文件夹不存在则新建文件夹
        Boolean mkdirsed = false;
        if (!file.getParentFile().exists()) {
            file.getParentFile().mkdirs();
            mkdirsed = true;
        }

        if (logger != null) {
            logger.info("Is mkdirs or not: " + mkdirsed);
            logger.info("file.exists: " + file.exists());
        }

        // 写入文件内容
        FileWriter fileWriter = null;
        try {
            fileWriter = new FileWriter(fileAbsolutePath);
            fileWriter.write(content);
            fileWriter.flush();
            logger.info(fileAbsolutePath + " flushed.");
        } finally {
            if (fileWriter != null) {
                fileWriter.close();
            }
        }
    }


    /**
     * 下载网络文件到本地服务器
     * @param url
     * @param dir
     * @param fileName
     * @throws MalformedURLException
     */
    public static String downloadHttpUrl(String url, String dir, String fileName) throws Exception {
        URL httpUrl = new URL(url);
        File dirFile = new File(dirFilePath + "/" + dir);
        if (!dirFile.exists()) {
            dirFile.mkdirs();
        }
        var localFile = dirFilePath + "/" + dir + "/" + fileName;
        FileUtils.copyURLToFile(httpUrl, new File(localFile));
        return localFile;
    }
}
