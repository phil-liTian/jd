import { getMetricListApi } from '@/apis/risk';

/**
 * 指标项接口
 */
export interface MetricItem {
  id: number;
  metricCode: string;
  metricName: string;
  category: string;
  categoryName: string;
  refPath: string;
  displayName: string;
  availableTimes: string[];
}

/**
 * 级联选择器选项接口
 */
export interface CascaderOption {
  value: string;
  label: string;
  disabled?: boolean;
  metricData?: MetricItem;
  children?: CascaderOption[];
}

/**
 * 转换API数据为树形格式
 * @param data API返回的指标数据
 * @returns 树形结构的选项数据
 */
export const transformMetricData = (data: Record<string, MetricItem[]>): CascaderOption[] => {
  const options: CascaderOption[] = [];

  Object.keys(data).forEach(category => {
    const metrics = data[category];
    if (metrics && metrics.length > 0) {
      // 创建分类组（父节点，不可选）
      const categoryOption: CascaderOption = {
        value: category,
        label: metrics[0]?.categoryName || '',
        disabled: true, // 父节点禁用，不可选
        children: [],
      };

      // 添加该分类下的指标
      metrics.forEach(metric => {
        if (categoryOption.children) {
          categoryOption.children.push({
            value: metric.refPath,
            label: metric.displayName,
            metricData: metric,
          });
        }
      });

      options.push(categoryOption);
    }
  });

  return options;
};

/**
 * 获取指标列表并转换为树形格式
 * @returns 树形结构的选项数据
 */
export const fetchMetricTreeData = async (params = {}): Promise<CascaderOption[]> => {
  try {
    const res = await getMetricListApi({ ...params }); // type=3 只查询指标类型

    if (res?.bizCode === 1 && res?.data) {
      return transformMetricData(res.data);
    }

    return [];
  } catch (error) {
    console.error('获取指标列表失败:', error);
    return [];
  }
};
