// 小程序二维码构建初始化接口
export default {
  url: '/api-mock/pqr/PQRCode/PQRBuildWeAppInit',
  method: 'get',
  response: () => {
    return {
      m: 1,
      e: '',
      d: {
        title: '新增小程序二维码',
        mallID: 10296,
        version: new Date().getTime(),
        weAppData: [
          {
            AppID: 'wx1234567890abcdef',
            Name: '测试小程序1',
            Version: '1.0.0'
          },
          {
            AppID: 'wxabcdef1234567890',
            Name: '测试小程序2',
            Version: '2.0.1'
          }
        ],
        weAppID: 'wx1234567890abcdef',
        weAppDataList: [
          { Item1: '9cm', Item2: 280, Item3: '0.5m' },
          { Item1: '12cm', Item2: 344, Item3: '0.8m' },
          { Item1: '15cm', Item2: 430, Item3: '1m' },
          { Item1: '30cm', Item2: 860, Item3: '1.5m' },
          { Item1: '50cm', Item2: 1280, Item3: '2.5m' }
        ]
      }
    }
  }
}