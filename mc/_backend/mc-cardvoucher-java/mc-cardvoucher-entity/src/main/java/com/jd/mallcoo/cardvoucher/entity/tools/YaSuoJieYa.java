package com.jd.mallcoo.cardvoucher.entity.tools;

import lombok.extern.slf4j.Slf4j;

import java.io.*;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.zip.ZipEntry;
import java.util.zip.ZipInputStream;
import java.util.zip.ZipOutputStream;

/**
 * 压缩解压类
 */
@Slf4j
public class YaSuoJieYa {

    /**
     * 压缩
     *
     * @param zipNamePrefix 压缩后的文件名的前缀
     * @param filename      压缩后的文件名(包含物理路径)
     * @param directory     待压缩的文件夹(包含物理路径)
     * @return 压缩后的目录及文件名称
     */
    public static String yaSuoFiles(String zipNamePrefix, String filename, String directory) {
        try {
            Path filePath = Paths.get(filename);
            if (!Files.exists(filePath)) {
                Files.createDirectories(filePath);
            }
            String name = zipNamePrefix + " " + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + ".zip";
            String zipFilePath = filename + name;
            
            try (ZipOutputStream zos = new ZipOutputStream(new FileOutputStream(zipFilePath))) {
                File dir = new File(directory);
                zipDirectory(dir, dir.getName(), zos);
            }
            
            return name;
        } catch (Exception e) {
            log.error("压缩文件失败", e);
            throw new RuntimeException("压缩文件失败", e);
        }
    }

    /**
     * 压缩(压缩后文件名传递什么存储什么)
     *
     * @param fileUrl   文件URL路径
     * @param filename  压缩后的文件名(不包含扩展名)
     * @param directory 待压缩的文件夹(包含物理路径)
     * @return 压缩后的目录及文件名称
     */
    public static String outYaSuoName(String fileUrl, String filename, String directory) {
        try {
            Path filePath = Paths.get(fileUrl);
            if (!Files.exists(filePath)) {
                Files.createDirectories(filePath);
            }
            if (!fileUrl.endsWith("/") && !fileUrl.endsWith("\\")) {
                fileUrl = fileUrl + "/";
            }
            String zipFileName = filename + ".zip";
            String zipFilePath = fileUrl + zipFileName;
            
            try (ZipOutputStream zos = new ZipOutputStream(new FileOutputStream(zipFilePath))) {
                File dir = new File(directory);
                zipDirectory(dir, dir.getName(), zos);
            }
            
            return zipFileName;
        } catch (Exception e) {
            log.error("压缩文件失败", e);
            throw new RuntimeException("压缩文件失败", e);
        }
    }

    /**
     * 递归压缩目录
     */
    private static void zipDirectory(File folder, String parentFolder, ZipOutputStream zos) throws IOException {
        File[] files = folder.listFiles();
        if (files == null) {
            return;
        }
        
        for (File file : files) {
            if (file.isDirectory()) {
                zipDirectory(file, parentFolder + "/" + file.getName(), zos);
            } else {
                try (FileInputStream fis = new FileInputStream(file)) {
                    String zipEntryName = parentFolder + "/" + file.getName();
                    ZipEntry zipEntry = new ZipEntry(zipEntryName);
                    zos.putNextEntry(zipEntry);
                    
                    byte[] bytes = new byte[1024];
                    int length;
                    while ((length = fis.read(bytes)) >= 0) {
                        zos.write(bytes, 0, length);
                    }
                    zos.closeEntry();
                }
            }
        }
    }

    /**
     * 解压缩
     *
     * @param file 待解压文件名(包含物理路径)
     * @param dir  解压到哪个目录中(包含物理路径)
     * @return 是否解压成功
     */
    public static boolean jieYaFiles(String file, String dir) {
        try {
            Path dirPath = Paths.get(dir);
            if (!Files.exists(dirPath)) {
                Files.createDirectories(dirPath);
            }
            
            try (ZipInputStream zis = new ZipInputStream(new FileInputStream(file))) {
                ZipEntry zipEntry = zis.getNextEntry();
                
                while (zipEntry != null) {
                    String filePath = dir + File.separator + zipEntry.getName();
                    
                    if (!zipEntry.isDirectory()) {
                        extractFile(zis, filePath);
                    } else {
                        File directory = new File(filePath);
                        if (!directory.exists()) {
                            directory.mkdirs();
                        }
                    }
                    zis.closeEntry();
                    zipEntry = zis.getNextEntry();
                }
            }
            return true;
        } catch (Exception e) {
            log.error("解压文件失败", e);
            throw new RuntimeException("解压文件失败", e);
        }
    }

    /**
     * 提取文件
     */
    private static void extractFile(ZipInputStream zis, String filePath) throws IOException {
        File parentDir = new File(filePath).getParentFile();
        if (!parentDir.exists()) {
            parentDir.mkdirs();
        }
        
        try (FileOutputStream fos = new FileOutputStream(filePath)) {
            byte[] buffer = new byte[1024];
            int len;
            while ((len = zis.read(buffer)) > 0) {
                fos.write(buffer, 0, len);
            }
        }
    }
}
