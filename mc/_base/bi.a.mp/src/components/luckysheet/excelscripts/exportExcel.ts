import ExcelJS from 'exceljs'
import commonSheetJs from '@/script/commonSheet'
import excelTools from './excelTools'

export async function exportLuckyToExcel(buffer, nameCN) {
  download_file(buffer, nameCN + '.xlsx')
}

//下载文件
function download_file(buffer, fileName) {
  console.log('导出')
  let fileURL = window.URL.createObjectURL(new Blob([buffer]))
  let fileLink = document.createElement('a')
  fileLink.href = fileURL
  fileLink.setAttribute('download', fileName)
  document.body.appendChild(fileLink)
  fileLink.click()
}

/**
 *
 * luckysheet数据 转为 exceljs 导出需要的数据
 *
 */

export async function getLuckyToExcel({ searchData, bookmarkres, sheetData, sheetOption }) {
  const celldata = sheetData[0].celldata
  const workbook = new ExcelJS.Workbook()
  const worksheet = workbook.addWorksheet('Sheet1')

  workbook.calcProperties.fullCalcOnLoad = true
  // 工作表属性
  worksheet.properties.outlineLevelCol = 2
  worksheet.properties.defaultRowHeight = 24

  worksheet.unprotect()

  // 设置列,这里的width就是列宽
  worksheet.columns = []
  //这里是数据列表
  // const data = []
  // 批量插入数据
  // data.forEach((item) => worksheet.addRow(item))

  // 色阶
  if (sheetOption && sheetOption.luckysheet_conditionformat_save && sheetOption.luckysheet_conditionformat_save.length) {
    const conditionalFormatting = excelTools.getConditionalFormatting(sheetOption.luckysheet_conditionformat_save, searchData, celldata)
    conditionalFormatting.forEach((x) => {
      worksheet.addConditionalFormatting(x)
    })
  }

  // 隐藏行列：根据隐藏的行列找到定义单元格 再找到定义单元格显示的行列数 再设置隐藏
  const hidpos = getHiddenPos(bookmarkres, searchData)
  hidpos.cols.forEach((x) => {
    const hidden_c = commonSheetJs.convertExcelToLuckysheet(x + 1)
    const dobCol = worksheet.getColumn(hidden_c.c + 1)
    dobCol.hidden = true
  })
  hidpos.rows.forEach((x) => {
    const dobCol = worksheet.getRow(x)
    dobCol.hidden = true
  })

  // 设置单元格值
  setCellData({ worksheet, searchData, bookmarkres, celldata })
  // 设置合并单元格
  setMergeCells({ worksheet, searchData })

  worksheet.eachRow((row, rowNumber) => {
    row.height = 24 // 设置每一行的行高为全局行高
  })
  worksheet.columns.forEach((column) => {
    column.width = 16 // 设置每一列的列宽为全局列宽
  })

  // 写入文件
  const buffer = await workbook.xlsx.writeBuffer()
  return { buffer, worksheet }
}

function setCellData({ worksheet, searchData, bookmarkres, celldata }) {
  const { cells } = bookmarkres.definition.parameter
  const settings = bookmarkres.definition.settings
  const elementSet = settings.elementSet ? JSON.parse(settings.elementSet) : {}
  const { config } = elementSet.sheetOption

  const conditionalFormattings = initConditionalFormattings(worksheet.conditionalFormattings || [])

  searchData.forEach((d) => {
    const { o, p, v, m, f } = d
    // 公式单元格
    if (f) {
      const cellpos = commonSheetJs.convertExcelToLuckysheet(d.p)
      const cell_formula_value = getCellFormulaValue(cellpos, celldata)
      const f_val = formatNumber(cell_formula_value)
      worksheet.getCell(p).value = { formula: f, result: f_val }
      // 色阶设置
      worksheet.getCell(p).conditionalSetObj = initConditionalSet({ ...d, v: f_val }, conditionalFormattings)
    } else {
      // 普通单元格
      worksheet.getCell(p).value = formatNumber(v)
      // 色阶设置
      worksheet.getCell(p).conditionalSetObj = initConditionalSet(d, conditionalFormattings)
    }

    // 单元格样式
    const cell = cells.find((c) => c.pos == o)
    const displaySettings = cell && cell.displaySettings && JSON.parse(cell.displaySettings)
    if (displaySettings) {
      const { bg, mc, bl, it, cl, un, fs, fc, ht, vt, ct } = displaySettings
      // bg 单元格背景 mc 合并单元格 bl 加粗 it 斜体 cl 删除线 un 下划线 fs 字号 fc 字体颜色 ht 水平对齐 vt 垂直对齐 ct 格式
      // mc  r: 0, //主单元格的行号 c: 0, //主单元格的列号 rs: 2, //合并单元格占的行数 cs: 2 //合并单元格占的列数
      let fill = fillConvert(bg)
      let font = fontConvert({ bl, it, cl, un, fs, fc })
      let alignment = alignmentConvert({ ht, vt })

      if (mc && !d.m) {
        const posobj = commonSheetJs.convertExcelToLuckysheet(d.p)
        // 开始行，开始列，结束行，结束列合并
        worksheet.mergeCells(posobj.r + 1, posobj.c + 1, posobj.r + mc.rs, posobj.c + mc.cs)
      }

      let target = worksheet.getCell(p)
      if (bg) target.fill = fill
      target.font = font
      target.alignment = alignment

      if (ct && ct.fa && ct.fa != 'General') {
        target.numFmt = ct && ct.fa
        const cellpos = commonSheetJs.convertExcelToLuckysheet(d.p)
        const cell_formula_value = getCellFormula_m(cellpos, celldata)
        const f_val = formatNumber(cell_formula_value)
        worksheet.getCell(p).numFmt_val = f_val
      }
      if (ct && ct.fa && ct.fa == 'General' && ct.s) {
        worksheet.getCell(p).ct_s = ct.s
      }
    } else {
      worksheet.getCell(p).alignment = { vertical: 'middle', horizontal: 'left' }
    }

    worksheet.getCell(p).border = {
      top: { style: 'thin', color: { argb: 'D9D9D9' } },
      left: { style: 'thin', color: { argb: 'D9D9D9' } },
      bottom: { style: 'thin', color: { argb: 'D9D9D9' } },
      right: { style: 'thin', color: { argb: 'D9D9D9' } },
    }
  })
  setBorder(config.borderInfo, worksheet, searchData)
}
function fillConvert(bg) {
  if (!bg) {
    return {}
  }
  let fill = {
    type: 'pattern',
    pattern: 'darkGray',
    fgColor: { argb: bg.replace('#', '') },
    bgColor: { argb: bg.replace('#', '') },
  }
  return fill
}
function fontConvert({ bl = 0, it = 0, cl = 0, un = 0, fs = 10, fc = '#000000' }) {
  return {
    bold: bl == 1,
    italic: it == 1,
    strike: cl == 1,
    underline: un == 1,
    size: fs,
    color: { argb: fc.replace('#', '') },
  }
}
function alignmentConvert({ ht = 'default', vt = 'default' }) {
  const luckyToExcel: any = {
    vertical: {
      0: 'middle',
      1: 'top',
      2: 'bottom',
      default: 'middle',
    },
    horizontal: {
      0: 'center',
      1: 'left',
      2: 'right',
      default: 'left',
    },
  }
  return {
    vertical: luckyToExcel.vertical[vt],
    horizontal: luckyToExcel.horizontal[ht],
  }
}
function setBorder(luckyBorderInfo, worksheet, searchData) {
  if (!Array.isArray(luckyBorderInfo)) return
  luckyBorderInfo.forEach(function (elem) {
    let border = borderConvert(elem.borderType, elem.style, elem.color)
    let rang = elem.range && elem.range[0]
    if (rang && rang.row_focus != null && rang.column_focus != null) {
      const rangeCells = getRangeCells(rang.row, rang.column, searchData)
      rangeCells.forEach((r) => {
        worksheet.getCell(r[0] + 1, r[1] + 1).border = border
      })
    }
  })
}
function getRangeCells(row, column, searchData) {
  let result = []
  let oCells = []
  for (let i = row[0]; i <= row[1]; i++) {
    for (let j = column[0]; j <= column[1]; j++) {
      oCells.push([i, j])
      // result.push([i, j])
    }
  }
  searchData.forEach((x) => {
    if (x.o && x.p) {
      const oPos = commonSheetJs.convertExcelToLuckysheet(x.o)
      const pPos = commonSheetJs.convertExcelToLuckysheet(x.p)
      // const findOcell = oCells.find((c) => c[0] == oPos.r && c[1] == oPos.c && (c[0] !== pPos.r || c[1] !== pPos.c))
      const findOcell = oCells.find((c) => c[0] == oPos.r && c[1] == oPos.c)
      if (findOcell) {
        result.push([pPos.r, pPos.c])
      }
    }
  })
  return result
}
function borderConvert(borderType, style = 1, color = '#000') {
  if (!borderType) {
    return {}
  }
  const luckyToExcel = {
    type: {
      'border-all': 'all',
      'border-top': 'top',
      'border-right': 'right',
      'border-bottom': 'bottom',
      'border-left': 'left',
    },
    style: {
      0: 'none',
      1: 'thin',
      2: 'hair',
      3: 'dotted',
      4: 'dashDot', // 'Dashed',
      5: 'dashDot',
      6: 'dashDotDot',
      7: 'double',
      8: 'medium',
      9: 'mediumDashed',
      10: 'mediumDashDot',
      11: 'mediumDashDotDot',
      12: 'slantDashDot',
      13: 'thick',
    },
  }
  let template = { style: luckyToExcel.style[style], color: { argb: color.replace('#', '') } }
  let border = {}
  if (luckyToExcel.type[borderType] === 'all') {
    border['top'] = template
    border['right'] = template
    border['bottom'] = template
    border['left'] = template
  } else {
    border[luckyToExcel.type[borderType]] = template
  }
  return border
}
function setMergeCells({ worksheet, searchData }) {
  const filterMerge = searchData.filter((x) => x.m)
  filterMerge.forEach((x) => {
    const m_pos = x.m.split(':')
    worksheet.mergeCells(m_pos[0], m_pos[1])
  })
}

// 数值显示格式
function formatNumber(v) {
  if (typeof v !== 'number') {
    return v
  }
  if (v % 1 !== 0 && v.toString().split('.')[1].length > 2) {
    return parseFloat(v.toFixed(2))
  }
  return v
}

// 预览
/**
 *
 *
 * exceljs 转为 html 预览
 *
 *
 */
// 转换worksheet数据为HTML表格
export async function worksheetToHtml({ worksheet, settings, pagging }) {
  // 如果设置了分页 则只取行数在分页区间的单元格
  // 如果设置了冻结表头 则只取行数在表头区间 和 分页区间的单元格
  const isPagination = settings?.styleSet?.isPagination || ''
  let pagging_r = [(pagging.currentpage - 1) * pagging.size + 1, pagging.currentpage * pagging.size + 1]
  let pagging_r_freeze = []
  if (pagging.freezeValue) {
    pagging_r_freeze = [1, pagging.freezeValue + 1]
    pagging_r = [(pagging.currentpage - 1) * pagging.size + 1 + pagging.freezeValue, pagging.currentpage * pagging.size + 1 + pagging.freezeValue]
  }

  const _merges = worksheet._merges
  const columns = worksheet.columns
  const hiddenColumns = worksheet.columns.filter((x) => x.hidden).map((x) => x._number)
  // 解析 Excel 内容为 HTML
  let htmlContent = `<table class="sheetTable" border="1" style="width: 100%;background:#fff">`
  worksheet.eachRow({ includeEmpty: true }, function (row, rowNumber) {
    htmlContent += '<tr>'
    if (
      isPagination &&
      !(rowNumber >= pagging_r[0] && rowNumber < pagging_r[1]) &&
      !(pagging_r_freeze.length && rowNumber >= pagging_r_freeze[0] && rowNumber < pagging_r_freeze[1])
    )
      return
    if (row.hidden) return
    row.eachCell({ includeEmpty: true }, function (cell, colNumber) {
      if (hiddenColumns.includes(cell.col)) return

      const cellStyle = cell.style
      let styleAttr = 'width:120px;height:36px;'
      if (cellStyle) {
        const { font, fill, border, alignment } = cellStyle
        if (font) {
          styleAttr += `font-weight: ${font.bold ? 'bold' : 'normal'};`
          styleAttr += `font-style: ${font.italic ? 'italic' : 'normal'};`
          styleAttr += `color: #${font.color.argb};`
          styleAttr += `font-size: ${Number(font.size) + 4}px;`
          if (font.underline) {
            styleAttr += `text-decoration: underline;`
          }
          if (font.strike) {
            styleAttr += `text-decoration:line-through;`
          }

          // 更多字体样式属性...
        }
        // 背景
        if (fill) {
          styleAttr += `background-color: #${fill.fgColor.argb};`
          // 更多背景填充样式属性...
        }
        // 边框
        if (border) {
          if (border.bottom) {
            styleAttr += `border-bottom: 1px solid #${border.bottom.color.argb};`
          }
          if (border.top) {
            styleAttr += `border-top: 1px solid #${border.top.color.argb};`
          }
          if (border.left) {
            styleAttr += `border-left: 1px solid #${border.left.color.argb};`
          }
          if (border.right) {
            styleAttr += `border-right: 1px solid #${border.right.color.argb};`
          }
        }
        // 居中
        if (alignment) {
          if (alignment.horizontal) {
            styleAttr += `text-align: ${alignment.horizontal};`
          }
        }
      }
      if (cell.isMerged && cell.address != cell.master.address) {
        // 如果分页 且是分页后第一行 兼容第一行不显示情况
        const mc = commonSheetJs.convertExcelsTocr(cell.address + ':' + cell.address)
        if (isPagination && pagging.currentpage > 1 && mc.r + 1 == pagging_r[0]) {
          let colspan = ''
          let rowspan = ''
          let td_val = ''
          const findmerge = _merges[cell.master.address]
          const mergemc = commonSheetJs.convertExcelsTocr(findmerge.range)
          colspan = mergemc.cs
          rowspan = mergemc.r + mergemc.rs - pagging_r[0] + 1
          if (cell.formula && typeof cell.value == 'object') {
            td_val = cell.value.result || cell.result
          } else {
            if (cell.value != null) {
              td_val = cell && cell.value
            } else {
            }
          }
          if (rowspan) {
            htmlContent += `<td rowspan=${rowspan} colspan=${colspan} style="${styleAttr}">${td_val}</td>`
          } else {
            htmlContent += `<td style="${styleAttr}">${td_val}</td>`
          }
        }
      } else {
        let colspan = ''
        let rowspan = ''
        let td_val = ''
        if (cell.isMerged && cell.address == cell.master.address) {
          const findmerge = _merges[cell.address]
          const mc = commonSheetJs.convertExcelsTocr(findmerge.range)
          colspan = mc.cs
          rowspan = mc.rs
        }
        if (cell.numFmt) {
          td_val = cell.numFmt_val || cell.numFmt_val
        } else if (cell.formula && typeof cell.value == 'object') {
          td_val = cell.value.result || cell.result
        } else {
          if (cell.value != null) {
            td_val = cell && cell.value
          } else {
          }
        }

        // 色阶
        if (cell.conditionalSetObj) {
          styleAttr += `background-color: ${cell.conditionalSetObj.color};`
        }

        if (!td_val && cell.ct_s) {
          td_val = cell.ct_s.map((s) => {
            let s_style = ''
            if (s.fc) {
              s_style += `color: ${s.fc};`
            }
            return `<span style="${s_style}">${s.v}</span>`
          })
        }

        if (rowspan) {
          htmlContent += `<td rowspan=${rowspan} colspan=${colspan} style="${styleAttr}">${td_val}</td>`
        } else {
          htmlContent += `<td style="${styleAttr}">${td_val}</td>`
        }
      }
    })
    htmlContent += '</tr>'
  })
  htmlContent += '</table>'
  return htmlContent
}

function getCellFormulaValue(cell, celldata) {
  const findcell = celldata.find((x) => {
    return x.r == cell.r && x.c == cell.c
  })
  return findcell && findcell.v && findcell.v.v
}
function getCellFormula_m(cell, celldata) {
  const findcell = celldata.find((x) => {
    return x.r == cell.r && x.c == cell.c
  })

  const val = findcell && findcell.v && findcell.v.m
  return val || val === 0 ? val : ''
}

function initConditionalFormattings(conditionalFormattings) {
  return conditionalFormattings.map((x) => {
    const refs = x.ref.split(':')
    const startRange = nonNumberPartAndNumberPart(refs[0])
    const endRange = nonNumberPartAndNumberPart(refs[1])
    x.cellStart = startRange.nonNumberPart
    x.cellStartVal = startRange.numberPart
    x.cellSEnd = endRange.nonNumberPart
    x.cellSEndVal = endRange.numberPart
    return x
  })
}

function initConditionalSet(d, conditionalFormattings) {
  const curRange = d.p && nonNumberPartAndNumberPart(d.p)
  const findFormat = conditionalFormattings.find((x) => {
    return x.cellStart == curRange.nonNumberPart && curRange.numberPart >= x.cellStartVal && curRange.numberPart <= x.cellSEndVal
  })
  if (findFormat) {
    const color = getColorForValue(d.v, findFormat)
    return {
      color,
    }
  } else {
    return null
  }
}

function nonNumberPartAndNumberPart(str) {
  const nonNumberPart = str.replace(/[0-9]/g, '').trim()
  const numberPart = parseFloat(str.replace(/[^0-9.-]/g, ''))
  return { nonNumberPart, numberPart }
}

// 根据当前值和 最大最小值 和色阶颜色区间 获取当前值的颜色
function getColorForValue(value, findFormat) {
  const colors = findFormat.rules[0]?.color
  const cfvo = findFormat.rules[0]?.cfvo
  if (colors.length == 2) {
    const startColor = cfvo[0].colorarr
    const endColor = cfvo[1].colorarr

    // 计算从起始颜色到中间颜色的渐变
    const color = []
    const ratio = value / cfvo[1].value
    for (let i = 0; i < 3; i++) {
      const curcolor = Math.round(startColor[i] + (endColor[i] - startColor[i]) * ratio)
      color[i] = curcolor > 255 ? curcolor : curcolor < 0 ? 0 : curcolor
    }
    // 返回颜色值
    return 'rgb(' + color.join(',') + ')'
  } else if (colors.length == 3) {
    // 定义起始颜色和结束颜色
    const startColor = cfvo[0].colorarr
    const middleColor = cfvo[1].colorarr
    const endColor = cfvo[2].colorarr
    const color = []

    if (value <= cfvo[1].value) {
      // 计算从起始颜色到中间颜色的渐变
      const ratio = value / cfvo[1].value
      for (let i = 0; i < 3; i++) {
        const curcolor = Math.round(startColor[i] + (middleColor[i] - startColor[i]) * ratio)
        color[i] = curcolor > 255 ? curcolor : curcolor < 0 ? 0 : curcolor
      }
    } else {
      // 计算从中间颜色到结束颜色的渐变
      const ratio = (value - cfvo[1].value) / cfvo[1].value
      for (let i = 0; i < 3; i++) {
        const curcolor = Math.round(middleColor[i] + (endColor[i] - middleColor[i]) * ratio)
        color[i] = curcolor > 255 ? curcolor : curcolor < 0 ? 0 : curcolor
      }
    }
    // 返回颜色值
    return 'rgb(' + color.join(',') + ')'
  }
}

function getHiddenPos(bookmarkres, searchData) {
  const { cells } = bookmarkres.definition.parameter
  const settings = bookmarkres.definition.settings
  const elementSet = settings.elementSet ? JSON.parse(settings.elementSet) : {}
  const { config } = elementSet.sheetOption
  const { colhidden, rowhidden } = config

  const columns = []
  const rows = []
  for (const key in colhidden) {
    if (colhidden.hasOwnProperty(key) && colhidden[key] === 0) {
      columns.push(parseInt(key))
    }
  }
  for (const key in rowhidden) {
    if (rowhidden.hasOwnProperty(key) && rowhidden[key] === 0) {
      rows.push(parseInt(key))
    }
  }
  // 隐藏行列
  const filterColHideCell = cells
    .filter((x) => {
      const cellpos = commonSheetJs.convertExcelToLuckysheet(x.pos)
      return columns.includes(cellpos.c)
    })
    .map((x) => x.pos)
  const filterRowHideCell = cells
    .filter((x) => {
      const cellpos = commonSheetJs.convertExcelToLuckysheet(x.pos)
      return rows.includes(cellpos.r)
    })
    .map((x) => x.pos)
  // 隐藏行列显示位置
  const filterColSearch = searchData
    .filter((x) => filterColHideCell.includes(x.o))
    .map((x) => {
      const rang = nonNumberPartAndNumberPart(x.p)
      return rang.nonNumberPart
    })
  const filterRowSearch = searchData
    .filter((x) => filterRowHideCell.includes(x.o))
    .map((x) => {
      const rang = nonNumberPartAndNumberPart(x.p)
      return rang.numberPart
    })

  return { cols: [...new Set(filterColSearch)], rows: [...new Set(filterRowSearch)] }
}
