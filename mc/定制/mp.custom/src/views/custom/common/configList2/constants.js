/**
 * 配置项类型枚举
 * ConfigEdit.vue 和 FormItemRenderer.vue 共同使用
 */
export const CONFIG_ITEM_TYPES = [
  { label: "文本输入", value: "input" },
  { label: "图片上传", value: "image" },
  { label: "富文本编辑", value: "richtext" },
  { label: "时间选择", value: "datetime" },
  { label: "颜色选择", value: "color" },
  { label: "链接选择", value: "link" },
  { label: "列表", value: "list" },
  { label: "字段组合", value: "group" },
  { label: "下拉选择", value: "select" },
  { label: "单选按钮", value: "radio-group" },
  { label: "选择文章分类", value: "category-article" },
  { label: "选择活动分类", value: "category-activity" },
  { label: "选择优惠分类", value: "category-promotion" },
  { label: "选择团购分类", value: "category-tuan" },
  { label: "选择积分换礼分类", value: "category-gift" }
];

/**
 * 配置项类型值枚举（字符串常量）
 */
export const CONFIG_ITEM_TYPE = {
  INPUT: "input",
  IMAGE: "image",
  RICHTEXT: "richtext",
  DATETIME: "datetime",
  COLOR: "color",
  LINK: "link",
  LIST: "list",
  GROUP: "group",
  SELECT: "select",
  RADIO_GROUP: "radio-group",
  CATEGORY_ARTICLE: "category-article",
  CATEGORY_ACTIVITY: "category-activity",
  CATEGORY_Promotion: "category-promotion",
  CATEGORY_TUAN: "category-tuan",
  CATEGORY_GIFT: "category-gift"
};

/**
 * 判断某类型是否为分类选择类型（文章/活动/优惠/团购/积分换礼）
 * @param {string} type
 * @returns {boolean}
 */
export function isCategoryType(type) {
  return [
    CONFIG_ITEM_TYPE.CATEGORY_ARTICLE,
    CONFIG_ITEM_TYPE.CATEGORY_ACTIVITY,
    CONFIG_ITEM_TYPE.CATEGORY_Promotion,
    CONFIG_ITEM_TYPE.CATEGORY_TUAN,
    CONFIG_ITEM_TYPE.CATEGORY_GIFT
  ].includes(type);
}
