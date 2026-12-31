import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/PQR/PQRTCode/SetTempContentInit',
    method: 'get',
    response: ({ query }) => {
      const { id, mallid } = query;
      
      return {
        m: 1,
        e: '',
        d: {
          SmallTicketQRCID: id ? Number(id) : 0,
          MallID: mallid ? Number(mallid) : 0
        },
      };
    },
  },
] as MockMethod[];