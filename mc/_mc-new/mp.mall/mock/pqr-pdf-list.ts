import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/pqr/PDFListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallID, txt_TimeBegin, txt_TimeEnd, selStatus } = body;
      
      // 模拟PDF导出数据
      const mockData = [
        {
          id: 1,
          index: 1,
          userName: 'admin',
          fileName: 'PDF_导出_20240101120000.pdf',
          status: 1,
          statusName: '导出成功',
          description: '导出成功',
          createTime: '2024-01-01 12:00:00',
          downloadUrl: '/download/PDF_导出_20240101120000.pdf',
          isDownLoad: true
        },
        {
          id: 2,
          index: 2,
          userName: 'admin',
          fileName: 'PDF_导出_20240102143000.pdf',
          status: 2,
          statusName: '导出中',
          description: '正在生成PDF文件',
          createTime: '2024-01-02 14:30:00',
          downloadUrl: '',
          isDownLoad: false
        },
        {
          id: 3,
          index: 3,
          userName: 'admin', 
          fileName: 'PDF_导出_20240103091500.pdf',
          status: 3,
          statusName: '导出失败',
          description: '数据量过大，导出超时',
          createTime: '2024-01-03 09:15:00',
          downloadUrl: '',
          isDownLoad: false
        },
        {
          id: 4,
          index: 4,
          userName: 'admin',
          fileName: 'PDF_导出_20240104164500.pdf',
          status: 1,
          statusName: '导出成功',
          description: '导出成功',
          createTime: '2024-01-04 16:45:00',
          downloadUrl: '/download/PDF_导出_20240104164500.pdf',
          isDownLoad: true
        }
      ];
      
      return {
        m: 1,
        e: '',
        d: {
          data: mockData,
          totalCount: mockData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize)
        }
      };
    }
  },
  {
    url: '/api-mock/mp/pqr/PDFListExportStatus',
    method: 'post',
    response: () => {
      return {
        m: 1,
        e: '',
        d: {
          data: {
            1: '导出成功',
            2: '导出中', 
            3: '导出失败'
          }
        }
      };
    }
  }
] as MockMethod[];