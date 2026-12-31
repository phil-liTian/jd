package com.jd.mallcoo.mp.task.core.service;

import com.jd.mallcoo.mp.pojo.entity.pqrttask.GeneratePDF;
import com.jd.mallcoo.mp.task.core.repository.mongo.GeneratePDFRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 生成PDF服务
 */
@Service
public class GeneratePDFInfoService {

    @Autowired
    private GeneratePDFRepository generatePDFRepository;

    /**
     * 获取要导出PDF的数
     *
     * @return PDF数据列表
     */
    public List<GeneratePDF> getDownLoadListSync() {
        return generatePDFRepository.getDownLoadList();
    }

    /**
     * 修改状
     *
     * @param id     记录ID
     * @param status 状
     * @return 是否成功
     */
    public boolean modifyStatusSync(Long id, Integer status) {
        return generatePDFRepository.modifyStatus(id, status);
    }

    /**
     * 更改状
     *
     * @param id          记录ID
     * @param downloadUrl 下载地址
     * @param isDownLoad  是否已下
     * @param status      状
     * @param strErr      错误信息
     * @return 是否成功
     */
    public boolean modifyIsDownLoadSync(Long id, String downloadUrl, boolean isDownLoad, 
                                        Integer status, String strErr) {
        return generatePDFRepository.modifyIsDownLoad(id, downloadUrl, isDownLoad, status, strErr);
    }

}
