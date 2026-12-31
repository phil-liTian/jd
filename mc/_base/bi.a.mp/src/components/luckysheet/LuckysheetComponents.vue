<template>
  <div class="luckysheet-comp" style="height: 100%">
    <div id="sheetContainer"></div>
    <div class="dynamic-drawer">
      <dynamicDrawer :key="dynamickey" @submit="dynamicSubmit" />
      <formulaDrawer @submit="formulaSubmit" />
    </div>
    <el-button v-if="env.VITE_NODE_ENV !== 'production'" @click="getAllSheetsData">获取数据</el-button>
  </div>
  <!-- 选择函数 -->
  <!-- <formulaDialog :key="formulakey" :propsFormulaVisible="formulaVisible" :propCellInfo="selectCellInfo" @close="closeType" @submit="formulaSubmit" /> -->
  <!-- 动态属性 -->
  <!-- <dynamicDialog @submit="dynamicSubmit" /> -->
</template>

<script setup lang="ts">
import { ref, onMounted, computed, nextTick, provide, onBeforeUnmount } from 'vue'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import bus from '@/plugin/bus'
import formulaDialog from '@/components/luckysheet/formulas/index.vue'
import dynamicDialog from '@/components/luckysheet/dynamics/index.vue'
import dynamicDrawer from './dynamics/dynamicDrawer.vue'
import formulaDrawer from './formulas/formulaDrawer.vue'
import luckysheetHookJS from './luckysheetHookJS'
import storeSheet from '@/stores/sheet'
const env = import.meta.env
const sheetStore = storeSheet()
const dragItem = computed(() => sheetStore.dragItem)

const props = defineProps<{
  propCardList?: any
  opts?: any
  onCreated?: any
}>()

let luckysheet: any = null
const dynamickey = ref(0)
const init = async () => {
  await nextTick()

  window.luckysheet.destroy()
  luckysheet = window.luckysheet

  const celldata = props?.opts?.celldata || []
  const calcChain = celldata
    .filter((x) => x.v && x.v.f)
    .map((x) => {
      return {
        r: x.r, //行数
        c: x.c, //列数
        index: 1, //工作表id
        func: [true, 1, x.v.f], //公式信息，包含公式计算结果和公式字符串
        color: 'w', //"w"：采用深度优先算法 "b":普通计算
        parent: null,
        chidren: {},
        times: 200,
      }
    })

  const sheetOptions = {
    title: '',
    lang: 'zh',
    showinfobar: false,
    showtoolbar: true,
    showsheetbar: false,
    config: {
      authority: {
        sheet: 1,
      },
    },
    forceCalculation: true,
    showtoolbarConfig: {
      undoRedo: true, //撤销重做，注意撤消重做是两个按钮，由这一个配置决定显示还是隐藏
      paintFormat: true, //格式刷
      currencyFormat: false, //货币格式
      percentageFormat: true, //百分比格式
      numberDecrease: true, // '减少小数位数'
      numberIncrease: true, // '增加小数位数
      moreFormats: true, // '更多格式'
      font: false, // '字体'
      fontSize: true, // '字号大小'
      bold: true, // '粗体 (Ctrl+B)'
      italic: true, // '斜体 (Ctrl+I)'
      strikethrough: true, // '删除线 (Alt+Shift+5)'
      underline: true, // '下划线 (Alt+Shift+6)'
      textColor: true, // '文本颜色'
      fillColor: true, // '单元格颜色'
      border: true, // '边框'
      mergeCell: true, // '合并单元格'
      horizontalAlignMode: true, // '水平对齐方式'
      verticalAlignMode: true, // '垂直对齐方式'
      textWrapMode: false, // '换行方式'
      textRotateMode: false, // '文本旋转方式'
      image: false, // '插入图片'
      link: false, // '插入链接'
      chart: false, // '图表'（图标隐藏，但是如果配置了chart插件，右击仍然可以新建图表）
      postil: false, //'批注'
      pivotTable: false, //'数据透视表'
      function: false, // '公式'
      frozenMode: false, // '冻结方式'
      sortAndFilter: false, // '排序和筛选'
      conditionalFormat: true, // '条件格式'
      dataVerification: false, // '数据验证'
      splitColumn: false, // '分列'
      screenshot: false, // '截图'
      findAndReplace: false, // '查找替换'
      protection: false, // '工作表保护'
      print: false, // '打印'
    },
    //自定义单元格右键菜单
    cellRightClickConfig: {
      // copy: false, // 复制
      copyAs: false, // 复制为
      // paste: false, // 粘贴
      // insertRow: false, // 插入行
      // insertColumn: false, // 插入列
      // deleteRow: false, // 删除选中行
      // deleteColumn: false, // 删除选中列
      // deleteCell: false, // 删除单元格
      // hideRow: false, // 隐藏选中行和显示选中行
      // hideColumn: false, // 隐藏选中列和显示选中列
      rowHeight: false, // 行高
      columnWidth: false, // 列宽
      // clear: false, // 清除内容
      matrix: false, // 矩阵操作选区
      sort: false, // 排序选区
      filter: false, // 筛选选区
      chart: false, // 图表生成
      image: false, // 插入图片
      link: false, // 插入链接
      data: false, // 数据验证
      cellFormat: false, // 设置单元格格式
    },
    hook: {
      // 卡片数据拖拽到单元格触发
      cellDragStop(cell: any, position: any, sheet: any, ctx: any, event: any) {
        const getRange = luckysheet.getRange()
        luckysheetHookJS.cellDragStop({ luckysheet, dragItem: dragItem.value, position })
        // 如果 拖拽的格子是鼠标选中格子 更新当前选中格子
        if (getRange[0].row[0] == position.r && getRange[0].column[0] == position.c) {
          const getRangeValuesWithFlatte = luckysheet.getRangeValuesWithFlatte()
          cellMousedown({ cell: getRangeValuesWithFlatte[0], position })
        }

        // if (dragItem.value) {
        //   const dynamicSettings = {
        //     expandRefs: [{ direction: 'Vertical', cellRefPos: '' }],
        //     isDistinct: false,
        //     needMergeAdjacentCells: false,
        //     disableExpandCount: false,
        //   }
        //   const myv = { formulaSettings: { type: 'HOOK', parameter: { datasetID: dragItem.value.customid, alias: dragItem.value.fullAlias } }, dynamicSettings }
        //   luckysheet.setCellValue(position.r, position.c, { v: `{${dragItem.value.title}}`, myv: JSON.stringify(myv) })
        // }
      },
      // 进入单元格编辑模式之前触发
      cellEditBefore(range: any) {
        return cellEditBefore({ range })
      },
      // 单元格点击后的事件，return false则终止之后的点击操作
      cellMousedown(cell: any, position: any, sheet: any, ctx: any) {
        cellMousedown({ cell, position })
      },
      // 更新这个单元格后触发
      cellUpdated(r, c, oldValue, newValue, isRefresh) {},
      cellUpdateBefore() {},
      cellRenderAfter() {},
      rangeEditBefore() {},
      updated(operate) {
        luckysheetHookJS.updated({ luckysheet, range: operate.range, selectCellInfo })
      },
      rangePasteBefore() {},
      deleteCell() {},
      clearCell() {},
      // 插入删除行列时，后面的单元格公式属性内关联的单元格要同步修改
      rowInsertBefore(startIndex, number, pos, type) {
        luckysheetHookJS.rowInsertBefore({ luckysheet, startIndex, number, pos, type })
      },
      rowDeleteBefore(startIndex, endIndex, type) {
        // 如果删除行列 被引用则禁止删除并提示
        if (luckysheetHookJS.testRowDelete({ luckysheet, startIndex, endIndex, type })) {
          ElMessage({
            message: '删除列内单元格被引用,不能删除!',
            type: 'error',
          })
          return false
        }
        luckysheetHookJS.rowDeleteBefore({ luckysheet, startIndex, endIndex, type })
      },

      // rowTitleCellRenderBefore: function (rowNum, postion, ctx) {
      //   // console.log(rowNum);
      // },
      // rowTitleCellRenderAfter: function (rowNum, postion, ctx) {
      //   // console.log(ctx);
      // },
      // columnTitleCellRenderBefore: function (columnAbc, postion, ctx) {
      //   // console.log(columnAbc);
      // },
      // columnTitleCellRenderAfter: function (columnAbc, postion, ctx) {
      //   // console.log(postion);
      // },
      // cellRenderBefore: function (cell, postion, sheetFile, ctx) {
      //   // console.log(cell,postion,sheetFile,ctx);
      // },
      // sheetMousemove: function (cell, postion, sheetFile, moveState, ctx) {
      //   // console.log(cell,postion,sheetFile,moveState,ctx);
      // },
      // sheetMouseup: function (cell, postion, sheetFile, moveState, ctx) {
      //   debugger
      //   // console.log(cell,postion,sheetFile,moveState,ctx);
      // },
      // cellAllRenderBefore: function (data, sheetFile, ctx) {
      //   debugger
      //   // console.info(data,sheetFile,ctx)
      // },
      // sheetActivate: function (index, isPivotInitial, isNewSheet) {
      //   debugger
      //   // console.info(index, isPivotInitial, isNewSheet)
      // },
      // rangeSelect: function (index, sheet) {
      //   debugger
      //   // console.info(index, sheet)
      // },
      // commentInsertBefore: function (r, c) {
      //   debugger
      //   // console.info(r, c)
      // },
      // commentInsertAfter: function (r, c, cell) {
      //   debugger
      //   // console.info(r, c, cell)
      // },
      // commentDeleteBefore: function (r, c, cell) {
      //   debugger
      //   // console.info(r, c, cell)
      // },
      // commentDeleteAfter: function (r, c, cell) {
      //   debugger
      //   // console.info(r, c, cell)
      // },
      // commentUpdateBefore: function (r, c, value) {
      //   // console.info(r, c, value)
      //   debugger
      // },
      // commentUpdateAfter: function (r, c, oldCell, newCell) {
      //   debugger
      //   // console.info(r, c, oldCell, newCell)
      // },
      // workbookCreateAfter: function (json) {
      //   debugger
      //   // console.info(json)
      // },
    },
    data: [
      {
        name: 'Sheet1',
        order: 1,
        index: 1,
        celldata: celldata,
        defaultRowHeight: 34,
        defaultColWidth: 120,
        calcChain,
        ...props.opts.sheetOption,
      },
    ],
    ...props.opts.options,
  }
  const _options = { ...sheetOptions, container: 'sheetContainer' }
  const copy_options = _.cloneDeep(_options)
  luckysheet.create(copy_options)
  // 如果单元格设置的数值格式被重置 则根据_options重新设置格式
  luckysheetHookJS.initCt(luckysheet, copy_options, _options)

  props.onCreated(luckysheet)
  setTimeout(() => {
    luckysheet.setRangeShow('A1', { show: false })
  }, 150)
}

const isExitEdit = ref(false)
/*------------------------------------ hook钩子函数 start --------------------------------------------*/
const editCellInfo = ref({
  isEdit: false,
  r: 0,
  c: 0,
  cellValue: '',
})
const selectCellInfo = ref({})
const cellEditBefore = ({ range }) => {
  let isok = true
  const { column, row } = range[0]
  const cellValue = luckysheet.getCellValue(row[0], column[0])
  editCellInfo.value = {
    isEdit: true,
    r: row[0],
    c: column[0],
    cellValue: cellValue,
  }

  let myv: any = {}
  if (selectCellInfo.value && selectCellInfo.value.cell && selectCellInfo.value.cell.myv) {
    myv = JSON.parse(selectCellInfo.value.cell.myv)
  }
  const formulaSettings = myv && myv.formulaSettings

  // 单元格双击/Enter 如果是空 弹出公式弹框
  if (cellValue && !isExitEdit.value) {
    if (
      String(cellValue).includes('=LOOKUP') ||
      String(cellValue).includes('=SUBTOTAL') ||
      String(cellValue).includes('=GRANDTOTAL') ||
      String(cellValue).includes('=CALCULATE') ||
      (formulaSettings && formulaSettings.type == 'HOOK' && formulaSettings.parameter)
    ) {
      document.getElementById('luckysheet-functionbox-cell')?.blur()
      setTimeout(() => luckysheet.exitEditMode(), 0)
      isok = false
      // getAllSheetsData()
    }
  }
  return isok
}

const cellMousedown = ({ cell, position }) => {
  selectCellInfo.value.position = position
  selectCellInfo.value.cell = cell
  getAllSheetsData()
}

/*------------------------------------ hook钩子函数 end --------------------------------------------*/

// 监听luckysheet键盘输入事件
const luckysheetKeydown = (event) => {
  // 如果
  if (!editCellInfo.value.cellValue && event.keyCode == 187 && event.key == '=') {
    getAllSheetsData()
  }
}
// 选择函数
// const formulaVisible = ref(false)
const closeType = (item: boolean) => {
  if (item) {
  }

  isExitEdit.value = true
  setTimeout(() => {
    isExitEdit.value = false
  }, 50)
}
// 确定后将函数定义绑定到 selectCellInfo
const formulaSubmit = (item: any) => {
  if (item) {
    const { cell, position } = selectCellInfo.value
    if (position) {
      luckysheetHookJS.formulaSetCellValue({ luckysheet, item, selectCellInfo: selectCellInfo.value })
      updateSelectCellInfo(position)
    }
    // 如果是 GRANDTOTAL
    // if (['GRANDTOTAL'].includes(item.type)) {
    dynamickey.value++
    // }
  }
}
// 动态属性 确定后将定义绑定到 selectCellInfo
const dynamicSubmit = (item: any) => {
  const { cell, position } = selectCellInfo.value
  if (position) {
    let myv: any = {}
    if (cell && cell.myv) {
      myv = JSON.parse(cell.myv)
    }
    myv.dynamicSettings = item
    luckysheet.exitEditMode()
    let obj = { myv: JSON.stringify(myv) }
    if (cell && cell.ct) {
      obj.ct = cell.ct
    }
    luckysheet.setCellValue(position.r, position.c, obj)
    updateSelectCellInfo(position)
  }
}
// 单元格修改后 更新 selectCellInfo
const updateSelectCellInfo = (pos) => {
  const allSheets = luckysheet.getAllSheets()
  const findcell = allSheets[0].celldata.find((x) => x.r == pos.r && x.c == pos.c)
  if (findcell) {
    selectCellInfo.value.cell = findcell.v
  }
}

/*------------------------------------ 暴露方法和数据 start --------------------------------------------*/
const sheetAllData = ref()
const getAllSheetsData = () => {
  console.time()
  const allSheets = luckysheet.getAllSheets()
  // 筛选出合并单元格的单元格。
  allSheets[0].celldata = allSheets[0].celldata.filter((x) => {
    if (x && x.v && ((!x.v.v && x.v.myv) || (!x.v.v && !x.v.ct))) {
      if (x.v.ct && x.v.ct.s) {
        return true
      } else {
        return false
      }
    } else {
      return true
    }
  })
  sheetAllData.value = allSheets
  sheetStore.setAllSheetsData(sheetAllData.value)
  console.log(allSheets)
  console.timeEnd()
}
/*------------------------------------ 暴露方法和数据 end --------------------------------------------*/

// 监听iframe内部方法
window.addEventListener('message', (event) => {
  if (event.data.type == 'luckysheet-fx') {
    getAllSheetsData()
  }
})
// 监听键盘按键
window.addEventListener('message', (event) => {
  if (event.data.type == 'luckysheet-keydown') {
    luckysheetKeydown(event.data.event)
  }
})

provide('sheetAllData', sheetAllData)
provide('selectCellInfo', selectCellInfo)
onMounted(() => {
  init()

  bus.on('update-sheetData', () => {
    getAllSheetsData()
  })
})
onBeforeUnmount(() => {
  bus.off('update-sheetData')
})
</script>

<style lang="scss" scoped>
#sheetContainer {
  height: 100%;
  width: calc(100% - 280px);
}
.luckysheet-comp {
  position: relative;
}
.dynamic-drawer {
  width: 280px;
  height: 100%;
  overflow-y: auto;
  background: #fff;
  position: absolute;
  right: 0;
  top: 0;
}
</style>
<style lang="scss">
.luckysheet-wa-editor {
  // display: none !important;
}
// 隐藏自带的渲染中提示文案
.luckysheet-loading-mask {
  display: none !important;
}
.luckysheet-cols-menu .luckysheet-cols-menuitem.luckysheet-icon-alternateformat {
  display: none !important;
}
</style>
