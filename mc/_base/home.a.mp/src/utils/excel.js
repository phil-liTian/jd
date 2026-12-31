export function export2Excel(content,fileName) {
    if (content.size==0) {
      this.$message.warning('无数据导出')
      return
    }
    var blob = new Blob([content])
    var fileName = fileName+'.xlsx' //要保存的文件名称
    if ('download' in document.createElement('a')) {
      // 非IE下载
      var elink = document.createElement('a')
      elink.download = fileName
      elink.style.display = 'none'
      elink.href = URL.createObjectURL(blob)
      document.body.appendChild(elink)
      elink.click()
      URL.revokeObjectURL(elink.href) // 释放URL 对象
      document.body.removeChild(elink)
    } else {
      // IE10+下载
      navigator.msSaveBlob(blob, fileName)
    }
  }
  

  export function exportExcel(content,fileName) {
    if (content.size==0) {
      this.$message.warning('无数据导出')
      return
    }
    var blob = new Blob([content])
    var fileName = fileName+'.xls' //要保存的文件名称
    if ('download' in document.createElement('a')) {
      // 非IE下载
      var elink = document.createElement('a')
      elink.download = fileName
      elink.style.display = 'none'
      elink.href = URL.createObjectURL(blob)
      document.body.appendChild(elink)
      elink.click()
      URL.revokeObjectURL(elink.href) // 释放URL 对象
      document.body.removeChild(elink)
    } else {
      // IE10+下载
      navigator.msSaveBlob(blob, fileName)
    }
  }

  export function exportExcelFromBase64(base64, fileName) {
    var bytes = window.atob(base64),
        n = bytes.length,
        u8arr = new Uint8Array(n);
    while (n--) {
        u8arr[n] = bytes.charCodeAt(n);
    }
    var blob = new Blob([u8arr], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
    var a = document.createElement("a");
    a.href = window.URL.createObjectURL(blob);
    a.download = fileName;
    document.body.appendChild(a);
    a.click();
}