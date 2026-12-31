import { defineStore } from 'pinia'
const sheetStore = defineStore('sheet', {
  state: () => {
    return {
      dragItem: '', //当前拖拽元素
      cnCardParams: null, // 卡片定义
      cnCardPocketParams: null, // 卡片临时定义
      cnCardData: [], // 卡片数据
      allSheetsData: [], // luckysheet 数据
      sheetsSettings: {}, // luckysheet 设置
    }
  },
  actions: {
    setDragItem(data: any) {
      this.dragItem = data
    },
    setCnCardParams(data: any) {
      if (!data) {
        this.cnCardParams = data
        return
      }
      data.definition = typeof data.definition == 'string' ? JSON.parse(data.definition) : data.definition
      const cells = data.definition?.parameter?.cells || []
      const dataSets = data.definition?.parameter?.dataSets || []
      if (cells) {
        cells.forEach((x) => {
          x.formulaSettings.parameter = typeof x.formulaSettings.parameter == 'string' ? JSON.parse(x.formulaSettings.parameter) : x.formulaSettings.parameter
        })
      }
      if (dataSets) {
        data.definition.parameter.dataSets = dataSets.map((x) => {
          x.definition = typeof x.definition == 'string' ? JSON.parse(x.definition) : x.definition
          return x
        })
      }

      this.cnCardParams = data
    },
    setCnCardPocketParams(data: any) {
      if (!data) {
        this.cnCardPocketParams = data
        return
      }
      data.definition = typeof data.definition == 'string' ? JSON.parse(data.definition) : data.definition
      const cells = data.definition?.parameter?.cells || []
      const dataSets = data.definition?.parameter?.dataSets || []
      if (cells) {
        cells.forEach((x) => {
          x.formulaSettings.parameter = typeof x.formulaSettings.parameter == 'string' ? JSON.parse(x.formulaSettings.parameter) : x.formulaSettings.parameter
        })
      }
      if (dataSets) {
        data.definition.parameter.dataSets.forEach((x) => {
          x.definition = typeof x.definition == 'string' ? JSON.parse(x.definition) : x.definition
        })
      }
      this.cnCardPocketParams = data
    },
    setCnCardData(data: any) {
      this.cnCardData = data
    },
    setAllSheetsData(data: any) {
      this.allSheetsData = data
    },
    setSheetsSettings(data: any) {
      this.sheetsSettings = data
    },
  },
})
export default sheetStore
