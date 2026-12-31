<template>
  <div class="preview-set" v-if="settings">
    <div class="item">
      <h3>报表外观编辑</h3>
      <ul>
        <li>
          <label>显示标题：</label>
          <el-switch v-model="settings.styleSet.showTitle" @change="changeShowTitle" />
        </li>
        <li>
          <label>是否分页：</label>
          <el-switch v-model="settings.styleSet.isPagination" @change="changeIsPagination" />
        </li>
        <li>
          <label>冻结表头：</label>
          <el-switch v-model="settings.styleSet.isFreezeHeader" @change="changeFreezeHeader" />
        </li>
        <li v-if="settings.styleSet.isFreezeHeader">
          <label> </label>
          <div class="label-r">
            <span>前</span>
            <el-select v-model="settings.styleSet.freezeValue" size="small">
              <el-option v-for="item in freezeValueList" :key="item.value" :label="item.label" :value="item.value"> </el-option>
            </el-select>
            <span>行</span>
          </div>
        </li>
      </ul>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import storeSheet from '@/stores/sheet'
const sheetStore = storeSheet()

const props = defineProps<{
  propsChartOption?: any
}>()

const chartoption = props.propsChartOption
const settings = ref()
const changeShowTitle = () => {
  let sheetsSettings = sheetStore.sheetsSettings
  sheetsSettings.settings = settings.value
  sheetStore.setSheetsSettings(sheetsSettings)
}
const changeIsPagination = () => {}
const changeFreezeHeader = () => {
  if (!settings.value.styleSet.isFreezeHeader) {
    settings.value.styleSet.freezeValue = ''
  } else {
    settings.value.styleSet.freezeValue = 1
  }
}

const freezeValueList = Array.from({ length: 10 }, (_, index) => {
  return {
    label: index + 1,
    value: index + 1,
  }
})

onMounted(() => {
  const stroeSettings = sheetStore.sheetsSettings.settings
  settings.value = stroeSettings.styleSet
    ? stroeSettings
    : {
        styleSet: {
          showTitle: true,
          isPagination: true,
          isFreezeHeader: true,
          freezeValue: 1,
        },
      }
})
</script>

<style lang="scss" scoped>
.preview-set {
  padding-left: 15px;
  padding-top: 10px;
  h3 {
    line-height: 40px;
    font-size: 14px;
  }
  ul {
    li {
      display: flex;
      align-items: center;
      justify-content: left;
      > label {
        flex-shrink: 0;
        display: inline-block;
        width: 70px;
        height: 22px;
      }
    }
    .el-switch {
      margin-left: 5px;
    }
    .label-r {
      display: flex;
      align-items: center;
      justify-content: left;
      margin-left: 5px;
      margin-top: 5px;
      .el-input {
        margin: 0 10px;
      }
      .el-select {
        width: 55px;
        margin: 0 5px;
      }
      .el-input-number {
        width: 90px;
        margin: 0 5px;
      }
    }
  }
}
</style>
