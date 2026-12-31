// 二进制导出
export function downloadBlob(blob:Blob, res:any) {
  const reader = new FileReader();
  reader.readAsDataURL(blob);
  reader.onload = function () {
    const a = document.createElement('a');
    const fileName =  (res.headers['content-disposition'] ? res.headers['content-disposition'].split(';')[1]
      .split('=')[1] : `${new Date().getTime()}.zip`);
    const url = window.URL.createObjectURL(blob);
    a.download = decodeURIComponent(fileName); // 解码
    a.href = url;
// a.href = e.target.result;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
  };
}
