import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api/tuan/GetCategoryDetail',
    method: 'get',
    response: ({ query }) => {
      const { id } = query;

      // 模拟分类详情数据
      const mockCategoryDetail = {
        1: {
          id: 1,
          name: '美食餐饮',
          weight: 100,
          status: 1,
          inList: true,
          des: '美食餐饮分类，包含各类餐厅、小吃、饮品等',
          image: 'mc/category/food.jpg',
          mallId: 10008,
          createTime: '2024-01-15 10:30:00',
          updateTime: '2024-03-15 14:20:00'
        },
        2: {
          id: 2,
          name: '休闲娱乐',
          weight: 90,
          status: 1,
          inList: true,
          des: '休闲娱乐分类，包含KTV、电影院、游乐园等',
          image: 'mc/category/entertainment.jpg',
          mallId: 10008,
          createTime: '2024-01-16 09:15:00',
          updateTime: '2024-03-10 16:45:00'
        },
        3: {
          id: 3,
          name: '美容美发',
          weight: 80,
          status: 0,
          inList: false,
          des: '美容美发分类，包含美容院、美发店、美甲等',
          image: 'mc/category/beauty.jpg',
          mallId: 10008,
          createTime: '2024-01-17 11:20:00',
          updateTime: '2024-03-05 13:30:00'
        },
        4: {
          id: 4,
          name: '运动健身',
          weight: 70,
          status: 1,
          inList: true,
          des: '运动健身分类，包含健身房、瑜伽馆、游泳馆等',
          image: 'mc/category/fitness.jpg',
          mallId: 10008,
          createTime: '2024-01-18 14:10:00',
          updateTime: '2024-03-12 09:25:00'
        },
        5: {
          id: 5,
          name: '酒店住宿',
          weight: 60,
          status: 1,
          inList: true,
          des: '酒店住宿分类，包含各类酒店、宾馆、民宿等',
          image: 'mc/category/hotel.jpg',
          mallId: 10008,
          createTime: '2024-01-19 16:30:00',
          updateTime: '2024-03-08 15:40:00'
        }
      };

      // 根据ID返回对应的分类详情
      const categoryDetail = mockCategoryDetail[id] || {
        id: parseInt(id),
        name: '',
        weight: 0,
        status: 1,
        inList: true,
        des: '',
        image: '',
        mallId: 10008,
        createTime: '',
        updateTime: ''
      };

      return {
        code: 0,
        message: 'success',
        success: true,
        data: categoryDetail
      };
    }
  }
] as MockMethod[];