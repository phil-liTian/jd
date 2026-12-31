import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/WeixinMini/ListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallID } = body;

      // 模拟小程序授权数据
      const mockData = [
        {
          authorizer_appid: 'wx1234567890abcdef',
          requestDomain: 'example.com',
          wsrequestDomain: 'ws.example.com',
          uploadDomain: 'upload.example.com',
          downloadDomain: 'download.example.com',
          webviewDomain: 'webview.example.com'
        },
        {
          authorizer_appid: 'wxabcdef1234567890',
          requestDomain: 'test.com',
          wsrequestDomain: 'ws.test.com',
          uploadDomain: 'upload.test.com',
          downloadDomain: 'download.test.com',
          webviewDomain: 'webview.test.com'
        }
      ];

      return {
        m: 1,
        e: '',
        d: {
          data: mockData,
          totalCount: mockData.length,
          pageIndex: Number(pageIndex),
          pageSize: Number(pageSize)
        }
      };
    }
  },
  {
    url: '/api-mock/mp/WeixinMini/GetPreauthUrl',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID } = body;

      return {
        success: true,
        url: 'https://mp.weixin.qq.com/cgi-bin/componentloginpage?component_appid=xxx&pre_auth_code=xxx&auth_type=2&redirect_uri=xxx'
      };
    }
  },
  {
    url: '/api-mock/mp/WeixinMini/doAddServerDomain',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID, appID, requestDomain, wsrequestDomain, uploadDomain, downloadDomain } = body;

      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/WeixinMini/doAddWebviewDomain',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID, appID, domain } = body;

      return {
        success: true,
        err: ''
      };
    }
  }
] as MockMethod[];