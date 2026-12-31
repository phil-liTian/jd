// 小程序列表接口
export default {
  url: '/api-mock/pqr/PQRCode/GetWeAppList',
  method: 'get',
  response: () => {
    return {
      m: 1,
      e: '',
      d: {
        data: [
          {
            AppID: 'wx1234567890abcdef',
            Name: '测试小程序1',
            Version: '1.0.0'
          },
          {
            AppID: 'wxabcdef1234567890',
            Name: '测试小程序2',
            Version: '2.0.1'
          },
          {
            AppID: 'wx0987654321fedcba',
            Name: '测试小程序3',
            Version: '1.2.3'
          }
        ]
      }
    }
  }
}