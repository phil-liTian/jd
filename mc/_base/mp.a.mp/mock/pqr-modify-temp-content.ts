import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/PQR/PQRTCode/ModifyTempContent',
    method: 'get',
    response: ({ query }) => {
      const { id, mallid } = query;
      
      // 模拟小票二维码模板实体数据
      const mockTicketEntity = {
        id: Number(id) || 1,
        mallID: Number(mallid) || 10296,
        templateContent: {
          pageSelected: "1",
          tempSelected: "1",
          background: "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAA...",
          imgList: [],
          descList: "欢迎光临\n营业时间: 9:00-21:00\n地址: 项目一楼"
        }
      };
      
      const small_bg = mockTicketEntity.templateContent.background || '';
      const small_logo = JSON.stringify(mockTicketEntity.templateContent.imgList) || '';
      
      return {
        m: 1,
        e: '',
        d: {
          ticketEntity: mockTicketEntity,
          small_bg: small_bg,
          small_logo: small_logo
        }
      };
    },
  },
] as MockMethod[];