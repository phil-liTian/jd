<template>
  <div style="height: 100%">
    <iframe :id="iframeId" height="100%" width="100%" src="/a/bi/luckysheet.html" style="border: 0; margin: 0; padding: 0"></iframe>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, nextTick } from 'vue'

const props = defineProps<{
  opts?: any
  onCreated?: any
}>()
const emit = defineEmits(['emitSheetData'])

const iframeId = `iframe${Math.random().toString().substring(2)}`
let luckysheet = null

const init = async () => {
  await nextTick()
  const frame: any = document.querySelector(`#${iframeId}`)
  frame.onload = () => {
    luckysheet = frame.contentWindow.luckysheet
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
      lang: 'zh',
      forceCalculation: true,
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
    luckysheet.create(_options)
    props.onCreated(luckysheet)
    setTimeout(() => {
      luckysheet.setRangeShow('A1', { show: false })
    }, 50)

    let times = 0
    function checkAndEmitSheetData() {
      times++
      let allSheets = luckysheet.getAllSheets()
      const findUndefined = allSheets[0].celldata.find((x) => x.v && x.v.myv && x.v.f && !x.v.v && x.v.v !== 0)
      if (findUndefined && times < 20) {
        setTimeout(() => {
          checkAndEmitSheetData()
        }, 300)
      } else {
        times = 0
        emit('emitSheetData', allSheets)
      }
    }

    setTimeout(() => {
      checkAndEmitSheetData()
    }, 300)
  }
}
onMounted(() => {
  init()
})
</script>

<style lang="scss">
// 隐藏自带的渲染中提示文案
.luckysheet-loading-mask {
  display: none !important;
}
</style>
