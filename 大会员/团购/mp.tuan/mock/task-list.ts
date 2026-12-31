import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/a/tuan/Order/TaskListView',
    method: 'post',
    response: () => {
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: [
            {
              id: 1,
              creator: 'admin',
              exportType: 1,
              exportTypeName: '团购订单',
              status: 2,
              statusName: '导出成功',
              createTime: '2024-01-15 14:30:00',
              completeTime: '2024-01-15 14:35:00',
              fileUrl: 'https://example.com/export/团购订单_20240115143000.xlsx',
              fileName: '团购订单_20240115143000.xlsx',
              recordCount: 1250,
              mallId: 10296
            },
            {
              id: 2,
              creator: 'admin',
              exportType: 2,
              exportTypeName: '团购退单',
              status: 1,
              statusName: '导出中',
              createTime: '2024-01-15 15:20:00',
              completeTime: '',
              fileUrl: '',
              fileName: '',
              recordCount: 0,
              mallId: 10296
            },
            {
              id: 3,
              creator: 'admin',
              exportType: 3,
              exportTypeName: '拼单',
              status: 3,
              statusName: '导出失败',
              createTime: '2024-01-15 16:10:00',
              completeTime: '2024-01-15 16:15:00',
              fileUrl: '',
              fileName: '',
              recordCount: 0,
              mallId: 10296
            },
            {
              id: 4,
              creator: 'admin',
              exportType: 6,
              exportTypeName: '团购列表',
              status: 2,
              statusName: '导出成功',
              createTime: '2024-01-14 10:30:00',
              completeTime: '2024-01-14 10:32:00',
              fileUrl: 'https://example.com/export/团购列表_20240114103000.xlsx',
              fileName: '团购列表_20240114103000.xlsx',
              recordCount: 580,
              mallId: 10296
            }
          ],
          totalCount: 4,
          page: 1,
          pageSize: 10
        }
      };
    }
  }
] as MockMethod[];