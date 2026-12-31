package com.jd.mallcoo.cardvoucher.mp.website.core;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import javax.annotation.PostConstruct;
import javax.imageio.IIOImage;
import javax.imageio.ImageIO;
import javax.imageio.ImageWriteParam;
import javax.imageio.ImageWriter;
import javax.imageio.stream.ImageOutputStream;
import java.awt.*;
import java.awt.image.BufferedImage;
import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.net.URL;
import java.net.URLConnection;
import java.util.Iterator;

/**
 * 图片工具类
 *
 * @author mallcoo
 */
@Component
public class ImageUtility {

    @Value("${photo.resize.path:}")
    private String photoResizePathConfig;

    @Value("${photo.source:}")
    private String photoSource;

    private static String PHOTO_RESIZE_PATH;
    private static Boolean IS_DATA_CENTER;

    @PostConstruct
    public void init() {
        PHOTO_RESIZE_PATH = photoResizePathConfig;
        IS_DATA_CENTER = "2".equals(photoSource);
    }

    /**
     * 切图
     *
     * @param originalImage 原图
     * @param targetWidth   目标宽度
     * @param targetHeight  目标高度
     * @return 切图后的图片
     */
    public static BufferedImage cutImage(Image originalImage, int targetWidth, int targetHeight) {
        int width = originalImage.getWidth(null);
        int height = originalImage.getHeight(null);
        int newWidth, newHeight;
        int cropX, cropY;

        if ((double) width / (double) height > (double) targetWidth / (double) targetHeight) {
            height = originalImage.getHeight(null);
            width = originalImage.getHeight(null) * targetWidth / targetHeight;
            cropX = (originalImage.getWidth(null) - width) / 2;
            cropY = 0;
        } else {
            width = originalImage.getWidth(null);
            height = originalImage.getWidth(null) * targetHeight / targetWidth;
            cropX = 0;
            cropY = (originalImage.getHeight(null) - height) / 2;
        }

        BufferedImage finalImage = new BufferedImage(targetWidth, targetHeight, BufferedImage.TYPE_INT_ARGB);
        Graphics2D graphic = finalImage.createGraphics();

        // 设置高质量插值法
        graphic.setRenderingHint(RenderingHints.KEY_INTERPOLATION, RenderingHints.VALUE_INTERPOLATION_BICUBIC);
        // 设置高质量,低速度呈现平滑程度
        graphic.setRenderingHint(RenderingHints.KEY_RENDERING, RenderingHints.VALUE_RENDER_QUALITY);
        graphic.setRenderingHint(RenderingHints.KEY_ANTIALIASING, RenderingHints.VALUE_ANTIALIAS_ON);

        // 清空画布并以透明背景色填充
        graphic.setComposite(AlphaComposite.Clear);
        graphic.fillRect(0, 0, targetWidth, targetHeight);
        graphic.setComposite(AlphaComposite.SrcOver);

        // 在指定位置并且按指定大小绘制原图片的指定部分
        graphic.drawImage(originalImage, 0, 0, targetWidth, targetHeight,
                cropX, cropY, cropX + width, cropY + height, null);
        graphic.dispose();

        return finalImage;
    }

    /**
     * 获取图片字节数组
     *
     * @param image 图片
     * @return 字节数组
     * @throws IOException IO异常
     */
    public static byte[] toByteArray(Image image) throws IOException {
        BufferedImage bufferedImage;
        if (image instanceof BufferedImage) {
            bufferedImage = (BufferedImage) image;
        } else {
            bufferedImage = new BufferedImage(
                    image.getWidth(null),
                    image.getHeight(null),
                    BufferedImage.TYPE_INT_ARGB);
            Graphics2D g = bufferedImage.createGraphics();
            g.drawImage(image, 0, 0, null);
            g.dispose();
        }

        ByteArrayOutputStream baos = new ByteArrayOutputStream();
        ImageIO.write(bufferedImage, "png", baos);
        baos.flush();
        byte[] imageBytes = baos.toByteArray();
        baos.close();
        return imageBytes;
    }

    /**
     * 根据Url获取图片
     *
     * @param url 图片URL
     * @return 图片
     * @throws IOException IO异常
     */
    public static Image getImage(String url) throws IOException {
        URLConnection connection = new URL(url).openConnection();
        connection.setConnectTimeout(5000);
        connection.setReadTimeout(5000);
        try (InputStream stream = connection.getInputStream()) {
            return ImageIO.read(stream);
        }
    }

    /**
     * 获取图片编码参数(用于控制图片生成的大小)
     *
     * @param quality 压缩质量比(1-100)
     * @return 图片输出流
     * @throws IOException IO异常
     */
    public static ByteArrayOutputStream compressImage(Image image, String format, float quality) throws IOException {
        ByteArrayOutputStream baos = new ByteArrayOutputStream();

        BufferedImage bufferedImage;
        if (image instanceof BufferedImage) {
            bufferedImage = (BufferedImage) image;
        } else {
            bufferedImage = new BufferedImage(
                    image.getWidth(null),
                    image.getHeight(null),
                    BufferedImage.TYPE_INT_RGB);
            Graphics2D g = bufferedImage.createGraphics();
            g.drawImage(image, 0, 0, null);
            g.dispose();
        }

        Iterator<ImageWriter> writers = ImageIO.getImageWritersByFormatName(format);
        if (!writers.hasNext()) {
            throw new IOException("No writer found for format: " + format);
        }

        ImageWriter writer = writers.next();
        try (ImageOutputStream ios = ImageIO.createImageOutputStream(baos)) {
            writer.setOutput(ios);
            ImageWriteParam param = writer.getDefaultWriteParam();
            if (param.canWriteCompressed()) {
                param.setCompressionMode(ImageWriteParam.MODE_EXPLICIT);
                param.setCompressionQuality(quality / 100f);
            }
            writer.write(null, new IIOImage(bufferedImage, null, null), param);
        } finally {
            writer.dispose();
        }

        return baos;
    }

    /**
     * 获取图片自定义分辨率URL路径
     *
     * @param rootFolder 图片保存根文件夹
     * @param photoUrl   图片保存路径
     * @return 图片URL
     */
    public static String getPhotoUrl(String rootFolder, String photoUrl) {
        return getPhotoUrl(rootFolder, photoUrl, 0, 0, PhotoResizeTypeEnum.SCALING);
    }

    /**
     * 获取图片自定义分辨率URL路径
     *
     * @param rootFolder 图片保存根文件夹
     * @param photoUrl   图片保存路径
     * @param width      图片宽度
     * @param height     图片高度
     * @return 图片URL
     */
    public static String getPhotoUrl(String rootFolder, String photoUrl, int width, int height) {
        return getPhotoUrl(rootFolder, photoUrl, width, height, PhotoResizeTypeEnum.SCALING);
    }

    /**
     * 获取图片自定义分辨率URL路径
     *
     * @param rootFolder 图片保存根文件夹
     * @param photoUrl   图片保存路径
     * @param width      图片宽度
     * @param height     图片高度
     * @param type       图片自定义类型枚举
     * @return 图片URL
     */
    public static String getPhotoUrl(String rootFolder, String photoUrl, int width, int height, PhotoResizeTypeEnum type) {
        return getPhotoUrl(rootFolder, photoUrl, width, height, type, WatermarkTypeEnum.TRANSVERSELY);
    }

    /**
     * 获取图片自定义分辨率URL路径
     *
     * @param rootFolder    图片保存根文件夹
     * @param photoUrl      图片保存路径
     * @param width         图片宽度
     * @param height        图片高度
     * @param type          图片自定义类型枚举
     * @param watermarkType 图片水印类型
     * @return 图片URL
     */
    public static String getPhotoUrl(String rootFolder, String photoUrl, int width, int height,
                                      PhotoResizeTypeEnum type, WatermarkTypeEnum watermarkType) {
        return getPhotoUrl(rootFolder, photoUrl, width, height, type, watermarkType, 90);
    }

    /**
     * 获取图片自定义分辨率URL路径
     *
     * @param rootFolder    图片保存根文件夹
     * @param photoUrl      图片保存路径
     * @param width         图片宽度
     * @param height        图片高度
     * @param type          图片自定义类型枚举
     * @param watermarkType 图片水印类型
     * @param imageQuality  图片质量0--100
     * @return 图片URL
     */
    public static String getPhotoUrl(String rootFolder, String photoUrl, int width, int height,
                                      PhotoResizeTypeEnum type, WatermarkTypeEnum watermarkType, long imageQuality) {
        if (IS_DATA_CENTER != null && IS_DATA_CENTER) {
            WatermarkEnum watermark = getDataCenterWatermark(1, rootFolder);
            return getDCPhotoUrl(rootFolder, photoUrl, width, height, type, watermarkType, watermark);
        } else {
            String newUrl = "";
            try {
                String photoResizePath = PHOTO_RESIZE_PATH;

                if (photoUrl != null && !photoUrl.isEmpty() && photoResizePath != null && !photoResizePath.isEmpty()) {
                    boolean resize = width > 0 && height > 0;
                    String extName = "";
                    int dotIndex = photoUrl.lastIndexOf('.');
                    if (dotIndex > 0) {
                        extName = photoUrl.substring(dotIndex);
                    }
                    photoUrl = photoUrl.replace("/", "").replace(extName, "");

                    if (resize) {
                        newUrl = String.format("%s%s/%s_%dx%d_%d_%d_%d%s",
                                photoResizePath, rootFolder, photoUrl, width, height,
                                type.getCode(), watermarkType.getCode(), imageQuality, extName);
                    } else {
                        newUrl = String.format("%s%s/%s_%d%s",
                                photoResizePath, rootFolder, photoUrl, watermarkType.getCode(), extName);
                    }
                }
            } catch (Exception ignored) {
            }
            return newUrl;
        }
    }

    /**
     * 根据Url获取图片路径
     *
     * @param photoUrl      图片保存路径
     * @param width         图片宽度
     * @param height        图片高度
     * @param type          图片自定义类型枚举
     * @param watermarkType 图片水印类型
     * @param imageQuality  图片质量0--100
     * @param isPngToJpg    是否需要把png格式转成jpg格式
     * @return 图片URL
     */
    public static String getPhotoByUrl(String photoUrl, double width, double height,
                                        PhotoResizeTypeEnum type, WatermarkTypeEnum watermarkType,
                                        long imageQuality, boolean isPngToJpg) {
        String photoResizePath = PHOTO_RESIZE_PATH;
        String newUrl = "";

        if (photoUrl != null && !photoUrl.isEmpty() && photoResizePath != null && !photoResizePath.isEmpty()) {
            boolean resize = width > 0 && height > 0;
            String extName = "";
            int dotIndex = photoUrl.lastIndexOf('.');
            if (dotIndex > 0) {
                extName = photoUrl.substring(dotIndex);
            }

            int index = photoUrl.indexOf("/");
            if (index > 0) {
                String headUrl = photoUrl.substring(0, index);
                String footUrl = photoUrl.substring(index);
                footUrl = footUrl.replace("/", "").replace(extName, "");

                if (isPngToJpg) {
                    extName = ".jpg";
                }
                if (resize) {
                    newUrl = String.format("%s%s/%s_%.0fx%.0f_%d_%d_%d%s",
                            photoResizePath, headUrl, footUrl, width, height,
                            type.getCode(), watermarkType.getCode(), imageQuality, extName);
                } else {
                    newUrl = String.format("%s%s/%s_%d%s",
                            photoResizePath, headUrl, footUrl, watermarkType.getCode(), extName);
                }
            }
        }
        return newUrl;
    }

    /**
     * 获取数据中心图片自定义分辨率URL路径
     *
     * @param rootFolder    图片保存根文件夹
     * @param photoUrl      图片保存路径
     * @param width         图片宽度
     * @param height        图片高度
     * @param type          图片自定义类型枚举
     * @param watermarkType 水印类型枚举
     * @param watermark     水印枚举
     * @return 图片URL
     */
    private static String getDCPhotoUrl(String rootFolder, String photoUrl, int width, int height,
                                         PhotoResizeTypeEnum type, WatermarkTypeEnum watermarkType, WatermarkEnum watermark) {
        String newUrl = "";
        try {
            if (photoUrl != null && !photoUrl.isEmpty()) {
                String extName = "";
                int dotIndex = photoUrl.lastIndexOf('.');
                if (dotIndex > 0) {
                    extName = photoUrl.substring(dotIndex);
                }
                photoUrl = photoUrl.replace("/", "").replace(extName, "");

                newUrl = String.format("http://get.file.dc.cric.com/SHLV%s_%dX%d_%d_%d_%d.jpg",
                        photoUrl, width, height, watermark.getCode(),
                        getDataCenterWatermarkType(watermarkType), getDataCenterResizeType(type));
            }
        } catch (Exception ignored) {
        }
        return newUrl;
    }

    /**
     * 获取数据中心裁剪方式
     *
     * @param resizeType 自定义裁剪方式
     * @return 裁剪方式代码
     */
    private static int getDataCenterResizeType(PhotoResizeTypeEnum resizeType) {
        switch (resizeType) {
            case SCALING:
                return 5;
            case FILL_UP:
                return 4;
            case CUT:
                return 3;
            default:
                return 3;
        }
    }

    /**
     * 获取数据中心水印位置
     *
     * @param watermarkType 水印类型
     * @return 水印位置代码
     */
    private static int getDataCenterWatermarkType(WatermarkTypeEnum watermarkType) {
        switch (watermarkType) {
            case MIDDLE:
                return 5;
            case TRANSVERSELY:
                return 7;
            case BOTTOM_RIGHT:
                return 8;
            default:
                return 7;
        }
    }

    /**
     * 获取数据中心水印图片
     *
     * @param width      图片宽度
     * @param rootFolder 文件夹
     * @return 水印枚举
     */
    private static WatermarkEnum getDataCenterWatermark(int width, String rootFolder) {
        if (width == 1 || width > 300) {
            if (rootFolder != null) {
                String folder = rootFolder.toLowerCase();
                switch (folder) {
                    case "album":
                    case "shaitu":
                        return WatermarkEnum.XIEZILOU;
                    case "travel":
                        return WatermarkEnum.TRAVEL;
                    case "zupu":
                        return WatermarkEnum.COMMERCIAL;
                    case "overseas":
                        return WatermarkEnum.HAIWAI;
                    default:
                        return WatermarkEnum.NONE;
                }
            }
        }
        return WatermarkEnum.NONE;
    }

    /**
     * 水印类型枚举
     */
    public enum WatermarkTypeEnum {
        /**
         * 横切
         */
        TRANSVERSELY(0),

        /**
         * 居中
         */
        MIDDLE(1),

        /**
         * 右下角
         */
        BOTTOM_RIGHT(2);

        private final int code;

        WatermarkTypeEnum(int code) {
            this.code = code;
        }

        public int getCode() {
            return code;
        }
    }

    /**
     * 水印图片枚举类
     */
    public enum WatermarkEnum {
        /**
         * 不要水印
         */
        NONE(0),

        /**
         * 写字楼水印
         */
        XIEZILOU(7),

        /**
         * 旅游地产水印
         */
        TRAVEL(9),

        /**
         * 商业地产水印
         */
        COMMERCIAL(11),

        /**
         * 海外地产水印
         */
        HAIWAI(12),

        /**
         * 旅游地产小号水印，用于摄影大展
         */
        TRAVEL_MINI(15);

        private final int code;

        WatermarkEnum(int code) {
            this.code = code;
        }

        public int getCode() {
            return code;
        }
    }

    /**
     * 图片自定义类型枚举
     */
    public enum PhotoResizeTypeEnum {
        /**
         * 等比缩放
         */
        SCALING(0),

        /**
         * 裁剪
         */
        CUT(1),

        /**
         * 补白
         */
        FILL_UP(2),

        /**
         * 以宽度为准进行等比缩放
         */
        WIDTH_BASE(3),

        /**
         * 以高度为准进行等比缩放
         */
        HEIGHT_BASE(4);

        private final int code;

        PhotoResizeTypeEnum(int code) {
            this.code = code;
        }

        public int getCode() {
            return code;
        }
    }
}
