import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/PQRTCodeV2/listView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallId, ticketName, pointName } = body;

      // 模拟小票二维码数据（V2 小驼峰命名，投放点内联到 pointList，下载状态内联到 isDownLoad）
      const mockData = [
        {
          id: 1,
          name: '一楼入口小票',
          mallId: mallId || 10296,
          dpType: 1,
          dpTypeDesc: '固定投放点',
          endTime: '2026-12-31 23:59:59',
          messageType: 1,
          messageTypeDesc: '文字消息',
          replyTitle: '感谢您的光临',
          jumpType: 1,
          jumpTypeDesc: '小程序',
          state: 1,
          stateDesc: '正常',
          createTime: '2026-01-15 10:30:00',
          isDownLoad: false,
          templateContent: { tempWH: { w: 100, h: 100 } },
          pointList: [
            { id: 101, smallTicketQrCodeId: 1, thirdPartyName: '一楼服务台', storeCount: 100 }
          ]
        },
        {
          id: 2,
          name: '二楼促销活动',
          mallId: mallId || 10296,
          dpType: 2,
          dpTypeDesc: '商户收银台',
          endTime: '2026-06-30 23:59:59',
          messageType: 1,
          messageTypeDesc: '文字消息',
          replyTitle: '欢迎再次光临',
          jumpType: 1,
          jumpTypeDesc: '小程序',
          state: 1,
          stateDesc: '正常',
          createTime: '2026-02-20 14:20:00',
          isDownLoad: true,
          templateContent: { tempWH: { w: 100, h: 100 } },
          pointList: [
            { id: 201, smallTicketQrCodeId: 2, thirdPartyName: '星巴克咖啡', storeCount: 200 }
          ]
        },
        {
          id: 3,
          name: '新店开业活动',
          mallId: mallId || 10296,
          dpType: 1,
          dpTypeDesc: '固定投放点',
          endTime: '2025-12-31 23:59:59',
          messageType: 1,
          messageTypeDesc: '文字消息',
          replyTitle: '新店开业有礼',
          jumpType: 1,
          jumpTypeDesc: '小程序',
          state: 0,
          stateDesc: '已过期',
          createTime: '2026-03-10 09:15:00',
          isDownLoad: true,
          templateContent: null,
          pointList: [
            { id: 301, smallTicketQrCodeId: 3, thirdPartyName: '南门入口', storeCount: 50 },
            { id: 302, smallTicketQrCodeId: 3, thirdPartyName: '北门入口', storeCount: 50 }
          ]
        },
        {
          id: 4,
          name: '美食节活动',
          mallId: mallId || 10296,
          dpType: 3,
          dpTypeDesc: '活动展位',
          endTime: '2026-05-30 23:59:59',
          messageType: 1,
          messageTypeDesc: '文字消息',
          replyTitle: '美食节优惠',
          jumpType: 1,
          jumpTypeDesc: '小程序',
          state: 1,
          stateDesc: '正常',
          createTime: '2026-04-05 16:45:00',
          isDownLoad: false,
          templateContent: { tempWH: { w: 100, h: 100 } },
          pointList: [
            { id: 401, smallTicketQrCodeId: 4, thirdPartyName: '中庭美食展位', storeCount: 300 }
          ]
        },
        {
          id: 5,
          name: '会员日推广',
          mallId: mallId || 10296,
          dpType: 2,
          dpTypeDesc: '商户收银台',
          endTime: '2026-12-15 23:59:59',
          messageType: 1,
          messageTypeDesc: '文字消息',
          replyTitle: '会员专享优惠',
          jumpType: 1,
          jumpTypeDesc: '小程序',
          state: 1,
          stateDesc: '正常',
          createTime: '2026-04-20 11:00:00',
          isDownLoad: true,
          templateContent: { tempWH: { w: 100, h: 100 } },
          pointList: [
            { id: 501, smallTicketQrCodeId: 5, thirdPartyName: '优衣库', storeCount: 150 },
            { id: 502, smallTicketQrCodeId: 5, thirdPartyName: '海底捞', storeCount: 150 }
          ]
        }
      ];

      // 简单过滤逻辑
      let filteredData = mockData;
      if (ticketName) {
        filteredData = filteredData.filter(item =>
          item.name.toLowerCase().includes(ticketName.toLowerCase())
        );
      }
      if (pointName) {
        filteredData = filteredData.filter(item =>
          item.pointList.some(p => p.thirdPartyName.includes(pointName))
        );
      }

      // 分页
      const totalCount = filteredData.length;
      const start = (Number(pageIndex) - 1) * Number(pageSize);
      const pageData = filteredData.slice(start, start + Number(pageSize));

      return {
        m: 1,
        e: 'success',
        d: {
          pageIndex: Number(pageIndex),
          pageSize: Number(pageSize),
          totalCount: totalCount,
          data: pageData
        }
      };
    },
  },
] as MockMethod[];