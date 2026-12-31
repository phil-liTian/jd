import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    // V2 接口：GET + 小驼峰参数 ticketId
    url: '/api-mock/mp/PQRTCodeV2/downLoadView',
    method: 'get',
    response: ({ query }) => {
      const { ticketId } = query;

      // 模拟小票二维码实体数据（V2 小驼峰命名）
      const ticketEntity = {
        id: Number(ticketId) || 1,
        mallId: 10296,
        name: "项目入口二维码",
        endTime: "2026-12-31 23:59:59",
        putInCouponManageId: 1,
        templateContent: {
          tempWH: {
            width: 50,
            height: 70
          },
          tempSelected: "0"
        }
      };

      return {
        m: 1,
        e: '',
        d: {
          ticketEntity: ticketEntity,
          needTemplate: false,
          message: '',
          canDownloadAll: false,
          canDownloadUndownloaded: false,
          ticketInfoList: []
        }
      };
    },
  },
] as MockMethod[];
