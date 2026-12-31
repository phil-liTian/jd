<template>
  <div class="timeList">
    <ul class="dis_flex">
      <li
        v-for="item in datejson.relativeListData"
        @click="changekList(item)"
        :class="{ current: currentidx == item.value && currentidx !== 11, customli: item.value === 11 }"
        :key="item.value"
      >
        <div class="passTime" v-if="item.value == 9">
          {{ item.label }}
          <el-input size="small" v-model.number="passVal" @change="passValChange"></el-input>
          <el-select class="select-input-unpadding" v-model="timeunit" :teleported="false" size="small" placeholder="请选择" @change="passUnitChange">
            <el-option v-for="m in datejson.timeunits" :key="m.value" :label="m.label" :value="m.value"></el-option>
          </el-select>
        </div>
        <div class="relativePass" v-else-if="item.value == 11">
          <label v-if="currentidx != 11">{{ item.label }}</label>
          <template v-if="currentidx == '11'">
            <!-- 第一种 -->
            <pastDayToLast
              :ref="(el: any) => setRef(el, 'FromPastDayToLast')"
              class="passcustom"
              :class="{ customcurrent: customType === 'FromPastDayToLast' }"
              :currenttime="currenttime"
              @click.stop.native="checkCustom('FromPastDayToLast')"
            />
            <!-- 第二种 -->
            <pastToPast
              :ref="(el: any) => setRef(el, 'FromPastToPast')"
              class="passcustom"
              :class="{ customcurrent: customType === 'FromPastToPast' }"
              :currenttime="currenttime"
              @click.stop.native="checkCustom('FromPastToPast')"
            />
            <!-- 第三种 -->
            <lastToThis
              :ref="(el: any) => setRef(el, 'FromLastToThis')"
              class="passcustom"
              :class="{ customcurrent: customType === 'FromLastToThis' }"
              :currenttime="currenttime"
              @click.stop.native="checkCustom('FromLastToThis')"
            />
          </template>
        </div>
        <div v-else>{{ item.label }}</div>
      </li>
    </ul>
    <div class="foot-btns" v-show="currentidx == 9 || currentidx == 11">
      <el-button @click="cancel">取消</el-button>
      <el-button type="primary" @click="submitTime">确定</el-button>
    </div>
  </div>
</template>
<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount, inject } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import pastDayToLast from './relative/pastDayToLast.vue'
import pastToPast from './relative/pastToPast.vue'
import lastToThis from './relative/lastToThis.vue'

import datejson from './datejson'
import datejs from './datetimejs.js'
const dayjs = inject('dayjs')

// 相对自定义  初始化每一项的数据 点进来 默认选中第一项 更新 currenttime
// 切换自定义 更新 currenttime 自定义修改触发emit 更新 currenttime
// 回显

const props = defineProps<{
  currenttime?: any
  maxInterval?: any
}>()
const emit = defineEmits(['changeitem', 'timecancel', 'timesubmit'])
const currenttime = computed(() => props.currenttime)
const currentidx = ref()
const timeunit = ref('Day')
const passVal = ref(1)
const passCustom = ref('Year')
const customType = ref('FromPastDayToLast')

const init = () => {
  if (!currenttime.value.relative) {
    currenttime.value.relative = {
      unit: 'Day',
      defines: [
        {
          unitValue: '-14',
        },
      ],
    }
    passVal.value = 14
  }
  const getobj = datejs.getCurrentidx({ passVal: passVal.value, passCustom: passCustom.value, timeunit: timeunit.value, timeRange: currenttime.value })
  currentidx.value = getobj.curidx
  passVal.value = getobj.passVal
  timeunit.value = getobj.timeunit
  if (currentidx.value == '11') {
    const relative = currenttime.value.relative
    if (!relative.mode && relative.defines.length == 2) {
      relative.mode = 'FromLastToThis'
    }
    if (relative.mode) {
      customType.value = relative.mode
    }
  }
}
const changekList = (item) => {
  currentidx.value = item.value
  setTimeout(() => {
    datejs.checkList({
      emit,
      refs,
      dayjs,
      currenttime: currenttime.value,
      passVal: passVal.value,
      timeunit: timeunit.value,
      item,
    })
  }, 10)
}

// 过去自定义
// 组件 refs
const refs: any = reactive({
  FromPastDayToLast: ref(null),
  FromPastToPast: ref(null),
  FromLastToThis: ref(null),
})
const setRef = (el: any, type: string) => {
  if (el) {
    refs[type] = el
  }
}
const checkCustom = (type) => {
  customType.value = type
  refs[type].exportcurrenttime()
}
const passValChange = () => {
  datejs.getPassData({ dayjs, currenttime: currenttime.value, passVal: passVal.value, timeunit: timeunit.value })
}
const passUnitChange = () => {
  currentidx.value = 9
  datejs.getPassData({ dayjs, currenttime: currenttime.value, passVal: passVal.value, timeunit: timeunit.value })
}

const cancel = () => {
  emit('timecancel')
}
const submitTime = () => {
  emit('timesubmit')
}

onMounted(() => {
  if (currenttime.value) {
    init()
  }
})
</script>

<style lang="scss">
.timeList {
  ul {
    li {
      &.customli {
        height: auto !important;
        background: none !important;
      }
      .relativePass {
        > label {
          display: block;
          width: 100%;
          height: 100%;
          background: rgba(58, 160, 255, 0.05);
        }
        .passcustom {
          margin-bottom: 10px;
          background: rgba(58, 160, 255, 0.05);
          height: 34px !important;
          line-height: 34px !important;
          &.customcurrent {
            @include high_bg1($highcolor-cheng);
            > span,
            .passcustom-item > span {
              color: #fff;
            }
          }
          .passcustom-item {
            display: flex;
            align-items: center;
            justify-content: center;
            height: 34px !important;
            line-height: 34px !important;
          }
          > span {
            color: #333;
          }
          > .el-select {
            width: 75px;
            margin: 0 3px;
          }
          > .el-input {
            width: 75px;
            margin: 0 3px;
          }
          > .el-date-editor {
            width: 130px;
          }
        }
      }
    }
  }
}
</style>
