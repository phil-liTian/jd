import { MockMethod } from 'vite-plugin-mock';

interface SignListItem {
  ID: number;
  UID: number;
  CardNo: string;
  CardTypeId: number;
  CardTypeName: string;
  UserName: string;
  Mobile: string;
  SessionName: string;
  PSingleFieldValueList: Array<{
    Desc: string;
    Value: string;
  }>;
  SignTime: Date;
  SessionStartTime: Date;
  SessionEndTime: Date;
  Version: number;
  AuditStatus: number;
  AuditOperatorID: number;
  AuditOperator: string;
  IsConsumed: boolean;
  SignSource: number;
}

export default [
  {
    url: '/a/hui/Activity/SignListView',
    method: 'post',
    response: ({ body }) => {
      const {
        pageIndex = 1,
        pageSize = 10,
        MallId,
        promotionID,
        auditStatus,
        IsConsumed,
        StartTime,
        EndTime,
        SessionStartTime,
        SessionEndTime,
        sf,
        sd
      } = body;

      // 模拟数据
      const mockData: SignListItem[] = [];
      const totalCount = 85;

      for (let i = 0; i < pageSize; i++) {
        const index = (pageIndex - 1) * pageSize + i;
        if (index >= totalCount) break;

        mockData.push({
          ID: index + 1000,
          UID: 20000 + index,
          CardNo: `VIP${String(index + 1).padStart(6, '0')}`,
          CardTypeId: index % 3 + 1,
          CardTypeName: ['普通会员', '银卡会员', '金卡会员'][index % 3],
          UserName: `用户${index + 1}`,
          Mobile: `138${String(Math.floor(Math.random() * 100000000)).padStart(8, '0')}`,
          SessionName: `场次${index % 5 + 1}`,
          PSingleFieldValueList: [
            {
              Desc: '姓名',
              Value: `张三${index + 1}`
            },
            {
              Desc: '联系电话',
              Value: `138${String(Math.floor(Math.random() * 100000000)).padStart(8, '0')}`
            },
            {
              Desc: '备注',
              Value: '这是一个测试备注信息'
            }
          ],
          SignTime: new Date(2024, 2, 15 + index % 10, Math.floor(Math.random() * 24), Math.floor(Math.random() * 60)),
          SessionStartTime: new Date(2024, 2, 20, 14, 0),
          SessionEndTime: new Date(2024, 2, 20, 16, 0),
          Version: 2,
          AuditStatus: index % 4 + 1, // 1:待审核, 2:已通过, 3:未通过, 5:已取消
          AuditOperatorID: index % 3 === 0 ? 1001 : 0,
          AuditOperator: index % 3 === 0 ? '审核员A' : '',
          IsConsumed: index % 2 === 0,
          SignSource: index % 3 === 0 ? 2 : 1 // 1:线上报名, 2:线下报名
        });
      }

      // 根据审核状态筛选
      let filteredData = [...mockData];
      if (auditStatus) {
        filteredData = mockData.filter(item => item.AuditStatus === parseInt(auditStatus));
      }

      // 根据签到状态筛选
      if (IsConsumed !== '') {
        filteredData = filteredData.filter(item => item.IsConsumed === (IsConsumed === 'true'));
      }

      // 根据报名时间筛选
      if (StartTime && EndTime) {
        const startDate = new Date(StartTime);
        const endDate = new Date(EndTime);
        filteredData = filteredData.filter(item => {
          const signTime = new Date(item.SignTime);
          return signTime >= startDate && signTime <= endDate;
        });
      }

      // 根据场次时间筛选
      if (SessionStartTime && SessionEndTime) {
        const sessionStartDate = new Date(SessionStartTime);
        const sessionEndDate = new Date(SessionEndTime);
        filteredData = filteredData.filter(item => {
          const sessionStart = new Date(item.SessionStartTime);
          return sessionStart >= sessionStartDate && sessionStart <= sessionEndDate;
        });
      }

      // 排序处理
      if (sf) {
        filteredData.sort((a, b) => {
          let aVal: any = a[sf as keyof SignListItem];
          let bVal: any = b[sf as keyof SignListItem];
          
          if (aVal instanceof Date) {
            aVal = aVal.getTime();
            bVal = bVal.getTime();
          }
          
          if (sd === 'desc') {
            return bVal > aVal ? 1 : -1;
          } else {
            return aVal > bVal ? 1 : -1;
          }
        });
      }

      // 分页处理
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredData.slice(startIndex, endIndex);

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: mockData,
          totalCount: mockData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
] as MockMethod[];