import commonSheetJs from '@/script/commonSheet'

const excelTools = {
  getConditionalFormatting(luckysheet_conditionformat_save, searchData, celldata) {
    let conditionalFormatting: any = []
    luckysheet_conditionformat_save.forEach((condition) => {
      if (condition.type == 'colorGradation') {
        const cellrange = condition.cellrange
        cellrange.forEach((x) => {
          const rangpos = commonSheetJs.convertLuckysheetToExcel({ c: x.column[0], r: x.row[0] })
          const filterList = searchData
            .filter((s) => s.o == rangpos)
            .map((s) => {
              if (s.f && !s.v) {
                const posobj = commonSheetJs.convertExcelToLuckysheet(s.p)
                const findcell = celldata.find((c) => c.r == posobj.r && c.c == posobj.c)
                if (findcell && findcell.v) {
                  s.v = findcell.v.v
                }
              }
              return s
            })

          // 将数组按 p字段一列的分成多个数组
          let newFilterList = initFilterList(filterList)

          newFilterList.forEach((list) => {
            // 中位数
            const vals = list.map((c) => c.v).sort((a, b) => a - b)
            // 确定中位数
            let median = 0
            const middleIndex = Math.floor(vals.length / 2)
            if (vals.length % 2 === 0) {
              median = (vals[middleIndex - 1] + vals[middleIndex]) / 2
            } else {
              median = vals[middleIndex]
            }
            const medianItem = list.find((c) => c.v === median)

            // 找到最小和最大的 p 值
            var minItem = list[0]
            var maxItem = list[list.length - 1]

            const ref = `${minItem.p}:${maxItem.p}`
            const colors = condition.format.map((c) => {
              return {
                argb: rgbToHex(c),
              }
            })
            const colorarr = convertColorStringsToRGBArray(condition.format)

            const item = {
              ref,
              rules: [
                {
                  type: 'colorScale',
                  cfvo:
                    colors.length == 2
                      ? [
                          { type: 'min', value: vals[0], colorarr: colorarr[0] },
                          { type: 'max', value: vals[vals.length - 1], colorarr: colorarr[1] },
                        ]
                      : [
                          { type: 'min', value: vals[0], colorarr: colorarr[0] },
                          { type: 'num', value: median, colorarr: colorarr[1] },
                          { type: 'max', value: vals[vals.length - 1], colorarr: colorarr[2] },
                        ],
                  color: colors,
                },
              ],
            }
            conditionalFormatting.push(item)
          })
        })
      }
    })

    return conditionalFormatting
  },
}

// 将 RGB 转换为十六进制
function rgbToHex(rgb) {
  // 分割 RGB 字符串并转换为整数
  var rgbArray = rgb
    .substring(4, rgb.length - 1)
    .split(', ')
    .map(Number)

  var hex = 'FF' + ((1 << 24) + (rgbArray[0] << 16) + (rgbArray[1] << 8) + rgbArray[2]).toString(16).slice(1).toUpperCase()
  return hex
}
// 把rgb颜色转为数组
function convertColorStringsToRGBArray(colorStrings) {
  var rgbArray = []
  // 遍历颜色字符串数组
  for (var i = 0; i < colorStrings.length; i++) {
    // 提取每个颜色字符串中的RGB值
    var rgbValues = colorStrings[i].match(/\d+/g).map(Number)
    rgbArray.push(rgbValues)
  }
  return rgbArray
}

// 把数值按列分割成多个数组
function initFilterList(list) {
  let newList = []
  const allKeys = list.map((x) => x.p.replace(/[0-9]/g, '').trim())
  const keys = [...new Set(allKeys)]

  newList = keys.map((k) => {
    const filterlist = list.filter((x) => {
      const curp = x.p.replace(/[0-9]/g, '').trim()
      return curp == k
    })
    return filterlist
  })
  return newList
}

export default excelTools
