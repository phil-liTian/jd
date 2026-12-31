package com.jd.mallcoo.mp.user.pmsn.core.service;

import cn.hutool.core.io.FileUtil;
import com.jd.mallcoo.mall.service.ShopService;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.IDHelper;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.OptionSystemUtils;
import com.jd.mallcoo.mp.user.common.utils.QRCodeUtils;
import com.jd.mallcoo.mp.user.common.utils.ZipUtils;
import com.jd.mallcoo.mp.user.pmsn.core.dao.OpenUserDao;
import com.jd.mallcoo.mp.user.pmsn.core.dao.OpenUserQrCodeDao;
import com.jd.mallcoo.mp.user.pojo.OpenUser;
import com.jd.mallcoo.mp.user.pojo.OpenUserQrCode;
import lombok.NonNull;
import org.apache.poi.util.StringUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.io.support.PathMatchingResourcePatternResolver;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.awt.*;
import java.io.File;
import java.net.URLEncoder;
import java.util.List;

/**
 * @author damon
 * @date 2020-08-17
 */
@Service
public class OpenUserService {

    @Autowired
    private OpenUserDao openUserDao;

    @Autowired
    private OpenUserQrCodeDao openUserQrCodeDao;

    @Autowired
    private ShopService shopService;


    private final String DefaultPath = "D://openuser//codepic//";
    private final String LINUX_FONT_URL = "/usr/share/fonts/dejavu/simsun.ttf";

    /**
     * 新增批量开启信息记录
     *
     * @param userId   用户id
     * @param userName 用户登录名
     * @param password 用户密码
     * @param mallIds  商场id集合
     * @param shopIds  商户id集合
     */
    public void insert(long userId, @NonNull String userName, @NonNull String password, List<Long> mallIds, List<Long> shopIds) {
        OpenUser openUser = new OpenUser();
        openUser.setId(userId);
        openUser.setGuid(IDHelper.buildUUId32());
        if (!CollectionUtils.isEmpty(mallIds)) {
            openUser.setMallId(mallIds.get(0));
        }
        if (!CollectionUtils.isEmpty(shopIds)) {
            var shop = shopService.getShop(shopIds.get(0));
            if (shop != null) {
                openUser.setName(shop.getName());
            }
        }
        openUser.setUserName(userName);
        openUser.setUserPwd(password);
        openUserDao.insertOpenUser(openUser);
    }

    /**
     * 导出开户二维码
     */
    public void exportOpenUser(HttpServletRequest request, HttpServletResponse response, String mallId, String userId, String guid) throws BizException, Exception {

        Long mid = null;
        Long uid = null;
        if (mallId != null && !mallId.isEmpty()) {
            try {
                mid = Long.parseLong(mallId);
            } catch (Exception e) {
                throw new BizException(-1, "请传入正确的商场ID");
            }
        }
        if (userId != null && !userId.isEmpty()) {
            try {
                uid = Long.parseLong(userId);
            } catch (Exception e) {
                throw new BizException(-1, "请传入正确的用户ID");
            }

        }
        if ((mid == null || mid == 0) && (uid == null || uid == 0) && (guid == null || guid.isEmpty())) {
            throw new BizException(-1, "参数有误");
        }
        var openusers = openUserDao.listOpenUsers(mid, uid, guid);
        if (openusers == null || openusers.size() == 0) {
            throw new BizException(ExceptionEnum.EXPORT_DATA_ISNULL);
        }
        var randInt = Math.round(Math.random() * (1000000 - 100000) + 100000);
        var directory = DefaultPath + AuthContextUtil.getCurrentUser().getId() + "_" + mallId + "_" + randInt;
        File file = new File(directory);
        if (!file.exists()) {
            file.mkdirs();
        }

        var qrCode = openUserQrCodeDao.getLastOpenUserQrCode();
        var qrString = qrCode == null ? "" : qrCode.getQrString();

        Font fontFile;
        if (OptionSystemUtils.isLinux()) {
            fontFile = Font.createFont(Font.TRUETYPE_FONT, FileUtil.file(LINUX_FONT_URL));
        } else {
            fontFile = Font.createFont(Font.TRUETYPE_FONT, this.getClass().getResourceAsStream("/simsun.ttf"));
        }

        for (var openuser : openusers) {
            var shopName = openuser.getName();
            if (shopName == null || shopName.length() == 0) {
                shopName = "a";
            }
            shopName = shopName.replace(':', '\0').replace('\\', '\0').replace('/', '\0').replace('|', '\0').replace('.', '\0').replace('&', '\0').replace('·', '\0').replace('\'', '\0').replace(' ', '\0').replace('-', '\0').replace('\r', '\0').replace('\n', '\0');
            var picName = shopName + "_" + openuser.getUserName();
            var imagePath = directory + "//" + picName + ".png";
            try {
                QRCodeUtils.combinImage(openuser.getUserName(), openuser.getUserPwd(), openuser.getName(), qrString, imagePath, fontFile);
            } catch (Exception e) {

            }
        }
        response.setContentType("application/x-download");
        var fileName = URLEncoder.encode("开户二维码.zip", "UTF-8");
        response.setCharacterEncoding("UTF-8");
        response.addHeader("Content-Disposition", "attachment;filename=" + fileName);
        ZipUtils.toZip(directory, response.getOutputStream(), false);
        delFiles(file);
    }

    /**
     * 递归删除
     * 删除某个目录及目录下的所有子目录和文件
     *
     * @param file 文件或目录
     * @return 删除结果
     */
    public static boolean delFiles(File file) {
        boolean result = false;
        //目录
        if (file.isDirectory()) {
            File[] childrenFiles = file.listFiles();
            for (File childFile : childrenFiles) {
                result = delFiles(childFile);
                if (!result) {
                    return result;
                }
            }
        }
        //删除 文件、空目录
        result = file.delete();
        return result;
    }
}
