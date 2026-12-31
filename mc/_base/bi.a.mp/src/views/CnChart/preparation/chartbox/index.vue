<template>
  <div class="chartpart clearfix">
    <div ref="downpngref" class="chart-l-main">
      <div class="chart-top" v-if="(setData && setData.chartSetting.nameCN) || (chartoption && chartoption.chartSetting && chartoption.chartSetting.nameCN)">
        <div class="title-ai">
          <h3>
            <span>{{ (setData && setData.chartSetting.nameCN) || (chartoption.chartSetting && chartoption.chartSetting.nameCN) }}</span>
            <!-- <el-popover v-model:visible="titleVisible" popper-class="title-popper" placement="bottom-start" width="500" trigger="manual" @show="showpop">
              <el-form v-if="titleVisible" :model="titleForm" :rules="rules" ref="titleFormref" label-width="90px">
                <el-form-item label="中文标题" prop="nameCN">
                  <el-input v-model="titleForm.nameCN" />
                </el-form-item>
                <el-form-item label="英文标题" prop="nameEN">
                  <el-input v-model="titleForm.nameEN" />
                </el-form-item>
                <el-form-item label="备注说明" prop="content">
                  <el-input v-model="titleForm.content" type="textarea" />
                </el-form-item>
              </el-form>
              <div class="popover-btns">
                <el-button round @click="cancelTitle">取消</el-button>
                <el-button round @click="saveTitle(titleFormref)" type="primary">确定</el-button>
              </div>
              <template #reference>
                <i class="iconfont iconbianji1" @click="titleVisible = true" />
              </template>
            </el-popover> -->
          </h3>
        </div>
        <div class="timeflex dis_flex" v-if="chartTime && (analysistype == 'behavior' || category == 'behavior' || category == 'template')">
          <extDatetime
            v-if="chartTime && chartTime.length"
            :key="JSON.stringify(chartTime) + '1357'"
            :proptimeidx="0"
            :propDate="chartTime"
            @timechange="
              (item) => {
                timechange(0, item)
              }
            "
          />
          <el-select
            v-if="analysistype == 'behavior' || category == 'behavior'"
            class="set-contrast"
            v-model="contrastType"
            size="small"
            @change="contrastchange"
          >
            <el-option v-for="item in contrastoptions" :key="item.value" :label="item.label" :value="item.value"></el-option>
          </el-select>
          <el-popover popper-class="wenhao-pop" placement="bottom-start" title="" width="400" trigger="click">
            <ul>
              <li><b>环比：</b></li>
              <li>指选择时间段与上一周期时间段的数据对比。</li>
              <li>举例，“2020-10-01 至 2020-10-07” 的环比时间为</li>
              <li>2020-09-24 至 2020-09-30”；</li>
              <li><b>同比：</b></li>
              <li>指选择时间段的去年同期时间段的数据对比。</li>
              <li>举例，“2020-10-01 至 2020-10-07” 的同比时间为</li>
              <li>“2019-10-01 至 2019-10-07”；</li>
              <li class="mini">
                <b>特别说明：</b>
                <p>若分组方式中设置了“事件发生时间”的分组粒度大于用户所选时间范围，则系统自动按分组的时间粒度计算数据。</p>
                <p>举例，时间控件选择的时间为“2020-10-01 至 2020-10-07” ，分析维度中“事件发生时间”按“月”分组。则：</p>
                <p>1）基准数据为“2020-10-01 至 2020-10-31”的数据；</p>
                <p>2）环比数据为“2020-09-01 至 2020-09-30”的数据；</p>
                <p>3）同比数据为“2019-10-01 至 2019-10-31”的数据。</p>
              </li>
            </ul>
            <template #reference>
              <i class="wenhao iconfont iconwenhao4" style="color: #adb5bd; font-size: 12px"></i>
            </template>
          </el-popover>
          <extDatetime
            v-if="contrastType == 'Contrast' && chartoption.chartSetting.type != 'gauge'"
            :proptimeidx="1"
            :key="JSON.stringify(chartTime) + '2468'"
            :propDate="chartTime"
            @timechange="
              (item) => {
                timechange(1, item)
              }
            "
          />
        </div>
        <div class="chart_setting">
          <div class="chart_setting_export">
            <i class="iconfont iconshuaxin2" @click="refresh" title="刷新"></i>
          </div>
        </div>
      </div>
      <div class="chart-box" v-if="chartoption && chartoption.searchRes">
        <charttable :propsChartOption="chartoption" />
      </div>
      <div class="nodata dis_flex_center" v-if="chartoption && chartoption.searchRes && chartoption.searchRes.columns.length == 0">
        <div>
          <img src="@/assets/images/nodata-bg.png" alt />
          <span>暂无数据</span>
        </div>
      </div>
      <template v-if="!(chartoption && chartoption.searchRes)">
        <div class="empty-chart">
          <div class="nodata dis_flex_center">
            <img src="@/assets/images/emptys/echarts.jpeg" alt />
            <span>图表展示区</span>
          </div>
        </div>
      </template>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, inject } from 'vue'
import _ from 'lodash'
import bus from '@/plugin/bus.ts'
import charttable from './charttable.vue'
import extDatetime from '@/components/datetime/index.vue'
import common1Js from '@/script/common1'
const dayjs = inject('dayjs')

const props = defineProps<{
  propsChartOption?: any
  propSearchParam?: any
}>()
const emit = defineEmits(['measure-change', 'changeres', 'changeset', 'timechangeset'])
const chartoption = computed(() => props.propsChartOption)
const metaType = props.propsChartOption.metaType
const analysistype = metaType == 'event' ? 'behavior' : metaType == 'entity' ? 'attribute' : 'bookmark'
const category = ref('')
if (analysistype == 'bookmark') {
  category.value = chartoption.value.category
}
/*------------------------------------ 初始数据 start --------------------------------------------*/
const setData = ref()
const contrastType = ref('Current')
const chartTime = ref([])
const contrastoptions = [
  { value: 'Current', label: '无对比' },
  // { value: 'Contrast', label: '对比' },
  { value: 'Last', label: '同比' },
  { value: 'Circle', label: '环比' },
  { value: 'LastAndCircle', label: '同环比' },
]

const createdinit = () => {
  let param = chartoption.value.searchParam
  if (param && param.timeRanges) {
    chartTime.value = param.timeRanges
  }
  // 卡片 模板分析
  if (category.value == 'template') {
    let timeComp = param.components.find((x) => {
      return x.type == 'TimePicker'
    })
    if (timeComp) {
      chartTime.value = timeComp ? [timeComp.timeRange] : []
    }
  }
  if (param && param.contrastType) {
    contrastType.value = param.contrastType
  }
  if (!chartoption.value.searchRes) {
    setData.value = { chartSetting: { nameCN: '' } }
    return
  }
}
const init = () => {
  if (!chartTime.value.length) {
    chartTime.value = [
      {
        mode: 'Relative',
        relative: {
          unit: 'Day',
          defines: [
            {
              unitValue: '-14',
            },
          ],
        },
      },
    ]
  }
  if (analysistype == 'behavior') {
    bus.emit('timeRanges-change', chartTime.value)
  } else if (category.value == 'template' && chartTime.value.length) {
    bus.emit('timeRanges-change', chartTime.value)
  }
  initTitleForm()
}

const initTitleForm = () => {
  if (chartoption.value.chartSetting) {
    titleForm.value.nameCN = chartoption.value.chartSetting.nameCN && _.cloneDeep(chartoption.value.chartSetting.nameCN)
    titleForm.value.nameEN = chartoption.value.chartSetting.nameEN && _.cloneDeep(chartoption.value.chartSetting.nameEN)
    titleForm.value.content = chartoption.value.chartSetting.content && _.cloneDeep(chartoption.value.chartSetting.content)
  }
}
/*------------------------------------ 初始数据 end --------------------------------------------*/
/*------------------------------------ 功能 start --------------------------------------------*/
// 标题
const titleFormref = ref(null)
const titleVisible = ref(false)
const titleForm = ref({
  nameCN: '',
  nameEN: '',
  content: '',
})
const rules = {
  nameCN: [{ required: true, message: '请输入中文标题', trigger: 'red' }],
}
const showpop = () => {
  initTitleForm()
}
const cancelTitle = () => {
  titleVisible.value = false
}
const saveTitle = async (formEl) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      chartoption.value.chartSetting.nameCN = titleForm.value.nameCN && _.cloneDeep(titleForm.value.nameCN)
      chartoption.value.chartSetting.nameEN = titleForm.value.nameEN && _.cloneDeep(titleForm.value.nameEN)
      chartoption.value.chartSetting.content = titleForm.value.content && _.cloneDeep(titleForm.value.content)
      emit('timechangeset', { chartoption: chartoption.value, isTitle: true })
      titleVisible.value = false
    } else {
      console.log('error submit!', fields)
    }
  })
}

const measurechange = () => {}
const timechange = (idx, item) => {
  chartTime.value[idx] = item
  if (category.value == 'template' && chartTime.value.length) {
    bus.emit('timeRanges-change', chartTime.value)
  }
  emit('timechangeset', { chartoption: chartoption.value })
}

const contrastchange = (item) => {
  if (item == 'Contrast' && chartTime.value.length == 1) {
    const firstTime = chartTime.value[0].mode == 'Relative' ? common1Js.getshowdata(dayjs, chartTime.value[0], 'contrast') : chartTime.value[0]
    const diff_days = dayjs(firstTime.end).diff(dayjs(firstTime.start), 'days')
    const contrastData1 = dayjs(firstTime.start)
      .subtract(diff_days + 1, 'days')
      .format('YYYY-MM-DD')
    const contrastData2 = dayjs(firstTime.start).subtract(1, 'days').format('YYYY-MM-DD')
    let list = {
      start: contrastData1,
      end: contrastData2,
      mode: firstTime.mode,
    }
    chartTime.value.push(list)
  } else {
    chartTime.value = [chartTime.value[0]]
  }
  if (chartoption.value.searchParam) {
    chartoption.value.searchParam.contrastType = item
    chartoption.value.searchParam.timeRanges = chartTime.value
  } else {
    chartoption.value.searchParam = {
      contrastType: item,
      timeRanges: chartTime.value,
    }
  }
  bus.emit('timeRanges-change', chartTime.value)
  emit('timechangeset', { chartoption: chartoption.value })
}
const refresh = () => {
  emit('timechangeset', { chartoption: chartoption.value, refresh: true })
}
/*------------------------------------ 功能 start --------------------------------------------*/

onMounted(() => {
  createdinit()
  init()
})
</script>
<style lang="scss" scoped>
.chartpart {
  height: 100%;
  background: #fff;
  padding-bottom: 0;
  .chart-l-main {
    height: 100%;
    padding: 10px;
    flex: 1;
    display: flex;
    flex-direction: column;
  }
  .chart-top {
    position: relative;
    margin-bottom: 8px;
    h3 {
      font-size: 18px;
      color: #333;
    }
    :deep(.set-contrast) {
      width: 60px;
      margin-left: 5px;
      margin-right: 5px;
      border: none;
      .el-select__wrapper {
        box-shadow: none !important;
        padding: 0;
        color: #adb5bd !important;
        font-size: 12px;
        &:hover {
          .el-select__selected-item,
          .el-select__suffix i {
            @include high_color1($highcolor-cheng);
          }
        }
        .el-select__selection {
          justify-content: center;
        }
        .el-select__selected-item {
          color: #adb5bd;
          font-size: 12px;
        }
      }
    }
    .set-slot {
      :deep(.el-select) {
        width: 60px;
        border: none;
        .el-input {
          input {
            height: 20px;
            line-height: 20px;
            border: none;
          }
          .el-input__wrapper {
            box-shadow: none !important;
            padding: 0;
          }
          .el-input__inner {
            color: #adb5bd !important;
            font-size: 12px;
          }
          .el-input__suffix {
            top: 4px;
            .el-input__icon {
              width: 15px;
              height: 12px;
              line-height: 12px;
              font-size: 12px;
            }
          }
        }
      }
    }
    .timeflex {
      height: 28px;
    }
    .realtime {
      position: absolute;
      right: 80px;
      bottom: 0;
      line-height: 28px;
      .el-checkbox {
        margin-right: 6px;
      }
    }
    .chart_setting {
      position: absolute;
      right: 0;
      bottom: 0;
      display: flex;
      justify-content: flex-start;
      align-items: center;
      > div {
        margin-left: 10px;
        font-size: 12px;
      }
      .chart_setting_export {
        i {
          font-size: 14px;
          padding: 5px;
          margin-right: 5px;
          display: inline-block;
          background: #f2f6fc;
          @include high_color1($highcolor-cheng);
          cursor: pointer;
        }
      }
      .el-checkbox {
        margin-right: 6px;
      }
    }
    .exportExcel {
      position: absolute;
      right: 0;
      bottom: 0;
      i {
        font-size: 18px;
        padding: 5px;
        margin-right: 5px;
        display: inline-block;
        background: #f2f6fc;
        @include high_color1($highcolor-cheng);
        cursor: pointer;
      }
      .export-excel-wrapper {
        display: inline-block;
      }
    }
  }
  .title-ai {
    h3 {
      display: flex;
      > span {
        display: block;
        max-width: calc(100% - 90px);
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
      }
      i {
        @include high_color1($highcolor-cheng);
        cursor: pointer;
        font-size: 16px;
        margin-top: 5px;
        margin-left: 3px;
      }
    }
  }
  .empty-chart {
    flex: 1;
    text-align: center;
    .nodata {
      height: 100%;
      flex-direction: column;
      img {
        width: 60px;
        display: block;
      }
      span {
        display: inline-block;
        padding-left: 0;
        font-size: 12px;
        margin-top: 0px;
        color: #adb5bd;
      }
    }
  }
  .chart-box {
    height: calc(100% - 60px);
  }
}
</style>
