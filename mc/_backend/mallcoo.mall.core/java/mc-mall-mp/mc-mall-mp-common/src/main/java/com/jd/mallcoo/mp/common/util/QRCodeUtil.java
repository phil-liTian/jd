package com.jd.mallcoo.mp.common.util;

import com.google.zxing.BarcodeFormat;
import com.google.zxing.EncodeHintType;
import com.google.zxing.WriterException;
import com.google.zxing.client.j2se.MatrixToImageWriter;
import com.google.zxing.common.BitMatrix;
import com.google.zxing.qrcode.QRCodeWriter;
import com.google.zxing.qrcode.decoder.ErrorCorrectionLevel;

import javax.imageio.ImageIO;
import java.awt.*;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.net.HttpURLConnection;
import java.net.URL;
import java.util.HashMap;
import java.util.Map;

/**
 * 二维码生成工具类
 * 对应 C#: Web.Util.QRCode
 */
public class QRCodeUtil {

    /**
     * 生成二维码图片
     *
     * @param content           二维码内容
     * @param width             宽度
     * @param height            高度
     * @param errorCorrectionLevel 容错级别
     * @return 二维码字节数组
     */
    public static byte[] generateQRCode(String content, int width, int height, ErrorCorrectionLevel errorCorrectionLevel) {
        try {
            QRCodeWriter qrCodeWriter = new QRCodeWriter();
            Map<EncodeHintType, Object> hints = new HashMap<>();
            hints.put(EncodeHintType.CHARACTER_SET, "UTF-8");
            hints.put(EncodeHintType.ERROR_CORRECTION, errorCorrectionLevel);
            // MARGIN=0 对齐 C# Web.Util.QRCode.CreateQrCodeImg（QrCodeEncodingOptions.set_Margin=0）
            hints.put(EncodeHintType.MARGIN, 0);

            BitMatrix bitMatrix = qrCodeWriter.encode(content, BarcodeFormat.QR_CODE, width, height, hints);

            ByteArrayOutputStream outputStream = new ByteArrayOutputStream();
            MatrixToImageWriter.writeToStream(bitMatrix, "PNG", outputStream);
            return outputStream.toByteArray();
        } catch (WriterException | IOException e) {
            throw new RuntimeException("生成二维码失败", e);
        }
    }

    /**
     * 生成带Logo的二维码图片
     *
     * @param content           二维码内容
     * @param width             宽度
     * @param height            高度
     * @param logoUrl           Logo图片URL
     * @param errorCorrectionLevel 容错级别
     * @return 二维码字节数组
     */
    public static byte[] generateQRCodeWithLogo(String content, int width, int height,
                                                String logoUrl, ErrorCorrectionLevel errorCorrectionLevel) {
        try {
            // 先生成基础二维码
            byte[] qrCodeBytes = generateQRCode(content, width, height, errorCorrectionLevel);
            BufferedImage qrCodeImage = ImageIO.read(new java.io.ByteArrayInputStream(qrCodeBytes));

            if (logoUrl == null || logoUrl.isEmpty()) {
                return qrCodeBytes;
            }

            // 下载Logo图片：对齐旧库，失败直接抛异常（不静默降级）
            BufferedImage logoImage = downloadImage(logoUrl);

            // 合成Logo
            BufferedImage combinedImage = combineLogo(qrCodeImage, logoImage);

            ByteArrayOutputStream outputStream = new ByteArrayOutputStream();
            ImageIO.write(combinedImage, "PNG", outputStream);
            return outputStream.toByteArray();
        } catch (IOException e) {
            throw new RuntimeException("生成带Logo的二维码失败", e);
        }
    }

    /**
     * 合成Logo到二维码
     * 对齐 C# ImageHelper.MergeQrImg + 旧库 QrCodeService.mergeQrImg：
     *   num  = 10 (logo 外侧透明留白)
     *   num2 = (int)((10 * qrWidth - 46 * 10) * 1f / 46f)  即 (10W-460)/46，logo 实际边长
     *   num3 = num2 + num  外层白底圆角矩形边长
     *   白底圆角矩形半径 = 7（对齐 C# CreateRoundedRectanglePath(rect, 7)）
     */
    private static BufferedImage combineLogo(BufferedImage qrCodeImage, BufferedImage logoImage) {
        int qrWidth = qrCodeImage.getWidth();
        int qrHeight = qrCodeImage.getHeight();

        int num = 10;
        int logoWidth = (int) ((10 * qrWidth - 46 * num) * 1f / 46f);
        // 保持 logo 原始宽高比缩放（对齐 C# headerImg.Resize(new SKImageInfo(num2, num2*h/w))）
        int logoHeight = logoWidth * logoImage.getHeight() / logoImage.getWidth();
        int boxSize = logoWidth + num; // num3：白底圆角矩形边长

        // 1. 缩放 logo
        Image scaledLogo = logoImage.getScaledInstance(logoWidth, logoHeight, Image.SCALE_SMOOTH);

        // 2. 在透明底上画白底圆角矩形 + 居中贴 logo
        BufferedImage logoBox = new BufferedImage(boxSize, boxSize, BufferedImage.TYPE_INT_ARGB);
        Graphics2D g2 = logoBox.createGraphics();
        g2.setComposite(AlphaComposite.Clear);
        g2.fillRect(0, 0, boxSize, boxSize);
        g2.setComposite(AlphaComposite.SrcOver);
        g2.setRenderingHint(RenderingHints.KEY_ANTIALIASING, RenderingHints.VALUE_ANTIALIAS_ON);
        // 白底圆角矩形，半径 7 对齐 C#
        g2.setColor(Color.WHITE);
        g2.fill(new RoundRectangle2D.Float(0, 0, boxSize - 1, boxSize - 1, 7, 7));
        // 居中绘制 logo
        int lx = (boxSize - logoWidth) / 2;
        int ly = (boxSize - logoHeight) / 2;
        g2.drawImage(scaledLogo, lx, ly, null);
        g2.dispose();

        // 3. 合成到二维码上（居中）
        BufferedImage combined = new BufferedImage(qrWidth, qrHeight, BufferedImage.TYPE_INT_ARGB);
        Graphics2D g = combined.createGraphics();
        g.drawImage(qrCodeImage, 0, 0, null);
        int x = (qrWidth - boxSize) / 2;
        int y = (qrHeight - boxSize) / 2;
        g.drawImage(logoBox, x, y, null);
        g.dispose();

        return combined;
    }

    /**
     * 下载图片
     * 对齐旧库 ImageService.getImageFromUrl：HTTP GET，非 200 视为失败抛异常
     */
    private static BufferedImage downloadImage(String imageUrl) throws IOException {
        URL url = new URL(imageUrl);
        HttpURLConnection conn = (HttpURLConnection) url.openConnection();
        conn.setConnectTimeout(5000);
        conn.setReadTimeout(10000);
        conn.setRequestMethod("GET");
        int code = conn.getResponseCode();
        if (code != 200) {
            throw new IOException("HTTP 请求失败，状态码: " + code);
        }
        try (InputStream is = conn.getInputStream()) {
            return ImageIO.read(is);
        } finally {
            conn.disconnect();
        }
    }

    /**
     * 生成二维码并转为Base64
     */
    public static String generateQRCodeBase64(String content, int width, int height) {
        byte[] bytes = generateQRCode(content, width, height, ErrorCorrectionLevel.M);
        return java.util.Base64.getEncoder().encodeToString(bytes);
    }
}
