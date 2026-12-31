<template>
  <div class="filter-element">
    <div class="head">
      <div class="head-m">
        <div class="item active">
          <span class="numidx" v-if="filterStep === 1">1</span>
          <i class="iconfont iconzhengque" v-if="filterStep !== 1"></i>
          <span class="label">筛选类型</span>
          <span class="line"></span>
        </div>
        <div class="item" :class="filterStep !== 1 ? 'active' : ''">
          <span class="line"></span>
          <span class="numidx" v-if="filterStep !== 3">2</span>
          <i class="iconfont iconzhengque" v-if="filterStep === 3"></i>
          <span class="label">字段配置</span>
          <span class="line"></span>
        </div>
        <div class="item" :class="filterStep === 3 ? 'active' : ''">
          <span class="line"></span>
          <span class="numidx">3</span>
          <span class="label">报表联动</span>
        </div>
      </div>
    </div>
    <div class="ele-list" v-if="filterStep === 1">
      <div class="ele-item" v-for="item in filterElesArr" :key="item.type" @click="tabClick(item)">
        <i class="iconfont" :class="item.icon"></i>
        <span>{{ item.name }}</span>
      </div>
    </div>
    <component
      :is="temps[filterType + 'Temp']"
      ref="configRef"
      v-model:filterStep="filterStep"
      :propcontent="propsitem.elementSet.content"
      @validate="validate"
    />
    <reportTemp ref="reportRef" v-model:filterStep="filterStep" @validate="validate" />
  </div>
  <div class="dialog-footer">
    <el-button class="cancel" round @click="cancel">取 消</el-button>
    <el-button class="cancel" round @click="back" v-if="filterStep === 3 && !isLinkage">上一步</el-button>
    <el-button class="cancel" round @click="backToFirst" v-if="filterStep === 2 && !isEdit">上一步</el-button>
    <el-button type="primary" round @click="next" v-if="filterStep === 2 && !isEdit">下一步</el-button>
    <el-button type="primary" round @click="save" v-if="filterStep === 3 || isEdit">保 存</el-button>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, nextTick } from 'vue'
import selectTemp from './selectTemp.vue'
import dateTemp from './dateTemp.vue'
import conditionTemp from './conditionTemp.vue'
import reportTemp from './reportTemp.vue'
import { filterElesArr } from '@/jsondatas/cnChartData'
const temps = {
  selectTemp: selectTemp,
  dateTemp: dateTemp,
  conditionTemp: conditionTemp,
}
const filterType = ref('')
const filterStep = ref(1)
const isEdit = ref(false)
const isLinkage = ref(false)
const props = defineProps<{
  propsitem?: any
}>()
const emit = defineEmits(['changeitem', 'cancel'])
const eleitem = props.propsitem
const configRef = ref(null)
const reportRef = ref(null)
const backToFirst = () => {
  filterStep.value = 1
  configRef.value.reductionFormData()
}
const next = () => {
  configRef.value.validate()
}
const back = () => {
  configRef.value.initReportRelate(reportRef.value.exportParam().reportRelate)
  filterStep.value = 2
}
const validate = (valid) => {
  if (valid) {
    if (filterStep.value === 3) {
      emit('changeitem', reportRef.value.exportParam())
      return
    }
    if (isEdit.value) {
      emit('changeitem', configRef.value.exportParam())
      return
    }
    reportRef.value.initData(configRef.value.exportParam())
    filterStep.value = 3
  }
}
const cancel = () => {
  emit('cancel')
}
const save = () => {
  isEdit.value ? configRef.value.validate() : reportRef.value.validate()
}
const tabClick = (item) => {
  if (filterType.value) {
    //configRef.value.initReportRelate([])
  }
  filterType.value = item.type
  filterStep.value = 2
}
onMounted(() => {
  filterType.value = eleitem.elementSet.content ? eleitem.elementSet.content.filterType : ''
  filterStep.value = eleitem.elementSet.content ? 2 : 1
  isEdit.value = eleitem.editType === 'edit'
  isLinkage.value = eleitem.editType === 'linkage'
  if (isLinkage.value) {
    filterStep.value = 3
    reportRef.value.initData(props.propsitem.elementSet.content)
  }
})
</script>

<style lang="scss" scoped>
.filter-element {
  height: calc(100% - 60px);
  overflow-y: auto;
}
.dialog-footer {
  margin: 10px -20px 0;
  padding: 15px 20px 0;
  @include theme_border_color($theme-border-light);
  border-right: none !important;
  border-left: none !important;
  border-bottom: none !important;
  display: flex;
  justify-content: end;
}
.head {
  height: 50px;
  display: flex;
  justify-content: center;
  h2 {
    font-size: 18px;
  }
  .head-m {
    display: flex;
    .item {
      display: flex;
      align-items: center;
      .label {
        margin: 0 5px;
        @include theme_color2($highcolor-cheng);
        &.canclick {
          cursor: pointer;
        }
      }
      &.active {
        .line,
        .numidx {
          @include high_bg1($highcolor-cheng);
        }
        .label {
          @include high_color1($highcolor-cheng);
        }
      }
      .iconzhengque {
        font-size: 22px;
        margin-left: 10px;
        @include high_color1($highcolor-cheng);
      }

      .line {
        display: inline-block;
        width: 30px;
        height: 2px;
        background: #ccc;
      }
      .numidx {
        display: inline-block;
        width: 24px;
        height: 24px;
        margin-left: 4px;
        border-radius: 24px;
        background: #ccc;
        display: flex;
        align-items: center;
        justify-content: center;
        color: #fff;
      }
    }
  }
}
.ele-list {
  width: 80%;
  margin-left: 10%;
  display: flex;
  justify-content: center;
  margin-top: 50px;
  .ele-item {
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    @include theme_color2($highcolor-cheng);
    i {
      width: 66px;
      height: 66px;
      font-size: 26px;
      @include theme_color2($highcolor-cheng);
      border: 1px solid #ccc;
      border-radius: 4px;
      margin: 10px;
      display: flex;
      justify-content: center;
      align-items: center;
      cursor: pointer;
    }
    &:hover {
      i {
        @include high_border1($highcolor-cheng);
        @include high_color1($highcolor-cheng);
      }
      span {
        @include high_color1($highcolor-cheng);
      }
    }
  }
}
</style>
