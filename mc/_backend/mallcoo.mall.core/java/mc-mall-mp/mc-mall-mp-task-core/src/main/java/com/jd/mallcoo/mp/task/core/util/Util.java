package com.jd.mallcoo.mp.task.core.util;

import java.io.File;

/**
 * 公用方法
 */
public class Util {

    /**
     * 递归删除文件夹目录及文件
     *
     * @param dir 目录路径
     */
    public static void deleteFolder(String dir) {
        File directory = new File(dir);
        if (directory.exists()) {
            File[] files = directory.listFiles();
            if (files != null) {
                for (File file : files) {
                    if (file.isFile()) {
                        file.delete();
                    } else {
                        deleteFolder(file.getAbsolutePath());
                    }
                }
            }
            directory.delete();
        }
    }
}
