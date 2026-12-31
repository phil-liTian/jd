package com.jd.mallcoo.mp.task.core.service;

import com.jd.mallcoo.mp.pojo.entity.pqrttask.GenerateQRCode;
import com.jd.mallcoo.mp.task.core.repository.mongo.GenerateQRCodeRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 生成二维码数据服
 */
@Service
public class GenerateQRCodeService {

    @Autowired
    private GenerateQRCodeRepository generateQRCodeRepository;

    /**
     * 查询导出中的数据
     *
     * @return 二维码数据列
     */
    public List<GenerateQRCode> getExportInList() {
        return generateQRCodeRepository.getExportInList();
    }

    /**
     * 把未完成的数据并且状态为生成中的更改为排队中
     *
     * @param id     记录ID
     * @param status 状
     */
    public void modifyStatuByIDAIsCom(Long id, Integer status) {
        generateQRCodeRepository.modifyStatusByIdAndIsCom(id, status);
    }

    /**
     * 修改执行状
     *
     * @param id          记录ID
     * @param status      状
     * @param desc        描述
     * @param isComplete  是否完成
     */
    public void modifyStatus(Long id, Integer status, String desc, boolean isComplete) {
        generateQRCodeRepository.modifyStatus(id, status, desc, isComplete);
    }

    /**
     * 查询生存码的数据（同步）
     *
     * @return 二维码数据列
     */
    public List<GenerateQRCode> getListSync() {
        return generateQRCodeRepository.getListSync();
    }

    /**
     * 把排队中更改为导出中
     *
     * @param id     记录ID
     * @param status 更改状
     * @return 是否成功
     */
    public boolean modifyStatusQuSync(Long id, Integer status) {
        return generateQRCodeRepository.modifyStatusQueue(id, status);
    }

    /**
     * 修改状�（同步
     *
     * @param id         记录ID
     * @param desc       描述
     * @param isComplete 是否完成
     * @return 是否成功
     */
    public boolean modifyStateSync(Long id, String desc, boolean isComplete) {
        return generateQRCodeRepository.modifyState(id, desc, isComplete);
    }

    /**
     * 记录错误次数
     *
     * @param id          记录ID
     * @param desc        描述
     * @param errCount    错误次数
     * @param differCount 差异次数
     * @return 是否成功
     */
    public boolean modifyStateErrSync(Long id, String desc, int errCount, int differCount) {
        return generateQRCodeRepository.modifyStateErr(id, desc, errCount, differCount);
    }

    /**
     * 修改执行状�（同步
     *
     * @param id         记录ID
     * @param desc       描述
     * @param status     状
     * @param isComplete 是否完成
     * @return 是否成功
     */
    public boolean modifyStatusSync(Long id, String desc, Integer status, boolean isComplete) {
        return generateQRCodeRepository.modifyStatusSync(id, desc, status, isComplete);
    }

}
