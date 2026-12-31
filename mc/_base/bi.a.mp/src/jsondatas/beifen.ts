// 函数 定义 备份
/// 自定义公式类型
// {
//   Nil,
//   /// 引用
//   HOOK,
//   /// 查找
//   LOOKUP,
//   /// 小计
//   SUBTOTAL,
//   /// 总计
//   GRANDTOTAL,
//   /// 计算
//   CALCULATE,
// }

const LOOKUP = {
  type: 'LOOKUP',
  parameter: {
    datasetID: 'event_25013',
    alias: '25013_event_fixed_user_mid_distinct',
    aggregation: 'SUM',
    conditions: [{ alias: 'event_time_dim', cellPos: 'A1' }],
  },
}
const SUBTOTAL = {
  type: 'SUBTOTAL',
  parameter: {
    aggregation: 'SUM',
    sectionCellPos: 'A1',
    valueCellPos: 'B1',
  },
}

const GRANDTOTAL = {
  type: 'GRANDTOTAL',
  parameter: {
    aggregation: 'SUM',
    valueCellPos: 'B1',
    type: 'Col', // 列总计:Col,行总计Row:,数组总计:Grand
  },
}
const CALCULATE = {
  type: 'CALCULATE',
  parameter: {
    formula: 'C1/B1',
  },
}

const definition = {
  nameCN: '复杂报表测试',
  nameEN: '',
  category: 'complexreport',
  definition: {
    parameter: {
      cells: [
        {
          pos: '单元格位置，如A1/B2',
          value: '单元格值，如文本/数值',
          displaySettings: '单元格样式配置，JSON格式',
          formulaSettings: {
            type: '自定义公式类型, HOOK/LOOKUP/SUBTOTAL/GRANDTOTAL/CALCULATE',
            parameter: '自定义公式参数，JSON格式，每个公式参数不一样',
          },
          dynamicSettings: {
            expandRefs: [
              {
                direction: '扩展方向，Vertical/Horizontal',
                cellRefPos: '引用的单元格，如A1/B2',
              },
            ],
            isDistinct: true,
            sortingHint: '排序方式, Asc/Desc, 如果没有这个配置项，不传这个字段或者null',
          },
        },
      ],
      dataSets: [
        {
          id: '前端生成唯一标识',
          name: '数据集名称',
          category: '数据集类型 event/entity/bookmark',
          definition: '数据集定义, Category=event, 对应事件分析定义; Category=entity, 对应属性分析定义',
        },
      ],
    },
    settings: {},
  },
  dashboardIDs: [],
}
