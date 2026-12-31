// 活动分类API mock数据
export interface CategoryItem {
  id: number;
  name: string;
  level: number;
}

export interface CategoryResponse {
  success: boolean;
  data: CategoryItem[];
  err?: string;
}

// 模拟一级分类数据
const mockCategoryData: CategoryItem[] = [
  { id: 1, name: "亲子活动", level: 1 },
  { id: 2, name: "促销活动", level: 1 },
  { id: 3, name: "节日活动", level: 1 },
  { id: 4, name: "会员活动", level: 1 },
  { id: 5, name: "体验活动", level: 1 },
  { id: 6, name: "文化活动", level: 1 },
  { id: 7, name: "体育活动", level: 1 },
  { id: 8, name: "美食活动", level: 1 }
];

// 模拟二级分类数据
const mockSubCategoryData: { [key: number]: CategoryItem[] } = {
  1: [
    { id: 101, name: "亲子游戏", level: 2 },
    { id: 102, name: "亲子手工", level: 2 },
    { id: 103, name: "亲子教育", level: 2 }
  ],
  2: [
    { id: 201, name: "满减活动", level: 2 },
    { id: 202, name: "折扣活动", level: 2 },
    { id: 203, name: "买赠活动", level: 2 }
  ],
  3: [
    { id: 301, name: "春节活动", level: 2 },
    { id: 302, name: "中秋活动", level: 2 },
    { id: 303, name: "国庆活动", level: 2 }
  ],
  4: [
    { id: 401, name: "会员专享", level: 2 },
    { id: 402, name: "会员积分", level: 2 },
    { id: 403, name: "会员折扣", level: 2 }
  ],
  5: [
    { id: 501, name: "试吃体验", level: 2 },
    { id: 502, name: "试用体验", level: 2 },
    { id: 503, name: "互动体验", level: 2 }
  ],
  6: [
    { id: 601, name: "文艺演出", level: 2 },
    { id: 602, name: "文化讲座", level: 2 },
    { id: 603, name: "展览活动", level: 2 }
  ],
  7: [
    { id: 701, name: "健身活动", level: 2 },
    { id: 702, name: "球类运动", level: 2 },
    { id: 703, name: "户外运动", level: 2 }
  ],
  8: [
    { id: 801, name: "美食品鉴", level: 2 },
    { id: 802, name: "烹饪教学", level: 2 },
    { id: 803, name: "美食节", level: 2 }
  ]
};

// 获取一级分类接口
export function getActivityCategories(): CategoryResponse {
  return {
    success: true,
    data: mockCategoryData
  };
}

// 获取二级分类接口（根据一级分类ID）
export function getSubCategories(parentId: number): CategoryResponse {
  const subCategories = mockSubCategoryData[parentId] || [];
  return {
    success: true,
    data: subCategories
  };
}