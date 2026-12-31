package com.jd.mallcoo.crm.common.utils;

import org.slf4j.Logger;

import java.io.File;
import java.io.FileWriter;
import java.io.IOException;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-19
 */
public class FileUtil {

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
}
