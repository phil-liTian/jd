import { ElMessage } from 'element-plus'
export const exportBlob = (b, type = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet')=>{
    const blob = new Blob([b], { type });
    const url = window.URL.createObjectURL(blob);
    let link = document.createElement('a');
    link.href = url;
    link.click();
    window.URL.revokeObjectURL(url);
    link = null
    ElMessage.success('导出成功')
}