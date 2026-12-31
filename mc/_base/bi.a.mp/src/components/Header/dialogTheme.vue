<template>
  <el-dropdown-item @click.native="setdialogTheme">
    <a>皮肤管理</a>
  </el-dropdown-item>
  <el-dialog class="dialogTheme" v-model="dialogTheme" title="皮肤管理" width="600px" :close-on-click-modal="false" :append-to-body="true">
    <div class="dialog-body">
      <div class="dialogitem">
        <label>主题皮肤：</label>
        <el-radio v-model="radioTheme" label="0">浅色主题</el-radio>
        <el-radio v-model="radioTheme" label="1">暗色主题</el-radio>
      </div>
      <div class="dialogitem">
        <label>高亮主色：</label>
        <div class="dialogitem-r dialogitem-r_mrb10">
          <el-radio v-model="radioMainColor" value="0">沉稳蓝</el-radio>
          <el-radio v-model="radioMainColor" value="1">活力橙</el-radio>
          <el-radio v-model="radioMainColor" value="2">明亮青</el-radio>
          <el-radio v-model="radioMainColor" value="3">浪漫红</el-radio>
          <el-radio v-model="radioMainColor" value="4">梦幻紫</el-radio>
        </div>
      </div>
      <div class="dialogitem">
        <label>同环比颜色：</label>
        <el-radio v-model="contrastColor" value="0">上升绿下降红</el-radio>
        <el-radio v-model="contrastColor" value="1">上升红下降绿</el-radio>
      </div>
    </div>
    <div class="dialog-footer">
      <el-button class="cancel" @click="dialogTheme = false">取 消</el-button>
      <el-button type="primary" @click="setTheme">确 定</el-button>
    </div>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { Search } from '@element-plus/icons-vue'
import BI_config from '@/utils/config'
import { getHomeInfo, putTheme } from '@/api/baseapi'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const basicInfo = computed(() => globalStore.basicInfo)

// 一键搜索
const dialogTheme = ref(false)
const radioTheme = ref('0')
const radioMainColor = ref('0')
const contrastColor = ref('0')

const setdialogTheme = () => {
  dialogTheme.value = true
}
const setTheme = async () => {
  let param = {
    theme: radioTheme.value,
    mainColor: radioMainColor.value,
    contrastTrendColor: contrastColor.value,
  }
  await putTheme(param)
  await getHomeInfos()
  dialogTheme.value = false
}

const getHomeInfos = async () => {
  const info = await getHomeInfo()
  globalStore.setBasicInfo(info.data)
  setMainColor()
}
const setMainColor = () => {
  let themeColor = basicInfo.value.project.theme > 0 ? 'dark' : 'light'
  let mainColor = 'lan'
  switch (basicInfo.value.project.mainColor) {
    case 0:
      mainColor = 'lan'
      break
    case 1:
      mainColor = 'cheng'
      break
    case 2:
      mainColor = 'qing'
      break
    case 3:
      mainColor = 'hong'
      break
    case 4:
      mainColor = 'zi'
      break
  }
  document.querySelector(`${!window.__MICRO_APP_ENVIRONMENT__ ? 'html' : 'micro-app-body'}`).setAttribute('data-theme', themeColor)
  document.querySelector(`${!window.__MICRO_APP_ENVIRONMENT__ ? 'html' : 'micro-app-body'}`).setAttribute('data-high', mainColor)
}
onMounted(() => {
  radioTheme.value = basicInfo.value?.project?.theme.toString()
  radioMainColor.value = basicInfo.value?.project?.mainColor.toString()
  contrastColor.value = (basicInfo.value?.project?.contrastTrendColor || 0).toString()
})
</script>

<style lang="scss">
.el-dialog.dialogTheme {
  .dialog-body {
    .dialogitem {
      text-align: left;
      margin-bottom: 20px;
      padding-left: 50px;
      line-height: 32px;
      display: flex;
      > label {
        width: 100px;
        text-align: right;
      }
      .dialogitem-r {
        display: flex;
        flex-wrap: wrap;
        .el-radio {
          line-height: 32px;
          flex: 0 0 33%;
          margin-right: 0;
        }
      }
      .dialogitem-r_mrb10 {
        .el-radio {
          margin-bottom: 10px;
        }
      }
      .el-radio {
        line-height: 32px;
      }
    }
  }
}
</style>
