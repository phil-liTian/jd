import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Mall/MallQAFastReplyListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 10 } = body;

      // 模拟快捷回复数据
      const allData = [
        {
          ID: 1,
          Name: '感谢反馈',
          Content: '感谢您的宝贵意见，我们会认真对待并尽快处理。'
        },
        {
          ID: 2,
          Name: '已收到',
          Content: '您好，您的反馈我们已经收到，相关部门正在处理中，请耐心等待。'
        },
        {
          ID: 3,
          Name: '联系客服',
          Content: '如有更多问题，请拨打客服热线400-XXX-XXXX，我们将竭诚为您服务。'
        },
        {
          ID: 4,
          Name: '已处理',
          Content: '您反馈的问题已经处理完毕，如仍有疑问请再次联系我们。'
        },
        {
          ID: 5,
          Name: '抱歉',
          Content: '非常抱歉给您带来了不便，我们会尽快改进。'
        }
      ];

      const start = (Number(pageIndex) - 1) * Number(pageSize);
      const end = start + Number(pageSize);
      const pageData = allData.slice(start, end);

      return {
        m: 1,
        e: '',
        d: {
          data: pageData,
          totalCount: allData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize)
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/DoEditMallQAFastReply',
    method: 'post',
    response: () => {
      return { success: true };
    }
  },
  {
    url: '/api-mock/mp/Mall/CheckReplyNameIsExist',
    method: 'post',
    response: () => {
      return { success: true };
    }
  },
  {
    url: '/api-mock/mp/Mall/DoDelMallQAFastReply',
    method: 'post',
    response: () => {
      return { success: true };
    }
  }
] as MockMethod[];