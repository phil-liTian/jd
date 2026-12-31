package com.jd.mallcoo.custom.core.util;

import com.jd.mallcoo.custom.common.constants.UnlicensedConstants;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.concurrent.ThreadLocalRandom;

/**
 * 虚拟车牌生成工具类
 * 
 * 虚拟车牌格式：前缀 + 时间戳 + 随机数
 * 例如：VIR20260316123456789
 * 
 * @author mallcoo
 */
public class VirtualPlateGenerator {

    private static final DateTimeFormatter DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyyMMddHHmmss");
    private static final DateTimeFormatter FULL_FORMATTER = DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS");

    /**
     * 生成虚拟车牌号
     * 
     * @param prefix 车牌前缀，如果为空则使用默认前缀
     * @return 虚拟车牌号
     */
    public static String generate(String prefix) {
        String platePrefix = (prefix != null && !prefix.isEmpty()) ? prefix : UnlicensedConstants.VIRTUAL_PLATE_PREFIX;
        
        LocalDateTime now = LocalDateTime.now();
        String timestamp = now.format(FULL_FORMATTER);
        
        // 生成4位随机数
        int random = ThreadLocalRandom.current().nextInt(1000, 9999);
        
        return platePrefix + timestamp + random;
    }

    /**
     * 使用默认前缀生成虚拟车牌号
     * 
     * @return 虚拟车牌号
     */
    public static String generate() {
        return generate(null);
    }

    /**
     * 生成带停车场ID的虚拟车牌号
     * 
     * @param prefix 车牌前缀
     * @param parkingLotId 停车场ID
     * @return 虚拟车牌号
     */
    public static String generateWithParkingLotId(String prefix, String parkingLotId) {
        String platePrefix = (prefix != null && !prefix.isEmpty()) ? prefix : UnlicensedConstants.VIRTUAL_PLATE_PREFIX;
        
        LocalDateTime now = LocalDateTime.now();
        String timestamp = now.format(FULL_FORMATTER);
        
        // 使用停车场ID的后4位（如果有的话）作为随机数基数
        int randomBase = 1000;
        if (parkingLotId != null && parkingLotId.length() > 0) {
            try {
                String lastDigits = parkingLotId.length() >= 4 
                    ? parkingLotId.substring(parkingLotId.length() - 4) 
                    : parkingLotId;
                randomBase = Math.abs(lastDigits.hashCode() % 9000) + 1000;
            } catch (Exception e) {
                randomBase = 1000;
            }
        }
        
        int random = ThreadLocalRandom.current().nextInt(randomBase, randomBase + 999);
        if (random > 9999) {
            random = random - 9000;
        }
        
        return platePrefix + timestamp + random;
    }

    /**
     * 验证虚拟车牌号格式是否有效
     * 
     * @param plateNumber 虚拟车牌号
     * @return 是否有效
     */
    public static boolean isValid(String plateNumber) {
        if (plateNumber == null || plateNumber.isEmpty()) {
            return false;
        }
        
        // 检查前缀
        if (!plateNumber.startsWith(UnlicensedConstants.VIRTUAL_PLATE_PREFIX)) {
            return false;
        }
        
        // 检查长度：前缀(3) + 时间戳(17) + 随机数(4) = 24
        if (plateNumber.length() != 24) {
            return false;
        }
        
        // 检查时间戳部分是否为数字
        String timestampPart = plateNumber.substring(3, 20);
        String randomPart = plateNumber.substring(20);
        
        try {
            Long.parseLong(timestampPart);
            Integer.parseInt(randomPart);
            return true;
        } catch (NumberFormatException e) {
            return false;
        }
    }

    /**
     * 从虚拟车牌号中提取时间戳
     * 
     * @param plateNumber 虚拟车牌号
     * @return 生成时间，如果格式不正确返回null
     */
    public static LocalDateTime extractTimestamp(String plateNumber) {
        if (!isValid(plateNumber)) {
            return null;
        }
        
        try {
            String timestampStr = plateNumber.substring(3, 20);
            return LocalDateTime.parse(timestampStr, FULL_FORMATTER);
        } catch (Exception e) {
            return null;
        }
    }
}