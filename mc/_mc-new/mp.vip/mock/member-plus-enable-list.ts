import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlus/EnableListView',
    method: 'post',
    response: () => {
      // 返回标准格式数据
      var mockData = {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: [
            {
              MemberPlusOperateType: 1,
              OperateTypeDesc: '恢复',
              Desc: '用户申请恢复会员权益',
              OperateName: '管理员张三',
              OperateTime: '2024-03-25 10:30:00'
            },
            {
              MemberPlusOperateType: 2,
              OperateTypeDesc: '冻结',
              Desc: '用户违反会员协议，进行冻结处理',
              OperateName: '管理员李四',
              OperateTime: '2024-03-20 15:45:00'
            },
            {
              MemberPlusOperateType: 1,
              OperateTypeDesc: '恢复',
              Desc: '用户申请恢复会员权益',
              OperateName: '管理员王五',
              OperateTime: '2024-03-18 09:15:00'
            }
          ],
          totalCount: 3,
          page: 1,
          pageSize: 10
        }
      };
      
      return mockData;
    },
  },
] as MockMethod[];