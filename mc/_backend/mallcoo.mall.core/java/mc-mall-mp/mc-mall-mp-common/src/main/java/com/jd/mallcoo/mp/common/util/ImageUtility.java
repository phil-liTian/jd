package com.jd.mallcoo.mp.common.util;

import jakarta.annotation.PostConstruct;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.nio.file.Path;
import java.nio.file.Paths;

/**
 * 图片处理工具类
 * 对应 C#: Mc.Web.Util.ImageUtility
 */
@Component
public class ImageUtility {

    /**
     * 图片缩放类型枚举
     */
    public enum PhotoResizeTypeEnum {
        /** 等比缩放 */
        Scaling(0),
        /** 裁剪 */
        Cut(1),
        /** 补白 */
        FillWhite(2),
        /** 以宽度为准进行等比缩放 */
        WidthBase(3),
        /** 以高度为准进行等比缩放 */
        HeightBase(4);

        private final int value;

        PhotoResizeTypeEnum(int value) {
            this.value = value;
        }

        public int getValue() {
            return value;
        }
    }

    /**
     * 水印位置枚举
     * 对齐 C# Mc.Web.Util.WatermarkTypeEnum（反编译确认值：Transversely=0, Middle=1, BottomRight=2）
     */
    public enum WatermarkTypeEnum {
        /** 横切 */
        Transversely(0),
        /** 居中 */
        Middle(1),
        /** 右下角 */
        BottomRight(2);

        private final int value;

        WatermarkTypeEnum(int value) {
            this.value = value;
        }

        public int getValue() {
            return value;
        }
    }

    /**
     * 水印类型枚举
     */
    public enum WatermarkEnum {
        /** 无水印 */
        None(0),
        /** 写字楼水印 */
        Xiezilou(1),
        /** 旅游地产水印 */
        Travel(2),
        /** 商业地产水印 */
        Commercial(3),
        /** 海外地产水印 */
        Haiwai(4);

        private final int value;

        WatermarkEnum(int value) {
            this.value = value;
        }

        public int getValue() {
            return value;
        }
    }

    /** 动态图片路径 */
    private static String photoResizePath;

    /** 大文件路径 */
    private static String fileResizePath;

    /** 视频文件路径 */
    private static String videoFileResizePath;

    /** 是否使用数据中心 */
    private static Boolean isDataCenter;

    @Value("${image.service.path:https://i1.mallcoo.cn/}")
    private String dynamicImagePath;

    @Value("${big.file.path:}")
    private String bigFilePath;

    @Value("${video.file.path:}")
    private String videoFilePath;

    @Value("${photo.source:1}")
    private String photoSource;

    @PostConstruct
    public void init() {
        photoResizePath = dynamicImagePath;
        fileResizePath = bigFilePath;
        videoFileResizePath = videoFilePath;
        isDataCenter = "2".equals(photoSource);
    }

    /**
     * 获取图片自定义分辨率URL路径（简化版）
     *
     * @param photoUrl 图片保存路径
     * @return 图片URL
     */
    public static String getPhotoByUrl(String photoUrl) {
        return getPhotoByUrl(photoUrl, 0, 0, PhotoResizeTypeEnum.Scaling, WatermarkTypeEnum.Transversely, 0);
    }

    /**
     * 获取图片自定义分辨率URL路径
     *
     * @param photoUrl      图片保存路径
     * @param width         图片宽度
     * @param height        图片高度
     * @return 图片URL
     */
    public static String getPhotoByUrl(String photoUrl, int width, int height) {
        return getPhotoByUrl(photoUrl, width, height, PhotoResizeTypeEnum.Scaling, WatermarkTypeEnum.Transversely, 0);
    }

    /**
     * 获取图片自定义分辨率URL路径
     *
     * @param photoUrl      图片保存路径
     * @param width         图片宽度
     * @param height        图片高度
     * @param type          图片自定义类型枚举
     * @return 图片URL
     */
    public static String getPhotoByUrl(String photoUrl, int width, int height, PhotoResizeTypeEnum type) {
        return getPhotoByUrl(photoUrl, width, height, type, WatermarkTypeEnum.Transversely, 0);
    }

    /**
     * 获取图片自定义分辨率URL路径
     *
     * @param photoUrl      图片保存路径
     * @param width         图片宽度
     * @param height        图片高度
     * @param type          图片自定义类型枚举
     * @param watermarkType 图片水印类型
     * @param imageQuality  图片质量0--100
     * @return 图片URL
     */
    public static String getPhotoByUrl(String photoUrl, int width, int height,
                                       PhotoResizeTypeEnum type, WatermarkTypeEnum watermarkType, long imageQuality) {
        String photoByUrl = "";

        if (photoUrl == null || photoUrl.isEmpty()) {
            return photoByUrl;
        }

        if (photoResizePath == null || photoResizePath.isEmpty()) {
            return photoByUrl;
        }

        try {
            boolean resize = width > 0 && height > 0;
            String extName = getExtension(photoUrl);
            int index = photoUrl.indexOf("/");

            if (index > 0) {
                String str1 = photoUrl.substring(0, index);
                String str2 = photoUrl.substring(index).replace("/", "").replace(extName, "");

                if (resize) {
                    photoByUrl = String.format("%s%s/%s_%dx%d_%d_%d_%d%s",
                            photoResizePath, str1, str2,
                            width, height, type.getValue(), watermarkType.getValue(), imageQuality, extName);
                } else {
                    photoByUrl = String.format("%s%s/%s_%d%s",
                            photoResizePath, str1, str2,
                            watermarkType.getValue(), extName);
                }
            }
        } catch (Exception e) {
            // 忽略异常
        }

        if (photoByUrl.isEmpty()) {
            photoByUrl = getDefaultImageUrl(width, height, type);
        }

        return photoByUrl;
    }

    /**
     * 获取数据中心图片URL
     *
     * @param rootFolder    图片保存根文件夹
     * @param photoUrl      图片保存路径
     * @param width         图片宽度
     * @param height        图片高度
     * @param type          图片自定义类型枚举
     * @param watermarkType 水印类型
     * @param watermark     水印枚举
     * @return 图片URL
     */
    public static String getDCPhotoUrl(String rootFolder, String photoUrl, int width, int height,
                                       PhotoResizeTypeEnum type, WatermarkTypeEnum watermarkType, WatermarkEnum watermark) {
        String newUrl = "";

        try {
            if (photoUrl != null && !photoUrl.isEmpty()) {
                String extName = getExtension(photoUrl);
                photoUrl = photoUrl.replace("/", "").replace(extName, "");

                newUrl = String.format("http://get.file.dc.cric.com/SHLV%s_%dX%d_%d_%d_%d.jpg",
                        photoUrl, width, height, watermark.getValue(), 
                        getDataCenterWatermarkType(watermarkType), getDataCenterResizeType(type));
            }
        } catch (Exception e) {
            // 忽略异常
        }

        return newUrl;
    }

    /**
     * 格式化图片URL
     *
     * @param photoUrl 图片地址
     * @param width    宽（展示图片的2倍）
     * @param height   高（展示图片的2倍）
     * @param type     图片自定义类型
     * @return 图片URL
     */
    public static String formatImgUrl(String photoUrl, int width, int height, PhotoResizeTypeEnum type) {
        if (photoUrl == null || photoUrl.isEmpty() || photoResizePath == null || photoResizePath.isEmpty()) {
            return "//res.mallcoo.net/img/noimage1.png";
        }

        try {
            boolean resize = width > 0 && height > 0;
            String extName = getExtension(photoUrl);
            int index = photoUrl.indexOf("/");
            
            if (index > 0) {
                String headUrl = photoUrl.substring(0, index);
                String footUrl = photoUrl.substring(index);
                footUrl = footUrl.replace("/", "").replace(extName, "");

                if (resize) {
                    return String.format("%s%s/%s_%dx%d_%d_%d_%d%s", 
                            photoResizePath, headUrl, footUrl, 
                            width, height, type.getValue(), 0, 80, extName);
                } else {
                    return String.format("%s%s/%s_%d%s", 
                            photoResizePath, headUrl, footUrl, 0, extName);
                }
            }
        } catch (Exception e) {
            // 忽略异常
        }

        return "//res.mallcoo.net/img/noimage1.png";
    }

    /**
     * 获取图片完整URL
     *
     * @param url 图片虚拟路径
     * @return 完整URL
     */
    public static String getPhotoUrl(String url) {
        if (url == null || url.isEmpty()) {
            return "";
        }
        return photoResizePath + url;
    }

    /**
     * 获取上传图片原始名称
     *
     * @param photo 图片URL
     * @return 原始名称
     */
    public static String getOriginalPhoto(String photo) {
        if (photo == null || photo.isEmpty()) {
            return "";
        }
        
        int index = photo.indexOf('/', 8);
        if (index > 0) {
            return photo.substring(index + 1);
        }
        return photo;
    }

    /**
     * 获取大文件URL
     *
     * @param fileUrl  存储地址
     * @param fileType 文件类型（1:大文件；2:视频文件）
     * @return 文件URL
     */
    public static String getBigFileByUrl(String fileUrl, int fileType) {
        String fileResizePath;
        
        switch (fileType) {
            case 1:
                fileResizePath = ImageUtility.fileResizePath;
                break;
            case 2:
                fileResizePath = videoFileResizePath;
                break;
            default:
                return "";
        }

        if (fileUrl == null || fileUrl.isEmpty() || fileResizePath == null || fileResizePath.isEmpty()) {
            return "";
        }

        if (!fileResizePath.endsWith("/")) {
            fileResizePath = fileResizePath + "/";
        }

        try {
            String extName = getExtension(fileUrl);
            int index = fileUrl.indexOf("/");
            
            if (index > 0) {
                String headUrl = fileUrl.substring(0, index);
                String footUrl = fileUrl.substring(index);
                footUrl = footUrl.replace("/", "").replace(extName, "");

                return String.format("%s%s/%s%s", fileResizePath, headUrl, footUrl, extName);
            }
        } catch (Exception e) {
            // 忽略异常
        }

        return "";
    }

    // ==================== 私有方法 ====================

    /**
     * 获取数据中心裁剪方式
     */
    private static int getDataCenterResizeType(PhotoResizeTypeEnum resizeType) {
        switch (resizeType) {
            case Scaling:
                return 5;
            case FillWhite:
                return 4;
            case Cut:
                return 3;
            default:
                return 3;
        }
    }

    /**
     * 获取数据中心水印位置
     */
    private static int getDataCenterWatermarkType(WatermarkTypeEnum watermarkType) {
        switch (watermarkType) {
            case Middle:
                return 5;
            case Transversely:
                return 7;
            case BottomRight:
                return 8;
            default:
                return 7;
        }
    }

    /**
     * 获取数据中心水印
     */
    private static WatermarkEnum getDataCenterWatermark(int width, String rootFolder) {
        if (width == 1 || width > 300) {
            if (rootFolder != null) {
                switch (rootFolder.toLowerCase()) {
                    case "album":
                    case "shaitu":
                        return WatermarkEnum.Xiezilou;
                    case "travel":
                        return WatermarkEnum.Travel;
                    case "zupu":
                        return WatermarkEnum.Commercial;
                    case "overseas":
                        return WatermarkEnum.Haiwai;
                    default:
                        return WatermarkEnum.None;
                }
            }
        }
        return WatermarkEnum.None;
    }

    /**
     * 获取默认图片URL
     */
    private static String getDefaultImageUrl(int width, int height, PhotoResizeTypeEnum type) {
        return String.format("http://i1.mallcoo.cn/mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_%dx%d_%d_0_0.jpg",
                width, height, type.getValue());
    }

    /**
     * 获取文件扩展名
     */
    private static String getExtension(String filename) {
        if (filename == null || filename.isEmpty()) {
            return "";
        }
        int lastDot = filename.lastIndexOf('.');
        return lastDot > 0 ? filename.substring(lastDot) : "";
    }
}
