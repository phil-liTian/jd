import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Mall/CommentListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10 } = body;

      // 模拟评论数据
      const mockData = [
        {
          ID: 1001,
          RName: '星巴克咖啡',
          UserAvatar: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png',
          UserName: '张三',
          UserMobile: '138****1234',
          UserCardNo: 'MC20240001',
          Content: '服务态度很好，环境也不错，下次还会再来的！',
          Photo: '',
          PhotoList: [],
          Status: 1,
          CommentTime: '2024-03-15 14:30:25',
          ReplyContent: '感谢您的好评，期待您的下次光临！',
          ReplyUser: '管理员',
          ReplyTime: '2024-03-15 16:00:00'
        },
        {
          ID: 1002,
          RName: '肯德基',
          UserAvatar: '',
          UserName: '李四',
          UserMobile: '139****5678',
          UserCardNo: 'MC20240002',
          Content: '味道一般，等了很久才上菜，希望能改进一下服务速度。',
          Photo: '',
          PhotoList: [],
          Status: 1,
          CommentTime: '2024-03-16 09:15:42',
          ReplyContent: '',
          ReplyUser: '',
          ReplyTime: ''
        },
        {
          ID: 1003,
          RName: '优衣库',
          UserAvatar: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png',
          UserName: '王五',
          UserMobile: '137****9012',
          UserCardNo: 'MC20240003',
          Content: '衣服质量不错，价格也合理，推荐！',
          Photo: 'https://i0.mallcoo.net/public/cms/mp/img/sample1.jpg',
          PhotoList: [
            {
              thumbSrc: 'https://i0.mallcoo.net/public/cms/mp/img/sample1_thumb.jpg',
              bigSrc: 'https://i0.mallcoo.net/public/cms/mp/img/sample1.jpg'
            }
          ],
          Status: 1,
          CommentTime: '2024-03-17 16:45:18',
          ReplyContent: '谢谢您的支持！',
          ReplyUser: '客服小王',
          ReplyTime: '2024-03-17 18:20:00'
        },
        {
          ID: 1004,
          RName: '海底捞',
          UserAvatar: '',
          UserName: '赵六',
          UserMobile: '136****3456',
          UserCardNo: 'MC20240004',
          Content: '这家店已经关门了，评论无效。',
          Photo: '',
          PhotoList: [],
          Status: -1,
          CommentTime: '2024-03-18 11:20:33',
          ReplyContent: '',
          ReplyUser: '',
          ReplyTime: ''
        },
        {
          ID: 1005,
          RName: '必胜客',
          UserAvatar: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png',
          UserName: '孙七',
          UserMobile: '135****7890',
          UserCardNo: 'MC20240005',
          Content: '披萨很好吃，服务员态度也很好，五星好评！',
          Photo: 'https://i0.mallcoo.net/public/cms/mp/img/sample2.jpg,https://i0.mallcoo.net/public/cms/mp/img/sample3.jpg',
          PhotoList: [
            {
              thumbSrc: 'https://i0.mallcoo.net/public/cms/mp/img/sample2_thumb.jpg',
              bigSrc: 'https://i0.mallcoo.net/public/cms/mp/img/sample2.jpg'
            },
            {
              thumbSrc: 'https://i0.mallcoo.net/public/cms/mp/img/sample3_thumb.jpg',
              bigSrc: 'https://i0.mallcoo.net/public/cms/mp/img/sample3.jpg'
            }
          ],
          Status: 1,
          CommentTime: '2024-03-19 13:55:47',
          ReplyContent: '',
          ReplyUser: '',
          ReplyTime: ''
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
          pageSize: Number(pageSize),
          defaultAvatarSrc: 'https://i0.mallcoo.net/public/cms/mp/img/default_avatar.png'
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/CommentReply',
    method: 'post',
    response: ({ body }) => {
      return {
        m: 1,
        e: '',
        success: true
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/BatchReplyComment',
    method: 'post',
    response: ({ body }) => {
      return {
        m: 1,
        e: '',
        success: true
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/BatchDeleteComment',
    method: 'post',
    response: ({ body }) => {
      return {
        m: 1,
        e: '',
        success: true
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/BatchResumedShowsComment',
    method: 'post',
    response: ({ body }) => {
      return {
        m: 1,
        e: '',
        success: true
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/ResumedShowsComment',
    method: 'post',
    response: ({ body }) => {
      return {
        m: 1,
        e: '',
        success: true
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/DeleteComment',
    method: 'post',
    response: ({ body }) => {
      return {
        m: 1,
        e: '',
        success: true
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/DialogListView',
    method: 'post',
    response: ({ body }) => {
      return {
        m: 1,
        e: '',
        d: {
          data: []
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Service/GetShopListByMall',
    method: 'post',
    response: ({ body }) => {
      return {
        shopList: [
          { ID: 1, Name: '星巴克咖啡' },
          { ID: 2, Name: '肯德基' },
          { ID: 3, Name: '优衣库' },
          { ID: 4, Name: '海底捞' },
          { ID: 5, Name: '必胜客' }
        ]
      };
    }
  }
] as MockMethod[];