import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/a/hui/Activity/MerchantListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 2, mallID, CategoryID, SubCategoryID, ShopName, Name, ActID, ExamineStatus, ActType, SessionType, StartTime, EndTime, jsFunc } = body;

      // 模拟数据
      const mockData = [
        {
          id: 1,
          name: "春季新品发布会",
          categoryName: "时尚",
          subCategoryName: "服装",
          notShowInList: false,
          sessionType: 1,
          startTime: "2024-03-15 10:00:00",
          endTime: "2024-03-20 18:00:00",
          showStartTime: "2024-03-10 00:00:00",
          showEndTime: "2024-03-25 23:59:59",
          isNeedSign: true,
          rank: 100,
          isAudit: true,
          shopName: "时尚品牌旗舰店",
          updateTime: "2024-03-12 14:30:00",
          updator: "张三",
          merchantReviewStatus: 2,
          rejectRemark: ""
        },
        {
          id: 2,
          name: "美食节活动",
          categoryName: "餐饮",
          subCategoryName: "中餐",
          notShowInList: false,
          sessionType: 2,
          startTime: "2024-03-18 11:00:00",
          endTime: "2024-03-22 21:00:00",
          showStartTime: "2024-03-15 00:00:00",
          showEndTime: "2024-03-25 23:59:59",
          isNeedSign: true,
          rank: 90,
          isAudit: true,
          shopName: "美食广场",
          updateTime: "2024-03-13 16:45:00",
          updator: "李四",
          merchantReviewStatus: 5,
          rejectRemark: "活动内容不符合规范"
        },
        {
          id: 3,
          name: "电子产品展销会",
          categoryName: "数码",
          subCategoryName: "手机",
          notShowInList: true,
          sessionType: 3,
          startTime: "2024-03-20 09:00:00",
          endTime: "2024-03-25 18:00:00",
          showStartTime: "2024-03-18 00:00:00",
          showEndTime: "2024-03-28 23:59:59",
          isNeedSign: false,
          rank: 80,
          isAudit: false,
          shopName: "数码专营店",
          updateTime: "2024-03-14 10:20:00",
          updator: "王五",
          merchantReviewStatus: 10,
          rejectRemark: ""
        },
        {
          id: 4,
          name: "儿童才艺大赛",
          categoryName: "教育",
          subCategoryName: "艺术",
          notShowInList: false,
          sessionType: 1,
          startTime: "2024-04-01 14:00:00",
          endTime: "2024-04-05 17:00:00",
          showStartTime: "2024-03-28 00:00:00",
          showEndTime: "2024-04-10 23:59:59",
          isNeedSign: true,
          rank: 95,
          isAudit: true,
          shopName: "艺术培训中心",
          updateTime: "2024-03-15 09:15:00",
          updator: "赵六",
          merchantReviewStatus: 1,
          rejectRemark: ""
        },
        {
          id: 5,
          name: "健康养生讲座",
          categoryName: "健康",
          subCategoryName: "养生",
          notShowInList: false,
          sessionType: 1,
          startTime: "2024-03-25 15:00:00",
          endTime: "2024-03-25 17:00:00",
          showStartTime: "2024-03-20 00:00:00",
          showEndTime: "2024-03-30 23:59:59",
          isNeedSign: true,
          rank: 85,
          isAudit: true,
          shopName: "养生会馆",
          updateTime: "2024-03-16 11:30:00",
          updator: "孙七",
          merchantReviewStatus: 15,
          rejectRemark: ""
        }
      ];

      // 根据查询条件过滤数据
      let filteredData = [...mockData];

      // 时间范围过滤
      if (StartTime && EndTime) {
        filteredData = filteredData.filter(item => {
          const itemStartTime = new Date(item.startTime);
          const itemEndTime = new Date(item.endTime);
          const filterStartTime = new Date(StartTime);
          const filterEndTime = new Date(EndTime);
          return itemStartTime >= filterStartTime && itemEndTime <= filterEndTime;
        });
      }

      if (CategoryID) {
        filteredData = filteredData.filter(item => item.categoryId == CategoryID);
      }

      if (SubCategoryID) {
        filteredData = filteredData.filter(item => item.subCategoryId == SubCategoryID);
      }

      if (ShopName) {
        filteredData = filteredData.filter(item => item.shopName.includes(ShopName));
      }

      if (Name) {
        filteredData = filteredData.filter(item => item.name.includes(Name));
      }

      if (ActID) {
        filteredData = filteredData.filter(item => item.id.toString() === ActID);
      }

      if (ExamineStatus) {
        filteredData = filteredData.filter(item => item.merchantReviewStatus.toString() === ExamineStatus);
      }

      if (ActType) {
        filteredData = filteredData.filter(item => {
          const now = new Date();
          const startTime = new Date(item.startTime);
          const endTime = new Date(item.endTime);
          
          if (ActType == 1) return startTime > now; // 即将开始
          if (ActType == 2) return startTime <= now && endTime > now; // 进行中
          if (ActType == 3) return endTime < now; // 已结束
          return true;
        });
      }

      if (SessionType && SessionType != 0) {
        filteredData = filteredData.filter(item => item.sessionType == SessionType);
      }

      // 分页处理
      const totalCount = filteredData.length;
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredData.slice(startIndex, endIndex);

      // 返回纯JSON数据，不包含HTML
      return {
        code: 0,
        message: 'success',
        success: true,
        data: pageData,
        totalCount: totalCount,
        page: pageIndex,
        pageSize: pageSize
      };
    },
  },
] as MockMethod[];

// 辅助函数：根据分类ID获取分类名称
function getCategoryNameById(categoryId: number): string {
  const categoryMap: { [key: number]: string } = {
    1: '时尚',
    2: '餐饮',
    3: '数码',
    4: '教育',
    5: '健康'
  };
  return categoryMap[categoryId] || '';
}