import storeGlobal from '@/stores/global'
import _ from 'lodash'
// 全局方法
const commonSheetJs = {
  // 卡片数据属性名称改为重命名
  renameSearchData(list = {}, chartSetting = {}) {
    const findPropGroupSet = (col: any, isaggregation?: any) => {
      const { groups = [], props = [] } = chartSetting.propGroupSet || {}
      const eventSet = chartSetting.eventSet
      let finditem = ''
      if (col.usage == 'Measure') {
        finditem = props.find((x) =>
          !isaggregation
            ? eventSet.rename.originalValue + '的' + x.rename.originalValue == col.title
            : col.title.includes(eventSet.rename.originalValue + '的'),
        )
      }
      if (col.usage == 'Group') {
        finditem = groups.find((x) => x.rename.originalValue == col.title)
      }
      if (isaggregation && finditem) {
        let aggregationTitle = _.cloneDeep(col.title).replace(eventSet.rename.originalValue + '的', '')
        aggregationTitle = aggregationTitle.replace(finditem.rename.originalValue, finditem.rename.renameValue)
        return aggregationTitle
      } else {
        return finditem
      }
    }
    list.columns.forEach((c) => {
      const findSet = findPropGroupSet(c)
      if (findSet) {
        c.title = findSet.rename.renameValue
      } else {
        const findAggregationTitle = findPropGroupSet(c, 'aggregation')
        if (findAggregationTitle) {
          c.title = findAggregationTitle
        }
      }
      if (c.alias.includes('_contrast') || c.alias.includes('_last') || c.alias.includes('_circle')) {
        const orialias = c.alias.split('_')[0]
        const findItem = list.columns.find((x) => x.alias == orialias)
        if (findItem.alias + '_contrast' == c.alias) {
          c.title = '对比' + findItem.title
        }
        if (findItem.alias + '_last' == c.alias) {
          c.title = '去年同期' + findItem.title
        }
        if (findItem.alias + '_circle' == c.alias) {
          c.title = '上一周期' + findItem.title
        }
      }
      if (c.alias.includes('_contrastRate')) {
        c.title = '对比'
      } else if (c.alias.includes('_lastRate')) {
        c.title = '同比'
      } else if (c.alias.includes('_circleRate')) {
        c.title = '环比'
      }
    })
    return list
  },

  // luckysheet celldata 数据转换为卡片保存需要的数据 cells
  cellDataToCardData({ allSheetsData }) {
    let cells = []
    const celldata = allSheetsData[0].celldata
    cells = celldata.map((cell: any) => {
      const myv = cell.v && cell.v.myv ? (typeof cell.v.myv === 'string' ? JSON.parse(cell.v.myv) : '') : ''
      const cell_v = cell && cell.v
      const cell_v_v = cell_v ? cell_v.v : cell.v
      let { formulaSettings, dynamicSettings } = myv
      if (formulaSettings && formulaSettings.type) {
        formulaSettings.parameter = _.cloneDeep(formulaSettings.parameter)
      } else {
        formulaSettings = { type: 'HOOK' }
      }
      let displaySettings = {}

      if (cell_v) {
        displaySettings = _.cloneDeep(cell_v)
        if (displaySettings.myv) delete displaySettings.myv
      }
      return {
        pos: commonSheetJs.convertLuckysheetToExcel({ c: cell.c, r: cell.r }),
        value: formulaSettings.parameter ? '' : cell_v_v,
        displaySettings: JSON.stringify(displaySettings),
        formulaSettings: formulaSettings || null,
        dynamicSettings: dynamicSettings || null,
      }
    })

    return cells
  },

  // 预览 卡片数据 转换为 luckysheet 需要的 celldata
  // 循环数据 结合 单元格样式 得到 celldata
  cardDataToCellData({ cardData, bookmarkres }) {
    let celldata = []
    const cells = bookmarkres.definition.parameter.cells
    const settings = bookmarkres.definition.settings
    celldata = cardData.map((x) => {
      // x.c(定义cells的位置)，x.p(计算后的实际位置)，x.v（显示内容）
      const posobj = commonSheetJs.convertExcelToLuckysheet(x.p)
      const findceel = cells.find((c) => c.pos === x.o)
      const displaySettings = (findceel && findceel.displaySettings && JSON.parse(findceel.displaySettings)) || {}
      let new_v = {
        ...displaySettings,
        myv: findceel && findceel.formulaSettings && findceel.formulaSettings.parameter,
      }
      // 如果有f 是返回的函数需要渲染函数，如果没有f且 findceel 是公式函数的 显示空
      if (x.f) {
        new_v.f = '=' + x.f
        delete new_v.m
        delete new_v.v
      } else if (x.v || x.v === 0) {
        new_v.v = x.v
      } else if (!x.v && findceel && findceel.formulaSettings && ['LOOKUP', 'SUBTOTAL', 'GRANDTOTAL', 'CALCULATE'].includes(findceel.formulaSettings.type)) {
        delete new_v.m
        delete new_v.v
      } else if (!x.v && findceel && findceel.formulaSettings && findceel.formulaSettings.type == 'HOOK' && new_v.v && new_v.v.includes('{')) {
        delete new_v.m
        delete new_v.v
      }
      // 如果原始格子有合并单元格 需要将计算后的 posobj 赋值 r，c， 得到新的 mc
      if (displaySettings && displaySettings.mc) {
        const { r, c, rs, cs } = displaySettings.mc
        new_v.mc = { r: posobj.r, c: posobj.c, rs: rs, cs: cs }
      }
      // 如果有m 是返回的数据需要合并单元格
      if (x.m) {
        new_v.mc = commonSheetJs.convertExcelsTocr(x.m)
      }

      const ss = {
        c: posobj.c,
        r: posobj.r,
        v: new_v,
      }
      return ss
    })

    // 合并单元格 config.merge
    const merge = {}
    celldata
      .filter((x) => x.v && x.v.mc)
      .forEach((x) => {
        const mc = x.v.mc
        merge[mc.r + '_' + mc.c] = mc
      })
    // 获取渲染最大 行列数
    const { row, column } = getRowColumns(cardData, merge)
    return { celldata, options: { row, column }, config: { merge } }
  },
  // c,r 转换为A,B,C...
  convertLuckysheetToExcel(coordObj) {
    const column = coordObj.c + 1 // 列数
    let columnChar = ''
    let temp = column
    while (temp > 0) {
      let modulo = (temp - 1) % 26
      columnChar = String.fromCharCode(65 + modulo) + columnChar
      temp = Math.floor((temp - modulo) / 26)
    }
    const row = coordObj.r + 1 // 行数
    return columnChar + row // 返回转换后的坐标，例如 A1
  },
  // A,B,C... 转换为c,r...
  convertExcelToLuckysheet(coordStr) {
    const columnChar = coordStr.match(/[A-Z]+/g)[0] // 提取列字母部分
    const row = parseInt(coordStr.match(/[0-9]+/g)[0]) // 提取行数字部分
    let column = 0
    for (let i = 0; i < columnChar.length; i++) {
      column = column * 26 + columnChar.charCodeAt(i) - 64 // 将列字母转换为数值，例如 A 转换为 1
    }
    return { c: column - 1, r: row - 1 }
  },
  // A1:B1 转换为 c,r,cs,rs
  convertExcelsTocr(item) {
    const m_pos = item.split(':')
    const posobj1 = commonSheetJs.convertExcelToLuckysheet(m_pos[0])
    const posobj2 = commonSheetJs.convertExcelToLuckysheet(m_pos[1])
    return { r: posobj1.r, c: posobj1.c, rs: posobj2.r - posobj1.r + 1, cs: posobj2.c - posobj1.c + 1 }
  },

  // 根据卡片定义 获取 luckysheet 编辑数据
  cardDefinitionToCellData(bookmarkres, cardList) {
    let celldata = []
    const cells = bookmarkres.definition.parameter.cells
    celldata = cells.map((x) => {
      const posobj = commonSheetJs.convertExcelToLuckysheet(x.pos)
      let { formulaSettings, dynamicSettings } = x
      let vv = formulaSettings && formulaSettings.parameter && formulaSettings.parameter.alias ? commonSheetJs.getCellV(x, cardList) : x.value
      const displaySettings = (x.displaySettings && JSON.parse(x.displaySettings)) || {}
      return {
        c: posobj.c,
        r: posobj.r,
        v: {
          ...displaySettings,
          v: vv || displaySettings.v,
          myv: JSON.stringify({ formulaSettings, dynamicSettings }),
        },
      }
    })
    return celldata
  },
  // 根据定义获取单元格引用文本
  getCellV(item, cardList) {
    const formulaSettings = item.formulaSettings
    const parameter = formulaSettings.parameter
    const allColumns = cardList.flatMap((x) => x.columns || [])
    if (formulaSettings.type == 'HOOK') {
      const findCard = cardList.find((x) => x.customid == parameter.datasetID)
      const findCol = allColumns.find((x) => x.fullAlias == parameter.alias)
      return (findCol && `{${findCard && findCard.chartSetting.nameCN}.${findCol && findCol.title}}`) || ''
    } else if (formulaSettings.type == 'LOOKUP') {
      return formulaSettings.echoValue || `=${formulaSettings.type}(${parameter.aggregation})`
    }
  },
}

function getRowColumns(cardData, merge) {
  let maxRow = 0
  let maxCol = 0
  cardData.forEach((item) => {
    const { r, c } = commonSheetJs.convertExcelToLuckysheet(item['p']) // 获取行列数
    maxRow = Math.max(maxRow, r)
    maxCol = Math.max(maxCol, c)
  })
  const maxMerge = getMaxRSCSValue(merge)
  return {
    row: maxRow > maxMerge.maxR ? maxRow : maxMerge.maxR,
    column: maxCol > maxMerge.maxC ? maxCol : maxMerge.maxC,
  }
}
function getMaxRSCSValue(merge) {
  let maxR = 0
  let maxC = 0
  for (const key in merge) {
    const { r = 0, rs = 0, c = 0, cs = 0 } = merge[key]
    maxR = Math.max(maxR, r + rs)
    maxC = Math.max(maxC, c + cs)
  }
  return { maxR, maxC }
}

export default commonSheetJs
