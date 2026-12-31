import { ElMessage } from 'element-plus'

// 将对象转换为 GET 参数字符串
export const objectToQueryString = (obj) => {
    if (!obj || typeof obj !== 'object') return '';
    const params = new URLSearchParams();
    Object.keys(obj).forEach(key => {
        if (obj[key] !== null && obj[key] !== undefined) {
            params.append(key, obj[key]);
        }
    });
    return params.toString();
};

export const exportBlob = (params, url) => {
    // const blob = new Blob([b], { type });
    // const url = window.URL.createObjectURL(blob);
    const local = import.meta.env.VITE_local
    const queryString = typeof params === 'object' ? objectToQueryString(params) : params;
    const href = local + url + '?' + queryString
    console.log(href,'fff')
    let link = document.createElement('a');
    link.style.display = 'none'
    link.href = href;
    link.click();
    link = null
    ElMessage.success('导出成功')
}
