import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Mall/MallQAListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10 } = body;

      const defaultSrc = 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png';

      // 模拟意见反馈数据
      const mockData = [
        {
          ID: 1001,
          MallID: body.mallID || 10296,
          UID: 10001,
          UserName: '张峰先生',
          UserNickName: '小张',
          UserMobile: '138****1234',
          UserCardNo: 'MC20240001',
          UserPhoto: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png',
          UserPhotoSrc: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png',
          DefaultSrc: defaultSrc,
          JudgeName: '姓名/称呼：张峰先生',
          Content: '服务态度很好，环境也不错，下次还会再来的！希望能增加更多的活动和优惠。',
          PhotoList: [
            {
              Url: 'mc/sample1.jpg',
              thumbSrc: 'https://i0.mallcoo.net/public/cms/mp/img/sample1_thumb.jpg',
              bigSrc: 'https://i0.mallcoo.net/public/cms/mp/img/sample1.jpg'
            }
          ],
          Status: 1,
          SourceType: 1,
          SourceTypeName: '用户端',
          CreateTime: '2024-03-15T14:30:25',
          CreateTimeStr: '2024-03-15 14:30:25',
          ReContent: '感谢您的好评，期待您的下次光临！',
          ReUserName: '管理员',
          ReTime: '2024-03-15T16:00:00',
          ReTimeStr: '2024-03-15 16:00:00',
          RePhotoList: [],
          LableID: [1, 2],
          LableNames: '好评；服务',
          EncodedJson: encodeURIComponent(JSON.stringify({
            ID: 1001,
            MallID: body.mallID || 10296,
            UID: 10001,
            UserName: '张峰先生',
            UserNickName: '小张',
            UserMobile: '138****1234',
            UserCardNo: 'MC20240001',
            UserPhoto: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png',
            Content: '服务态度很好，环境也不错，下次还会再来的！',
            PhotoList: [{ Url: 'mc/sample1.jpg' }],
            ReContent: '感谢您的好评，期待您的下次光临！',
            RePhotoList: [],
            CreateTime: '2024-03-15T14:30:25'
          })).replace(/\+/g, '%20')
        },
        {
          ID: 1002,
          MallID: body.mallID || 10296,
          UID: 10002,
          UserName: '',
          UserNickName: '李四',
          UserMobile: '139****5678',
          UserCardNo: 'MC20240002',
          UserPhoto: '',
          UserPhotoSrc: '',
          DefaultSrc: defaultSrc,
          JudgeName: '姓名/称呼：',
          Content: '味道一般，等了很久才上菜，希望能改进一下服务速度。',
          PhotoList: [],
          Status: 1,
          SourceType: 1,
          SourceTypeName: '用户端',
          CreateTime: '2024-03-16T09:15:42',
          CreateTimeStr: '2024-03-16 09:15:42',
          ReContent: '',
          ReUserName: '',
          ReTime: '',
          ReTimeStr: '',
          RePhotoList: [],
          LableID: null,
          LableNames: '',
          EncodedJson: encodeURIComponent(JSON.stringify({
            ID: 1002,
            MallID: body.mallID || 10296,
            UID: 10002,
            UserName: '',
            UserNickName: '李四',
            UserMobile: '139****5678',
            UserCardNo: 'MC20240002',
            UserPhoto: '',
            Content: '味道一般，等了很久才上菜，希望能改进一下服务速度。',
            PhotoList: [],
            ReContent: '',
            RePhotoList: [],
            CreateTime: '2024-03-16T09:15:42'
          })).replace(/\+/g, '%20')
        },
        {
          ID: 1003,
          MallID: body.mallID || 10296,
          UID: 10003,
          UserName: '王五',
          UserNickName: '小王',
          UserMobile: '137****9012',
          UserCardNo: 'MC20240003',
          UserPhoto: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png',
          UserPhotoSrc: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png',
          DefaultSrc: defaultSrc,
          JudgeName: '姓名/称呼：王五',
          Content: '停车场太难找了，建议增加指引标识。',
          PhotoList: [],
          Status: -1,
          SourceType: 2,
          SourceTypeName: '客服台',
          CreateTime: '2024-03-17T16:45:18',
          CreateTimeStr: '2024-03-17 16:45:18',
          ReContent: '已反馈给物业部门，会尽快改善。',
          ReUserName: '客服小王',
          ReTime: '2024-03-17T18:20:00',
          ReTimeStr: '2024-03-17 18:20:00',
          RePhotoList: [],
          LableID: [3],
          LableNames: '建议',
          EncodedJson: encodeURIComponent(JSON.stringify({
            ID: 1003,
            MallID: body.mallID || 10296,
            UID: 10003,
            UserName: '王五',
            UserNickName: '小王',
            UserMobile: '137****9012',
            UserCardNo: 'MC20240003',
            UserPhoto: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png',
            Content: '停车场太难找了，建议增加指引标识。',
            PhotoList: [],
            ReContent: '已反馈给物业部门，会尽快改善。',
            RePhotoList: [],
            CreateTime: '2024-03-17T16:45:18'
          })).replace(/\+/g, '%20')
        },
        {
          ID: 1004,
          MallID: body.mallID || 10296,
          UID: 0,
          UserName: '赵六先生',
          UserNickName: '',
          UserMobile: '136****3456',
          UserCardNo: '',
          UserPhoto: '',
          UserPhotoSrc: '',
          DefaultSrc: defaultSrc,
          JudgeName: '姓名/称呼：赵六先生',
          Content: '空调温度太低了，夏天进来冷得受不了。',
          PhotoList: [],
          Status: 1,
          SourceType: 2,
          SourceTypeName: '客服台',
          CreateTime: '2024-03-18T11:20:33',
          CreateTimeStr: '2024-03-18 11:20:33',
          ReContent: '',
          ReUserName: '',
          ReTime: '',
          ReTimeStr: '',
          RePhotoList: [],
          LableID: [2],
          LableNames: '环境',
          EncodedJson: encodeURIComponent(JSON.stringify({
            ID: 1004,
            MallID: body.mallID || 10296,
            UID: 0,
            UserName: '赵六先生',
            UserNickName: '',
            UserMobile: '136****3456',
            UserCardNo: '',
            UserPhoto: '',
            Content: '空调温度太低了，夏天进来冷得受不了。',
            PhotoList: [],
            ReContent: '',
            RePhotoList: [],
            CreateTime: '2024-03-18T11:20:33'
          })).replace(/\+/g, '%20')
        },
        {
          ID: 1005,
          MallID: body.mallID || 10296,
          UID: 10005,
          UserName: '孙七',
          UserNickName: '孙小七',
          UserMobile: '135****7890',
          UserCardNo: 'MC20240005',
          UserPhoto: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png',
          UserPhotoSrc: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png',
          DefaultSrc: defaultSrc,
          JudgeName: '姓名/称呼：孙七',
          Content: '项目活动很丰富，但是人太多了，排队时间太长。',
          PhotoList: [
            {
              Url: 'mc/sample2.jpg',
              thumbSrc: 'https://i0.mallcoo.net/public/cms/mp/img/sample2_thumb.jpg',
              bigSrc: 'https://i0.mallcoo.net/public/cms/mp/img/sample2.jpg'
            },
            {
              Url: 'mc/sample3.jpg',
              thumbSrc: 'https://i0.mallcoo.net/public/cms/mp/img/sample3_thumb.jpg',
              bigSrc: 'https://i0.mallcoo.net/public/cms/mp/img/sample3.jpg'
            }
          ],
          Status: 1,
          SourceType: 1,
          SourceTypeName: '用户端',
          CreateTime: '2024-03-19T13:55:47',
          CreateTimeStr: '2024-03-19 13:55:47',
          ReContent: '',
          ReUserName: '',
          ReTime: '',
          ReTimeStr: '',
          RePhotoList: [],
          LableID: [1, 3],
          LableNames: '好评；建议',
          EncodedJson: encodeURIComponent(JSON.stringify({
            ID: 1005,
            MallID: body.mallID || 10296,
            UID: 10005,
            UserName: '孙七',
            UserNickName: '孙小七',
            UserMobile: '135****7890',
            UserCardNo: 'MC20240005',
            UserPhoto: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png',
            Content: '项目活动很丰富，但是人太多了，排队时间太长。',
            PhotoList: [{ Url: 'mc/sample2.jpg' }, { Url: 'mc/sample3.jpg' }],
            ReContent: '',
            RePhotoList: [],
            CreateTime: '2024-03-19T13:55:47'
          })).replace(/\+/g, '%20')
        }
      ];

      // 分页处理
      const start = (Number(pageIndex) - 1) * Number(pageSize);
      const end = start + Number(pageSize);
      const pageData = mockData.slice(start, end);

      return {
        m: 1,
        e: '',
        d: {
          data: pageData,
          totalCount: mockData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize)
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/MallQAFastReplyList',
    method: 'post',
    response: ({ body }) => {
      return {
        m: 1,
        e: '',
        d: {
          fastReplyList: [
            { ID: 1, Name: '感谢好评', Content: '感谢您的好评，我们会继续努力为您提供更好的服务！' },
            { ID: 2, Name: '已收到反馈', Content: '您的反馈我们已收到，会尽快处理，感谢您的宝贵意见！' },
            { ID: 3, Name: '已转相关部门', Content: '您好，您的反馈已转交相关部门处理，请耐心等待，谢谢！' },
            { ID: 4, Name: '抱歉打扰', Content: '非常抱歉给您带来不好的体验，我们会尽快改善。' }
          ]
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/GetLabAll',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
        data: [
          { ID: 1, LableName: '好评' },
          { ID: 2, LableName: '服务' },
          { ID: 3, LableName: '建议' },
          { ID: 4, LableName: '环境' },
          { ID: 5, LableName: '投诉' }
        ],
        msg: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/DeleteMallQA',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/ResumedShowsMallQA',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/AddMallQAAnswer',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/AddFeedback',
    method: 'post',
    response: ({ body }) => {
      return {
        code: 1,
        msg: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/ExportMallQAByCondition',
    method: 'get',
    response: ({ query }) => {
      return {
        mess: '任务创建成功，请稍后至下载列表页查看'
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/BatchReplyMallQA',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/BatchDeleteMallQA',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/BatchResumedShowsMallQA',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/GetLableModel',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
        data: [1, 3]
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/Labelled',
    method: 'post',
    response: ({ body }) => {
      return {
        Code: 200,
        msg: '操作成功'
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/Labelleds',
    method: 'post',
    response: ({ body }) => {
      return {
        Code: 200,
        msg: '操作成功'
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/LabSaveOperation',
    method: 'post',
    response: ({ body }) => {
      return {
        Code: 200,
        msg: '保存成功'
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/labIsNull',
    method: 'post',
    response: ({ body }) => {
      return {
        Code: 200,
        data: body.labName || '',
        msg: ''
      };
    }
  }
] as MockMethod[];