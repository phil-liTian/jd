import jsondata from '@/jsondatas/staticdata.js'

export function getTagOptions(_this) {
  let allColor = jsondata.allColor

  let option = {}
  getcolor()

  switch (type) {
    case 'card':
      getCard()
      break
    case 'pie':
      getPie()
      break
    case 'line':
      if (searchParam.usage === 'Retention') {
        getRetentionLineBar('line')
      } else {
        getLineBar('line')
      }
      break
    case 'bar':
      if (searchParam.usage === 'Retention') {
        getRetentionLineBar('bar')
      } else {
        getLineBar('bar')
      }
      break
    case 'bar_line':
      getLineBar('bar_line')
      break
    case 'biaxial_graph':
      getBiaxialGraph()
      break
  }

  //颜色
  function getcolor() {
    let mainColor = _this.basicInfo.project.mainColor
    let curColor = ''
    curColor = allColor['color' + mainColor]
    option.color = curColor[themeSet.categoryColor]
  }
}
