import commonSheetJs from '@/script/commonSheet'

const luckysheetHookJS = {
  cellDragStop({ luckysheet, dragItem, position }) {
    if (dragItem) {
      const dynamicSettings = {
        expandRefs: [{ direction: 'Vertical', cellRefPos: '' }],
        isDistinct: false,
        needMergeAdjacentCells: false,
        disableExpandCount: false,
      }
      const myv = { formulaSettings: { type: 'HOOK', parameter: { datasetID: dragItem.customid, alias: dragItem.fullAlias } }, dynamicSettings }
      luckysheet.setCellValue(position.r, position.c, { v: `{${dragItem.eventName}.${dragItem.title}}`, myv: JSON.stringify(myv) })
    }
  },
  updated({ luckysheet, range, selectCellInfo }) {
    if (!range) return
    const { column, row } = range[0]
    const cellValue = luckysheet.getCellValue(row[0], column[0])
    // 如果值为空 且是函数 则清空函数
    if (cellValue == null || cellValue === '') {
      if (selectCellInfo.value && selectCellInfo.value.cell && selectCellInfo.value.cell.v) {
        luckysheet.setCellValue(row[0], column[0], { v: ``, myv: '' })
        selectCellInfo.value.cell = null
      }
    }
  },

  initMyv(luckysheet, myv, item) {
    let new_myv = myv
    new_myv.formulaSettings = item
    let { dynamicSettings } = myv
    // 行列总计 函数修改的时候 要把动态属性的值修改
    if (item && item.type == 'GRANDTOTAL') {
      const { type } = item.parameter
      if (type == 'Grand') {
        dynamicSettings = {}
      } else {
        if (dynamicSettings && dynamicSettings.expandRefs) {
          dynamicSettings.expandRefs.forEach((x) => {
            if (type == 'Row' && x.direction != 'Vertical') {
              x.direction = 'Vertical'
              x.cellRefPos = ''
            }
            if (type == 'Col' && x.direction != 'Horizontal') {
              x.direction = 'Horizontal'
              x.cellRefPos = ''
            }
          })
        } else {
          dynamicSettings =
            type == 'Row'
              ? {
                  expandRefs: [{ direction: 'Vertical', cellRefPos: '' }],
                  isDistinct: true,
                }
              : {
                  expandRefs: [{ direction: 'Horizontal', cellRefPos: '' }],
                  isDistinct: true,
                }
        }
      }
      new_myv.dynamicSettings = dynamicSettings
    }
    // 小计公式赋值默认 动态属性
    if (item.type == 'SUBTOTAL' && new_myv && !new_myv.dynamicSettings) {
      new_myv.dynamicSettings = setCellDynamicSettings(luckysheet, item)
    }
    if (item.type == 'CALCULATE' && new_myv && !new_myv.dynamicSettings) {
      new_myv.dynamicSettings = {
        expandRefs: [{ direction: 'Horizontal', cellRefPos: item.parameter.sectionCellPos }],
        isDistinct: true,
      }
    }

    return new_myv
  },
  formulaSetCellValue({ luckysheet, item, selectCellInfo }) {
    const { cell, position } = selectCellInfo
    const parameter = item.parameter
    let myv: any = {}
    if (cell && cell.myv) {
      myv = JSON.parse(cell.myv)
    }
    myv = luckysheetHookJS.initMyv(luckysheet, myv, item)
    luckysheet.exitEditMode()
    let cell_v = ''
    if (item.echoValue) {
      cell_v = item.echoValue
      // myv.echoValue = item.echoValue
    } else {
      cell_v = parameter.aggregation ? `=${item.type}(${parameter.aggregation})` : parameter.formula ? `=${item.type}(${parameter.formula})` : `=${item.type}()`
    }

    let obj = { v: cell_v, myv: JSON.stringify(myv) }
    if (cell && cell.ct) {
      obj.ct = cell.ct
    }
    luckysheet.setCellValue(position.r, position.c, obj)
  },

  // 初始渲染时 单元格格式
  initCt(luckysheet, copy_options, _options) {
    const celldata = _options.data[0].celldata
    const copy_celldata = copy_options.data[0].celldata

    celldata.forEach((x) => {
      const x_ct = x.v && x.v.ct
      const find_copy = copy_celldata.find((c) => c.c == x.c && c.r == x.r)
      const find_copyct = find_copy && find_copy.v && find_copy.v.ct
      if (x_ct && x_ct.fa && find_copyct && find_copyct.fa && x_ct.fa != find_copyct.fa) {
        luckysheet.setCellValue(x.r, x.c, { ct: x_ct, v: find_copy.v.v, myv: find_copy.v.myv })
      }
    })
  },

  // 插入 行列
  rowInsertBefore({ luckysheet, startIndex, number, pos, type }) {
    // startIndex 插入位置 number 插入行列数量 pos 上下左右 type 行或列
    const allSheets = luckysheet.getAllSheets()
    allSheets[0].celldata = allSheets[0].celldata.filter((x) => {
      if (x && x.v && ((!x.v.v && x.v.myv) || (!x.v.v && !x.v.ct))) {
        return false
      } else {
        return true
      }
    })
    const cell_pos = { c: 0, r: 0 }
    if (type == 'row') {
      cell_pos.r = pos == 'lefttop' ? startIndex : startIndex + 1
      autoSyncCell({ luckysheet, type, celldata: allSheets[0].celldata, cell_pos, number })
    } else if (type == 'column') {
      cell_pos.c = pos == 'lefttop' ? startIndex : startIndex + 1
      autoSyncCell({ luckysheet, type, celldata: allSheets[0].celldata, cell_pos, number })
    }
  },
  // 删除 行列
  rowDeleteBefore({ luckysheet, startIndex, endIndex, type }) {
    const allSheets = luckysheet.getAllSheets()
    allSheets[0].celldata = allSheets[0].celldata.filter((x) => {
      if (x && x.v && ((!x.v.v && x.v.myv) || (!x.v.v && !x.v.ct))) {
        return false
      } else {
        return true
      }
    })
    let filterCells = allSheets[0].celldata.filter((x) => (type == 'row' ? x.r < startIndex || x.r > endIndex : x.c < startIndex || x.c > endIndex))
    filterCells.forEach((x) => {
      if (x.v && x.v.myv) {
        const newmyv = myvSyncDel({ myv: JSON.parse(x.v.myv), type, startIndex, endIndex })
        let obj = { myv: JSON.stringify(newmyv) }
        if (x.v && x.v.v && x.v.v && String(x.v.v).includes('=CALCULATE')) {
          obj.v = `=CALCULATE(${newmyv.formulaSettings.parameter.formula})`
        }
        luckysheet.setCellValue(x.r, x.c, obj)
      }
    })
  },
  // 删除行列是否被引用
  testRowDelete({ luckysheet, startIndex, endIndex, type }) {
    const allSheets = luckysheet.getAllSheets()
    allSheets[0].celldata = allSheets[0].celldata.filter((x) => {
      if (x && x.v && ((!x.v.v && x.v.myv) || (!x.v.v && !x.v.ct))) {
        return false
      } else {
        return true
      }
    })
    let filterCells = allSheets[0].celldata.filter((x) => (type == 'row' ? x.r < startIndex || x.r > endIndex : x.c < startIndex || x.c > endIndex))
    let isCanDel = false
    filterCells.forEach((x) => {
      if (x.v && x.v.myv) {
        const myv = JSON.parse(x.v.myv)
        const { dynamicSettings, formulaSettings } = myv
        if (dynamicSettings) {
          dynamicSettings.expandRefs.forEach((c) => {
            if (c.cellRefPos && isIncludesDel({ startIndex, endIndex, type, cellPos: c.cellRefPos })) {
              isCanDel = true
            }
          })
        }

        if (formulaSettings) {
          if (formulaSettings.type == 'LOOKUP' && formulaSettings.parameter.conditions) {
            formulaSettings.parameter.conditions.forEach((c) => {
              if (c.cellPos && isIncludesDel({ startIndex, endIndex, type, cellPos: c.cellPos })) {
                isCanDel = true
              }
            })
          }
          if (formulaSettings.type == 'GRANDTOTAL' && formulaSettings.parameter.valueCellPos) {
            const valueCellPos = formulaSettings.parameter.valueCellPos
            if (valueCellPos && isIncludesDel({ startIndex, endIndex, type, cellPos: valueCellPos })) {
              isCanDel = true
            }
          }
          if (formulaSettings.type == 'SUBTOTAL') {
            const sectionCellPos = formulaSettings.parameter.sectionCellPos
            const valueCellPos = formulaSettings.parameter.valueCellPos
            if (valueCellPos && isIncludesDel({ startIndex, endIndex, type, cellPos: valueCellPos })) {
              isCanDel = true
            }
            if (sectionCellPos && isIncludesDel({ startIndex, endIndex, type, cellPos: sectionCellPos })) {
              isCanDel = true
            }
          }
          if (formulaSettings.type == 'CALCULATE') {
            const formula = formulaSettings.parameter.formula
            if (formula) {
              const PATTERN = /([\+\-\*\/\(\)%&=><^:;,\s]|>=|<=|<>)/
              const PATTERN2 = /^([a-zA-Z]+)(\d+)$/
              let formulaSplits = formula.split(PATTERN).filter(Boolean)
              formulaSplits.forEach((x, i) => {
                if (PATTERN2.test(x) && isIncludesDel({ startIndex, endIndex, type, cellPos: x })) {
                  isCanDel = true
                }
              })
            }
          }
        }
      }
    })
    return isCanDel
  },
}
function setCellDynamicSettings(luckysheet, item) {
  const allSheets = luckysheet.getAllSheets()
  allSheets[0].celldata = allSheets[0].celldata.filter((x) => {
    if (x && x.v && ((!x.v.v && x.v.myv) || (!x.v.v && !x.v.ct))) {
      return false
    } else {
      return true
    }
  })
  const posobj = item.parameter.sectionCellPos && commonSheetJs.convertExcelToLuckysheet(item.parameter.sectionCellPos)
  const sectionCellInfo = posobj && allSheets[0].celldata.find((x) => x.r == posobj.r && x.c == posobj.c)
  if (!sectionCellInfo) return

  let newdynamicSettings = {
    expandRefs: [{ direction: 'Horizontal', cellRefPos: item.parameter.sectionCellPos }],
    isDistinct: true,
  }
  if (sectionCellInfo) {
    const direction = JSON.parse(sectionCellInfo.v.myv).dynamicSettings.expandRefs[0].direction
    newdynamicSettings.expandRefs[0].direction = direction
  }
  return newdynamicSettings
}

// 改版的行列内部公式 属性关联的单元格自动同步
function autoSyncCell({ luckysheet, type, celldata, cell_pos, number }) {
  celldata.forEach((x) => {
    if (x.v && x.v.myv) {
      const newmyv = myvSyncInsert({ myv: JSON.parse(x.v.myv), type, cell_pos, number })
      let obj = { myv: JSON.stringify(newmyv) }
      if (x.v && x.v.v && x.v.v && String(x.v.v).includes('=CALCULATE')) {
        obj.v = `=CALCULATE(${newmyv.formulaSettings.parameter.formula})`
      }
      luckysheet.setCellValue(x.r, x.c, obj)
    }
  })
}
function myvSyncInsert({ myv, number, type, cell_pos }) {
  const { dynamicSettings, formulaSettings } = myv
  if (dynamicSettings) {
    dynamicSettings.expandRefs.forEach((x) => {
      if (x.cellRefPos) {
        let posobj = commonSheetJs.convertExcelToLuckysheet(x.cellRefPos)
        if (type == 'row' && posobj.r >= cell_pos.r) {
          posobj.r = posobj.r + number
        }
        if (type == 'column' && posobj.c >= cell_pos.c) {
          posobj.c = posobj.c + number
        }
        let pos = commonSheetJs.convertLuckysheetToExcel(posobj)
        x.cellRefPos = pos
      }
    })
  }

  if (formulaSettings) {
    if (formulaSettings.type == 'LOOKUP' && formulaSettings.parameter.conditions) {
      formulaSettings.parameter.conditions.forEach((x) => {
        if (x.cellPos) {
          x.cellPos = getNewPos({ type, cellPos: x.cellPos, cell_pos, number })
        }
      })
    }
    if (formulaSettings.type == 'GRANDTOTAL' && formulaSettings.parameter.valueCellPos) {
      const valueCellPos = formulaSettings.parameter.valueCellPos
      if (valueCellPos) {
        formulaSettings.parameter.valueCellPos = getNewPos({ type, cellPos: valueCellPos, cell_pos, number })
      }
    }
    if (formulaSettings.type == 'SUBTOTAL') {
      const sectionCellPos = formulaSettings.parameter.sectionCellPos
      const valueCellPos = formulaSettings.parameter.valueCellPos
      if (valueCellPos) {
        formulaSettings.parameter.valueCellPos = getNewPos({ type, cellPos: valueCellPos, cell_pos, number })
      }
      if (sectionCellPos) {
        formulaSettings.parameter.sectionCellPos = getNewPos({ type, cellPos: sectionCellPos, cell_pos, number })
      }
    }
    if (formulaSettings.type == 'CALCULATE') {
      const formula = formulaSettings.parameter.formula
      if (formula) {
        const PATTERN = /([\+\-\*\/\(\)%&=><^:;,\s]|>=|<=|<>)/
        const PATTERN2 = /^([a-zA-Z]+)(\d+)$/
        let formulaSplits = formula.split(PATTERN).filter(Boolean)
        formulaSplits.forEach((x, i) => {
          if (PATTERN2.test(x)) {
            formulaSplits[i] = getNewPos({ type, cellPos: x, cell_pos, number })
          }
        })
        formulaSettings.parameter.formula = formulaSplits.join('')
      }
    }
  }
  return myv
}
function getNewPos({ type, cellPos, cell_pos, number }) {
  let posobj = commonSheetJs.convertExcelToLuckysheet(cellPos)
  if (type == 'row' && posobj.r >= cell_pos.r) {
    posobj.r = posobj.r + number
  }
  if (type == 'column' && posobj.c >= cell_pos.c) {
    posobj.c = posobj.c + number
  }
  let pos = commonSheetJs.convertLuckysheetToExcel(posobj)
  return pos
}

function myvSyncDel({ myv, type, startIndex, endIndex }) {
  const number = endIndex - startIndex + 1
  const { dynamicSettings, formulaSettings } = myv
  if (dynamicSettings) {
    dynamicSettings.expandRefs.forEach((c) => {
      if (c.cellRefPos) {
        let posobj = commonSheetJs.convertExcelToLuckysheet(c.cellRefPos)
        if (type == 'row' && posobj.r >= endIndex) {
          posobj.r = posobj.r - number
        }
        if (type == 'column' && posobj.c >= endIndex) {
          posobj.c = posobj.c - number
        }
        let pos = commonSheetJs.convertLuckysheetToExcel(posobj)
        c.cellRefPos = pos
      }
    })
  }

  if (formulaSettings) {
    if (formulaSettings.type == 'LOOKUP' && formulaSettings.parameter.conditions) {
      formulaSettings.parameter.conditions.forEach((x) => {
        if (x.cellPos) {
          x.cellPos = getNewPos2({ type, cellPos: x.cellPos, endIndex, number })
        }
      })
    }
    if (formulaSettings.type == 'GRANDTOTAL' && formulaSettings.parameter.valueCellPos) {
      const valueCellPos = formulaSettings.parameter.valueCellPos
      if (valueCellPos) {
        formulaSettings.parameter.valueCellPos = getNewPos2({ type, cellPos: valueCellPos, endIndex, number })
      }
    }
    if (formulaSettings.type == 'SUBTOTAL') {
      const sectionCellPos = formulaSettings.parameter.sectionCellPos
      const valueCellPos = formulaSettings.parameter.valueCellPos
      if (valueCellPos) {
        formulaSettings.parameter.valueCellPos = getNewPos2({ type, cellPos: valueCellPos, endIndex, number })
      }
      if (sectionCellPos) {
        formulaSettings.parameter.sectionCellPos = getNewPos2({ type, cellPos: sectionCellPos, endIndex, number })
      }
    }
    if (formulaSettings.type == 'CALCULATE') {
      const formula = formulaSettings.parameter.formula
      if (formula) {
        const PATTERN = /([\+\-\*\/\(\)%&=><^:;,\s]|>=|<=|<>)/
        const PATTERN2 = /^([a-zA-Z]+)(\d+)$/
        let formulaSplits = formula.split(PATTERN).filter(Boolean)
        formulaSplits.forEach((x, i) => {
          if (PATTERN2.test(x)) {
            formulaSplits[i] = getNewPos2({ type, cellPos: x, endIndex, number })
          }
        })
        formulaSettings.parameter.formula = formulaSplits.join('')
      }
    }
  }
  return myv
}
function getNewPos2({ type, cellPos, endIndex, number }) {
  let posobj = commonSheetJs.convertExcelToLuckysheet(cellPos)
  if (type == 'row' && posobj.r >= endIndex) {
    posobj.r = posobj.r - number
  }
  if (type == 'column' && posobj.c >= endIndex) {
    posobj.c = posobj.c - number
  }
  let pos = commonSheetJs.convertLuckysheetToExcel(posobj)
  return pos
}
function isIncludesDel({ startIndex, endIndex, type, cellPos }) {
  let posobj = commonSheetJs.convertExcelToLuckysheet(cellPos)
  if (type == 'row') {
    return posobj.r >= startIndex && posobj.r <= endIndex
  } else if (type == 'column') {
    return posobj.c >= startIndex && posobj.c <= endIndex
  }
}

export default luckysheetHookJS
