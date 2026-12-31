package com.jd.mallcoo.mp.task.core.service;


import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import com.jd.mallcoo.mp.task.core.repository.mongo.ExportExcelRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 导出Excel方法服务
 */
@Service
public class ExportExcelMethodService {

    @Autowired
    private ExportExcelRepository exportExcelRepository;

    /**
     * 查询要导数据的列
     *
     * @param exportExcelType 导出类型
     * @param pageIndex       页码
     * @param pageSize        页大
     * @return 导出Excel列表
     */
    public List<ExportExcel> getList(Integer exportExcelType, int pageIndex, int pageSize) {
        return exportExcelRepository.getList(exportExcelType, pageIndex, pageSize);
    }

    /**
     * 查询要导数据的列
     *
     * @param exportExcelType 导出类型
     * @return 导出Excel列表
     */
    public List<ExportExcel> getList(Integer exportExcelType) {
        return exportExcelRepository.getList(exportExcelType, 1, 100);
    }

    /**
     * 修改记录
     *
     * @param id              记录ID
     * @param exportExcelStatus 状
     * @param desc            描述
     * @param downLoadUrl     下载地址
     */
    private void modifyResult(Long id, Integer exportExcelStatus, String desc, String downLoadUrl) {
        exportExcelRepository.modifyResult(id, exportExcelStatus, desc, downLoadUrl);
    }

    /**
     * 导出失败记录失败原因
     *
     * @param id   记录ID
     * @param desc 失败描述
     */
    public void failure(Long id, String desc) {
        // ExportExcelStatus.Failure = -1
        modifyResult(id, -1, desc, "");
    }

    /**
     * 导出成功记录成功信息
     *
     * @param id          记录ID
     * @param desc        成功描述
     * @param downLoadUrl 下载地址
     */
    public void success(Long id, String desc, String downLoadUrl) {
        // ExportExcelStatus.ExportSuccess = 2
        modifyResult(id, 2, desc, downLoadUrl);
    }

    /**
     * 查此导出任务是否已经执行
     *
     * @param id 任务ID
     * @return false: 尚未执行, true: 已经执行
     */
    public Boolean checkExportIn(Long id) {
        return exportExcelRepository.checkExportIn(id);
    }

}
