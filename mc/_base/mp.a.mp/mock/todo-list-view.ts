import { MockMethod } from 'vite-plugin-mock';

export default [
  // 待处理事项列表数据视图
  {
    url: '/api-mock/mp/Todo/ListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 20, jsFunc } = body;

      // 模拟数据
      const mockData = [
        {
          id: 1,
          name: '待审核商户',
          desc: '有新的商户申请需要审核',
          code: 'MERCHANT_AUDIT',
          url: '/Mall/MerchantAudit',
          creater: '系统',
          updator: '管理员',
          createTime: '2024-01-15 10:30:25',
          updateTime: '2024-01-16 14:30:25',
          status: 1
        },
        {
          id: 2,
          name: '待处理退款',
          desc: '有新的退款申请需要处理',
          code: 'REFUND',
          url: '/Order/RefundOrderList',
          creater: '',
          updator: '',
          createTime: '2024-01-16 09:15:42',
          updateTime: '2024-01-16 09:15:42',
          status: 1
        },
        {
          id: 3,
          name: '待审核商品',
          desc: '有新上传的商品需要审核',
          code: 'GOODS_AUDIT',
          url: '/Goods/GoodsAuditList',
          creater: '张三',
          updator: '李四',
          createTime: '2024-01-17 16:45:18',
          updateTime: '2024-01-18 11:20:33',
          status: 1
        },
        {
          id: 4,
          name: '待处理投诉',
          desc: '有新的用户投诉需要处理',
          code: 'COMPLAINT',
          url: '/Service/ComplaintList',
          creater: '王五',
          updator: null,
          createTime: '2024-01-18 14:10:00',
          updateTime: '2024-01-18 14:10:00',
          status: 1
        },
        {
          id: 5,
          name: '待处理提现',
          desc: '有新的提现申请需要处理',
          code: 'WITHDRAW',
          url: '/Finance/WithdrawList',
          creater: '赵六',
          updator: '管理员',
          createTime: '2024-01-19 10:00:00',
          updateTime: '2024-01-20 15:30:00',
          status: 1
        }
      ];

      // 分页处理
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = mockData.slice(startIndex, endIndex);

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
  // 待处理事项保存
  {
    url: '/api-mock/mp/Todo/TodoDoEdit',
    method: 'post',
    response: ({ query, body }) => {
      const { postData, similarCode, similarName } = body;

      // 解析postData
      let data = {};
      try {
        if (postData) {
          data = JSON.parse(decodeURIComponent(postData));
        }
      } catch (e) {
        // 解析失败使用空对象
      }

      // 模拟验证逻辑
      if (data.Code === 'MERCHANT_AUDIT' && similarCode === 'false') {
        return {
          m: 0,
          e: '保存失败,所属类型重复',
          d: {}
        };
      }

      if (data.Name === '测试名称' && similarName === 'false') {
        return {
          m: 0,
          e: '保存失败,名称重复',
          d: {}
        };
      }

      // 返回成功
      return {
        m: 1,
        e: '',
        d: {
          success: true,
          todoDict: {
            id: data.ID || 1,
            name: data.Name,
            desc: data.Desc,
            code: data.Code,
            url: data.Url
          }
        }
      };
    }
  },
  // 待处理事项状态更新（删除）
  {
    url: '/api-mock/mp/Todo/UpdateStatus',
    method: 'post',
    response: ({ query, body }) => {
      const { id } = body;

      return {
        m: 1,
        e: '',
        d: true
      };
    }
  },
  // 待处理事项类型列表（用于下拉选择）
  {
    url: '/api-mock/mp/Todo/GetTodoTypeList',
    method: 'post',
    response: ({ query, body }) => {
      const mockData = [
        { value: 'MERCHANT_AUDIT', text: '商户审核' },
        { value: 'REFUND', text: '退款处理' },
        { value: 'GOODS_AUDIT', text: '商品审核' },
        { value: 'COMPLAINT', text: '投诉处理' },
        { value: 'WITHDRAW', text: '提现处理' },
        { value: 'ORDER_ABNORMAL', text: '异常订单' },
        { value: 'QUALITY_ISSUE', text: '质量问题' }
      ];

      return {
        m: 1,
        e: '',
        d: {
          data: mockData,
          totalCount: mockData.length,
          page: 1,
          pageSize: 20
        }
      };
    }
  }
] as MockMethod[];