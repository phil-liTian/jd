import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    // V2 接口：POST + JSON，参数小驼峰 ticketId
    url: '/api-mock/mp/PQRTCodeV2/deliveryPoints/page',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, ticketId } = body;

      // 模拟投放点列表数据（V2 小驼峰命名，已生成/已下载内联到 generateCount/downloadCount）
      const mockData = [
        {
          id: 1,
          mallId: 10296,
          smallTicketQrCodeId: Number(ticketId) || 1,
          thirdPartyName: "主入口",
          storeCount: 100,
          generateCount: 100,
          downloadCount: 50
        },
        {
          id: 2,
          mallId: 10296,
          smallTicketQrCodeId: Number(ticketId) || 1,
          thirdPartyName: "一层扶梯口",
          storeCount: 80,
          generateCount: 0,
          downloadCount: 0,
          generateTask: {
            id: 102,
            deliveryPointId: 2,
            status: 1,
            statusDesc: "排队中",
            isComplate: false,
            isBackGroudOpe: false,
            desc: ""
          }
        },
        {
          id: 3,
          mallId: 10296,
          smallTicketQrCodeId: Number(ticketId) || 1,
          thirdPartyName: "二层服务台",
          storeCount: 50,
          generateCount: 30,
          downloadCount: 0,
          generateTask: {
            id: 103,
            deliveryPointId: 3,
            status: 2,
            statusDesc: "导出中",
            isComplate: false,
            isBackGroudOpe: false,
            desc: ""
          }
        },
        {
          id: 4,
          mallId: 10296,
          smallTicketQrCodeId: Number(ticketId) || 1,
          thirdPartyName: "地下停车场",
          storeCount: 200,
          generateCount: 200,
          downloadCount: 200
        }
      ];

      // 简单分页处理
      const start = (Number(pageIndex) - 1) * Number(pageSize);
      const end = start + Number(pageSize);
      const pageData = mockData.slice(start, end);

      return {
        m: 1,
        e: '',
        d: {
          pageIndex: Number(pageIndex),
          pageSize: Number(pageSize),
          totalCount: mockData.length,
          data: pageData
        }
      };
    },
  },
] as MockMethod[];
