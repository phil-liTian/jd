package com.jd.mallcoo.mp.common.util;

import org.springframework.web.multipart.MultipartFile;

import javax.imageio.ImageIO;
import java.awt.*;
import java.awt.image.BufferedImage;
import java.io.*;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.util.UUID;
import java.util.zip.ZipEntry;
import java.util.zip.ZipInputStream;

/**
 * 文件上传工具类
 */
public class FileUploadUtil {

    /**
     * 保存上传文件
     *
     * @param file     上传的文件
     * @param basePath 基础路径
     * @param subPath  子路径
     * @return 保存后的文件路径
     */
    public static String saveFile(MultipartFile file, String basePath, String subPath) throws IOException {
        String originalFilename = file.getOriginalFilename();
        String extension = getFileExtension(originalFilename);
        String newFilename = UUID.randomUUID().toString().replace("-", "") + extension;
        
        Path targetPath = Paths.get(basePath, subPath, newFilename);
        Files.createDirectories(targetPath.getParent());
        file.transferTo(targetPath.toFile());
        
        return targetPath.toString();
    }

    /**
     * 解压ZIP文件
     *
     * @param zipFilePath ZIP文件路径
     * @param destDir     目标目录
     * @return 解压后的文件列表
     */
    public static java.util.List<File> unzip(String zipFilePath, String destDir) throws IOException {
        java.util.List<File> extractedFiles = new java.util.ArrayList<>();
        
        try (ZipInputStream zis = new ZipInputStream(new FileInputStream(zipFilePath))) {
            ZipEntry zipEntry;
            while ((zipEntry = zis.getNextEntry()) != null) {
                if (zipEntry.isDirectory()) {
                    continue;
                }
                
                String fileName = zipEntry.getName();
                // 防止路径遍历攻击
                fileName = fileName.substring(fileName.lastIndexOf('/') + 1);
                fileName = fileName.substring(fileName.lastIndexOf('\\') + 1);
                
                File newFile = new File(destDir, fileName);
                Files.createDirectories(newFile.getParentFile().toPath());
                
                try (FileOutputStream fos = new FileOutputStream(newFile)) {
                    byte[] buffer = new byte[1024];
                    int len;
                    while ((len = zis.read(buffer)) > 0) {
                        fos.write(buffer, 0, len);
                    }
                }
                extractedFiles.add(newFile);
                zis.closeEntry();
            }
        }
        
        return extractedFiles;
    }

    /**
     * 验证图片尺寸
     *
     * @param file   图片文件
     * @param width  期望宽度
     * @param height 期望高度
     * @return 是否符合尺寸要求
     */
    public static boolean validateImageDimensions(File file, int width, int height) throws IOException {
        BufferedImage image = ImageIO.read(file);
        if (image == null) {
            return false;
        }
        return image.getWidth() == width && image.getHeight() == height;
    }

    /**
     * 压缩图片
     *
     * @param sourceFile 源文件
     * @param targetFile 目标文件
     * @param quality    压缩质量 (0.0 - 1.0)
     * @param maxWidth   最大宽度
     * @param maxHeight  最大高度
     */
    public static void compressImage(File sourceFile, File targetFile, 
                                     float quality, int maxWidth, int maxHeight) throws IOException {
        BufferedImage sourceImage = ImageIO.read(sourceFile);
        if (sourceImage == null) {
            throw new IOException("无法读取图片文件");
        }

        int width = sourceImage.getWidth();
        int height = sourceImage.getHeight();

        // 计算缩放比例
        double scale = 1.0;
        if (width > maxWidth) {
            scale = (double) maxWidth / width;
        }
        if (height * scale > maxHeight) {
            scale = (double) maxHeight / height;
        }

        if (scale < 1.0) {
            width = (int) (width * scale);
            height = (int) (height * scale);
        }

        // 创建压缩后的图片
        BufferedImage resizedImage = new BufferedImage(width, height, BufferedImage.TYPE_INT_RGB);
        Graphics2D g = resizedImage.createGraphics();
        g.setRenderingHint(RenderingHints.KEY_INTERPOLATION, RenderingHints.VALUE_INTERPOLATION_BILINEAR);
        g.drawImage(sourceImage, 0, 0, width, height, null);
        g.dispose();

        // 保存图片
        String extension = getFileExtension(targetFile.getName());
        ImageIO.write(resizedImage, extension.replace(".", ""), targetFile);
    }

    /**
     * 获取文件扩展名
     */
    public static String getFileExtension(String filename) {
        if (filename == null || filename.lastIndexOf(".") == -1) {
            return "";
        }
        return filename.substring(filename.lastIndexOf("."));
    }

    /**
     * 检查文件是否为图片
     */
    public static boolean isImageFile(String filename) {
        String extension = getFileExtension(filename).toLowerCase();
        return extension.matches("\\.(jpg|jpeg|png|gif|bmp|webp)$");
    }

    /**
     * 删除文件
     */
    public static boolean deleteFile(String filePath) {
        if (filePath == null || filePath.isEmpty()) {
            return true;
        }
        try {
            return Files.deleteIfExists(Paths.get(filePath));
        } catch (IOException e) {
            return false;
        }
    }

    /**
     * 复制文件
     */
    public static void copyFile(File sourceFile, File destFile) throws IOException {
        try (InputStream is = new FileInputStream(sourceFile);
             OutputStream os = new FileOutputStream(destFile)) {
            byte[] buffer = new byte[1024];
            int length;
            while ((length = is.read(buffer)) > 0) {
                os.write(buffer, 0, length);
            }
        }
    }
}
