package com.jd.mallcoo.mp.task.core.util;

import java.io.*;
import java.util.zip.ZipEntry;
import java.util.zip.ZipInputStream;
import java.util.zip.ZipOutputStream;

/**
 * 压缩解压类
 */
public class YaSuoJieYa {

    /**
     * 压缩
     *
     * @param filename  压缩后的文件名(包含物理路径)
     * @param directory 待压缩的文件夹(包含物理路径)
     * @return 压缩后的目录及文件名称
     */
    public static String yaSuoFiles(String filename, String directory) {
        try {
            File file = new File(filename);
            if (!file.exists()) {
                file.mkdirs();
            }
            String name = java.time.LocalDateTime.now().format(java.time.format.DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + ".zip";
            filename = filename + name;

            zipDirectory(directory, filename);

            return name;
        } catch (Exception e) {
            throw new RuntimeException(e);
        }
    }

    /**
     * 压缩(压缩后文件名传递什么存储什么)
     *
     * @param fileUrl   文件URL
     * @param filename  文件名
     * @param directory 待压缩的文件夹(包含物理路径)
     * @return 压缩后的目录及文件名称
     */
    public static String outYaSuoName(String fileUrl, String filename, String directory) {
        try {
            File file = new File(fileUrl);
            if (!file.exists()) {
                file.mkdirs();
            }
            filename = filename + ".zip";
            String fullPath = fileUrl + File.separator + filename;

            zipDirectory(directory, fullPath);

            return filename;
        } catch (Exception e) {
            throw new RuntimeException(e);
        }
    }

    /**
     * 压缩目录
     */
    private static void zipDirectory(String sourceDir, String zipFile) throws IOException {
        try (FileOutputStream fos = new FileOutputStream(zipFile);
             ZipOutputStream zos = new ZipOutputStream(fos)) {
            File dir = new File(sourceDir);
            zipFile(dir, dir.getName(), zos);
        }
    }

    private static void zipFile(File fileToZip, String fileName, ZipOutputStream zos) throws IOException {
        if (fileToZip.isHidden()) {
            return;
        }
        if (fileToZip.isDirectory()) {
            if (fileName.endsWith("/")) {
                zos.putNextEntry(new ZipEntry(fileName));
                zos.closeEntry();
            } else {
                zos.putNextEntry(new ZipEntry(fileName + "/"));
                zos.closeEntry();
            }
            File[] children = fileToZip.listFiles();
            if (children != null) {
                for (File childFile : children) {
                    zipFile(childFile, fileName + "/" + childFile.getName(), zos);
                }
            }
            return;
        }
        try (FileInputStream fis = new FileInputStream(fileToZip)) {
            ZipEntry zipEntry = new ZipEntry(fileName);
            zos.putNextEntry(zipEntry);
            byte[] bytes = new byte[1024];
            int length;
            while ((length = fis.read(bytes)) >= 0) {
                zos.write(bytes, 0, length);
            }
        }
    }

    /**
     * 解压缩
     *
     * @param file 待解压文件名(包含物理路径)
     * @param dir  解压到哪个目录中(包含物理路径)
     * @return 是否成功
     */
    public static boolean jieYaFiles(String file, String dir) {
        try {
            File directory = new File(dir);
            if (!directory.exists()) {
                directory.mkdirs();
            }

            String baseDirectory = System.getProperty("user.dir");
            String fullPath = baseDirectory + File.separator + file;
            String fullDirPath = baseDirectory + File.separator + dir;

            File fullDir = new File(fullDirPath);
            if (!fullDir.exists()) {
                fullDir.mkdirs();
            }

            try (ZipInputStream zis = new ZipInputStream(new FileInputStream(fullPath))) {
                ZipEntry zipEntry = zis.getNextEntry();
                while (zipEntry != null) {
                    String filePath = fullDirPath + File.separator + zipEntry.getName();
                    if (!zipEntry.isDirectory()) {
                        extractFile(zis, filePath);
                    } else {
                        File newDir = new File(filePath);
                        newDir.mkdirs();
                    }
                    zis.closeEntry();
                    zipEntry = zis.getNextEntry();
                }
            }
            return true;
        } catch (Exception e) {
            throw new RuntimeException(e);
        }
    }

    private static void extractFile(ZipInputStream zis, String filePath) throws IOException {
        try (FileOutputStream fos = new FileOutputStream(filePath)) {
            byte[] buffer = new byte[1024];
            int len;
            while ((len = zis.read(buffer)) > 0) {
                fos.write(buffer, 0, len);
            }
        }
    }
}
