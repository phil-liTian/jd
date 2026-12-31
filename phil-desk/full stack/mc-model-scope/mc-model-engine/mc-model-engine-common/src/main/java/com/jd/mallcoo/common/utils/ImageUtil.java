package com.jd.mallcoo.common.utils;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import javax.imageio.ImageIO;
import java.awt.Graphics2D;
import java.awt.RenderingHints;
import java.awt.geom.AffineTransform;
import java.awt.image.BufferedImage;
import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.InputStream;
import java.net.URL;

/**
 * 图片工具
 *
 * @author zhangzhiyang
 * @date 05 8月 2026
 */
public class ImageUtil {

    private static final Logger logger = LoggerFactory.getLogger(ImageUtil.class);

    public static byte[] ConvertToByteByUrl(String imageUrl) {
        try {
            if (imageUrl == null) {
                return null;
            }
            String newImageUrl = imageUrl;
            if (imageUrl.contains(".mallcoo.cn")) {
                newImageUrl = imageUrl.replace(".mallcoo.cn", ".mallcoo.cn/origin");
            }
            // 创建URL对象
            URL url = new URL(newImageUrl);
            // 打开连接
            InputStream in = url.openStream();
            ByteArrayOutputStream out = new ByteArrayOutputStream();

            // 创建一个缓冲区用于存储读取的数据
            byte[] buffer = new byte[4096];
            int n = -1;

            // 循环读取数据
            while ((n = in.read(buffer)) != -1) {
                // 将数据写入输出流
                out.write(buffer, 0, n);
            }
            // 关闭输入流
            in.close();

            // 输出流转换为字节数组
            byte[] imageBytes = out.toByteArray();
            // 关闭输出流
            out.close();
            return imageBytes;
        } catch (Exception ex) {
            return null;
        }
    }

    /**
     * 图片旋转（对齐参考实现 PIL Image.rotate(angle, expand=True)：正角度逆时针、扩展画布）
     *
     * <p>性能优化：多角度叠加为一次旋转，避免对同一张图反复解码/编码。
     * 仅归并非 null 且非 360 整数倍的角度后委托单次 {@link #rotate(byte[], Integer)}。</p>
     *
     * @param imageBytes 原图字节（JPEG/PNG）
     * @param angles     旋转角度（可多个，如模型角度 + 人工角度），null/360 整数倍跳过
     * @return 旋转后 JPEG 字节；原图无法解析或旋转失败时返回原字节（不阻断识别）
     */
    public static byte[] rotate(byte[] imageBytes, Integer... angles) {
        if (imageBytes == null || angles == null || angles.length == 0) {
            return imageBytes;
        }
        int sum = 0;
        boolean any = false;
        for (Integer angle : angles) {
            if (angle != null && angle % 360 != 0) {
                sum += angle;
                any = true;
            }
        }
        if (!any) {
            return imageBytes;
        }
        return rotate(imageBytes, sum);
    }

    /**
     * 图片旋转（对齐参考实现 PIL Image.rotate(angle, expand=True)：正角度逆时针、扩展画布）
     *
     * @param imageBytes 原图字节（JPEG/PNG）
     * @param angle      旋转角度，null/360 整数倍时不旋转
     * @return 旋转后 JPEG 字节；原图无法解析或旋转失败时返回原字节（不阻断识别）
     */
    public static byte[] rotate(byte[] imageBytes, Integer angle) {
        if (imageBytes == null || angle == null || angle % 360 == 0) {
            return imageBytes;
        }
        try {
            BufferedImage src = ImageIO.read(new ByteArrayInputStream(imageBytes));
            if (src == null) {
                logger.warn("图片旋转: 无法解析原图, 跳过旋转 angle={}", angle);
                return imageBytes;
            }
            // 归一化到 [0,360)，正角度逆时针（对齐 PIL）
            int normalized = ((angle % 360) + 360) % 360;
            BufferedImage rotated = (normalized % 90 == 0)
                    ? rotateRightAngle(src, normalized)
                    : rotateArbitrary(src, normalized);

            ByteArrayOutputStream out = new ByteArrayOutputStream();
            ImageIO.write(rotated, "jpg", out);
            return out.toByteArray();
        } catch (Exception e) {
            logger.warn("图片旋转失败, 返回原图 angle={}", angle, e);
            return imageBytes;
        }
    }

    /**
     * 直角旋转（90/180/270）：逐像素搬运，无浮点插值/抗锯齿，无损。normalized 为 [0,360) 且为 90 的整数倍，逆时针方向。
     */
    private static BufferedImage rotateRightAngle(BufferedImage src, int normalized) {
        int w = src.getWidth();
        int h = src.getHeight();
        int[] srcPixels = src.getRGB(0, 0, w, h, null, 0, w);
        // 90/270 宽高互换，180 尺寸不变
        int outW = (normalized == 180) ? w : h;
        int outH = (normalized == 180) ? h : w;
        int[] dstPixels = new int[outW * outH];
        for (int oy = 0; oy < outH; oy++) {
            for (int ox = 0; ox < outW; ox++) {
                int srcX;
                int srcY;
                switch (normalized) {
                    case 90:
                        srcX = w - 1 - oy;
                        srcY = ox;
                        break;
                    case 180:
                        srcX = w - 1 - ox;
                        srcY = h - 1 - oy;
                        break;
                    default:
                        // 270
                        srcX = oy;
                        srcY = h - 1 - ox;
                        break;
                }
                dstPixels[oy * outW + ox] = srcPixels[srcY * w + srcX];
            }
        }
        BufferedImage rotated = new BufferedImage(outW, outH, BufferedImage.TYPE_INT_RGB);
        rotated.setRGB(0, 0, outW, outH, dstPixels, 0, outW);
        return rotated;
    }

    /**
     * 任意角度旋转：仿射变换 + 双线性插值，扩展画布保留全部内容（同 PIL expand=True）。
     */
    private static BufferedImage rotateArbitrary(BufferedImage src, int normalized) {
        double rad = Math.toRadians(normalized);
        int w = src.getWidth();
        int h = src.getHeight();
        int outW = (int) Math.ceil(Math.abs(w * Math.cos(rad)) + Math.abs(h * Math.sin(rad)));
        int outH = (int) Math.ceil(Math.abs(w * Math.sin(rad)) + Math.abs(h * Math.cos(rad)));

        BufferedImage rotated = new BufferedImage(outW, outH, BufferedImage.TYPE_INT_RGB);
        Graphics2D g2d = rotated.createGraphics();
        g2d.setRenderingHint(RenderingHints.KEY_INTERPOLATION, RenderingHints.VALUE_INTERPOLATION_BILINEAR);
        // 平移到新画布中心后旋转。PIL rotate(正角度) 为逆时针，Java AffineTransform 正角度为顺时针，取反对齐参考实现
        AffineTransform tx = new AffineTransform();
        tx.translate(outW / 2.0, outH / 2.0);
        tx.rotate(-rad);
        tx.translate(-w / 2.0, -h / 2.0);
        g2d.drawImage(src, tx, null);
        g2d.dispose();
        return rotated;
    }
}
