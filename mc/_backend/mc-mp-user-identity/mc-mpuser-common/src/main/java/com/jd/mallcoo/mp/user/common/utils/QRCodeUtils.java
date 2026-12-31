package com.jd.mallcoo.mp.user.common.utils;

import com.google.zxing.BarcodeFormat;
import com.google.zxing.EncodeHintType;
import com.google.zxing.MultiFormatWriter;
import com.google.zxing.common.BitMatrix;
import com.google.zxing.qrcode.decoder.ErrorCorrectionLevel;
import org.springframework.beans.factory.annotation.Value;

import javax.imageio.ImageIO;
import java.awt.*;
import java.awt.image.BufferedImage;
import java.io.File;
import java.util.Hashtable;

public class QRCodeUtils {
    private static final String CHARSET = "utf-8";
    private static final String IMG_TYPE = "PNG";
    private static final int QRCODE_SIZE = 860;

    /**
     * 生成二维码
     */
    private static BufferedImage createImage(String qrString) throws Exception {
        Hashtable<EncodeHintType, Object> hints = new Hashtable<EncodeHintType, Object>();
        hints.put(EncodeHintType.ERROR_CORRECTION, ErrorCorrectionLevel.H);
        hints.put(EncodeHintType.CHARACTER_SET, CHARSET);
        hints.put(EncodeHintType.MARGIN, 1);
        BitMatrix bitMatrix = new MultiFormatWriter().encode(qrString,
                BarcodeFormat.QR_CODE, QRCODE_SIZE, QRCODE_SIZE, hints);
        int width = bitMatrix.getWidth();
        int height = bitMatrix.getHeight();
        BufferedImage image = new BufferedImage(width, height,
                BufferedImage.TYPE_INT_RGB);
        for (int x = 0; x < width; x++) {
            for (int y = 0; y < height; y++) {
                image.setRGB(x, y, bitMatrix.get(x, y) ? 0xFF000000
                        : 0xFFFFFFFF);
            }
        }
        return image;
    }

    /**
     * 生成开户二维码引导图
     *
     * @param userName 商家账号
     * @param password 账号密码
     * @param shopName 商家名称
     * @param qrString 开户二维码地址
     * @param savePath 存储路径
     * @param font     字体
     */
    public static void combinImage(String userName, String password, String shopName, String qrString, String savePath, Font font) throws Exception {
        var qrCode = createImage(qrString);
        BufferedImage image = new BufferedImage(1606, 2126, BufferedImage.BITMASK);
        Graphics2D graphics = image.createGraphics();

        Font font1 = font.deriveFont(Font.BOLD, 100);
        Font font2 = font.deriveFont(Font.PLAIN, 62);
        graphics.setFont(font1);
        graphics.setColor(Color.BLACK);
        graphics.drawImage(qrCode, 310, 600, null);
        graphics.drawString("商家帐号激活码", 360, 200);
        graphics.setFont(font2);
        graphics.drawString("请用微信扫码,关注猫管家公众号", 290, 400);
        graphics.drawString("按引导三步激活您的帐号", 420, 500);
        graphics.drawString("商家：" + shopName, 300, 1675);
        graphics.drawString("账号：" + userName, 300, 1815);
        graphics.drawString("密码：" + password, 300, 1955);
        graphics.dispose();

        try {
            ImageIO.write(image, IMG_TYPE, new File(savePath));
        } catch (Exception e) {
            //ignore;
        }

    }

}
