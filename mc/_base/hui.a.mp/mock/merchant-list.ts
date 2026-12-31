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
          ID: 1,
          MallID: 10296,
          Name: "春季新品发布会",
          CategoryName: "时尚",
          SubCategoryName: "服装",
          NotShowInList: false,
          SessionType: 1,
          StartTime: "2024-03-15 10:00:00",
          EndTime: "2024-03-20 18:00:00",
          ShowStartTime: "2024-03-10 00:00:00",
          ShowEndTime: "2024-03-25 23:59:59",
          IsNeedSign: true,
          Rank: 100,
          IsAudit: true,
          ShopName: "时尚品牌旗舰店",
          UpdateTime: "2024-03-12 14:30:00",
          Updator: "张三",
          Creator: "张三",
          MerchantReviewStatus: 2,
          RejectRemark: ""
        },
        {
          ID: 2,
          MallID: 10296,
          Name: "美食节活动",
          CategoryName: "餐饮",
          SubCategoryName: "中餐",
          NotShowInList: false,
          SessionType: 2,
          StartTime: "2024-03-18 11:00:00",
          EndTime: "2024-03-22 21:00:00",
          ShowStartTime: "2024-03-15 00:00:00",
          ShowEndTime: "2024-03-25 23:59:59",
          IsNeedSign: true,
          Rank: 90,
          IsAudit: true,
          ShopName: "美食广场",
          UpdateTime: "2024-03-13 16:45:00",
          Updator: "李四",
          Creator: "李四",
          MerchantReviewStatus: 5,
          RejectRemark: "活动内容不符合规范"
        },
        {
          ID: 3,
          MallID: 10296,
          Name: "电子产品展销会",
          CategoryName: "数码",
          SubCategoryName: "手机",
          NotShowInList: true,
          SessionType: 3,
          StartTime: "2024-03-20 09:00:00",
          EndTime: "2024-03-25 18:00:00",
          ShowStartTime: "2024-03-18 00:00:00",
          ShowEndTime: "2024-03-28 23:59:59",
          IsNeedSign: false,
          Rank: 80,
          IsAudit: false,
          ShopName: "数码专营店",
          UpdateTime: "2024-03-14 10:20:00",
          Updator: "王五",
          Creator: "王五",
          MerchantReviewStatus: 10,
          RejectRemark: ""
        },
        {
          ID: 4,
          MallID: 10296,
          Name: "儿童才艺大赛",
          CategoryName: "教育",
          SubCategoryName: "艺术",
          NotShowInList: false,
          SessionType: 1,
          StartTime: "2024-04-01 14:00:00",
          EndTime: "2024-04-05 17:00:00",
          ShowStartTime: "2024-03-28 00:00:00",
          ShowEndTime: "2024-04-10 23:59:59",
          IsNeedSign: true,
          Rank: 95,
          IsAudit: true,
          ShopName: "艺术培训中心",
          UpdateTime: "2024-03-15 09:15:00",
          Updator: "赵六",
          Creator: "赵六",
          MerchantReviewStatus: 1,
          RejectRemark: ""
        },
        {
          ID: 5,
          MallID: 10296,
          Name: "健康养生讲座",
          CategoryName: "健康",
          SubCategoryName: "养生",
          NotShowInList: false,
          SessionType: 1,
          StartTime: "2024-03-25 15:00:00",
          EndTime: "2024-03-25 17:00:00",
          ShowStartTime: "2024-03-20 00:00:00",
          ShowEndTime: "2024-03-30 23:59:59",
          IsNeedSign: true,
          Rank: 85,
          IsAudit: true,
          ShopName: "养生会馆",
          UpdateTime: "2024-03-16 11:30:00",
          Updator: "孙七",
          Creator: "孙七",
          MerchantReviewStatus: 15,
          RejectRemark: ""
        }
      ];

      // 根据查询条件过滤数据
      let filteredData = [...mockData];

      // 时间范围过滤
      if (StartTime && EndTime) {
        filteredData = filteredData.filter(item => {
          const itemStartTime = new Date(item.StartTime);
          const itemEndTime = new Date(item.EndTime);
          const filterStartTime = new Date(StartTime);
          const filterEndTime = new Date(EndTime);
          return itemStartTime >= filterStartTime && itemEndTime <= filterEndTime;
        });
      }

      if (CategoryID) {
        filteredData = filteredData.filter(item => item.CategoryName === getCategoryNameById(Number(CategoryID)));
      }

      if (ShopName) {
        filteredData = filteredData.filter(item => item.ShopName.includes(ShopName));
      }

      if (Name) {
        filteredData = filteredData.filter(item => item.Name.includes(Name));
      }

      if (ActID) {
        filteredData = filteredData.filter(item => item.ID.toString() === ActID);
      }

      if (ExamineStatus) {
        filteredData = filteredData.filter(item => item.MerchantReviewStatus.toString() === ExamineStatus);
      }

      if (ActType) {
        filteredData = filteredData.filter(item => {
          const now = new Date();
          const startTime = new Date(item.StartTime);
          const endTime = new Date(item.EndTime);
          
          if (ActType == 1) return startTime > now; // 即将开始
          if (ActType == 2) return startTime <= now && endTime > now; // 进行中
          if (ActType == 3) return endTime < now; // 已结束
          return true;
        });
      }

      if (SessionType && SessionType != 0) {
        filteredData = filteredData.filter(item => item.SessionType == SessionType);
      }

      // 分页处理
      const totalCount = filteredData.length;
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredData.slice(startIndex, endIndex);

      // 返回与真实接口一致的结构：{ m: 1, d: { ActList: [...], Pager: {...} } }
      return {
        m: 1,
        d: {
          ActList: pageData,
          Pager: {
            PageIndex: pageIndex,
            PageSize: pageSize,
            TotalCount: totalCount,
            TotalPages: Math.ceil(totalCount / pageSize),
            JsFunc: jsFunc || 'MerchantList.getList'
          }
        }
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