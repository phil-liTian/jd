// 获取小程序二维码接口
export default {
  url: '/api-mock/pqr/PQRCode/GetWePQRCode',
  method: 'post',
  response: () => {
    return {
      m: 1,
      e: '',
      d: {
        base64String: 'data:image//png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==',
        fileName: 'wx1234567890abcdef.png'
      }
    }
  }
}