<template>
  <el-dropdown-item @click.native="dialogVisible = true">
    <a>页面水印</a>
  </el-dropdown-item>
  <el-dialog class="dialog-Watermark" v-model="dialogVisible" title="页面水印" width="600px" :close-on-click-modal="false" :append-to-body="true">
    <div class="dialog-body">
      <div class="dialogitem dis_flex">
        <label>页面水印：</label>
        <div class="dialogitem-r dis_flex">
          <el-radio v-model="disableWatermark" :value="false">显示</el-radio>
          <el-radio v-model="disableWatermark" :value="true">不显示</el-radio>
        </div>
      </div>
      <div class="dialogitem dis_flex" v-if="!disableWatermark">
        <label>透明度：</label>
        <div class="dialogitem-r dis_flex">
          <el-slider v-model="watermarkOpacity" size="small" :min="10" :max="30" :show-tooltip="true" :format-tooltip="formatTooltip" />
        </div>
      </div>
    </div>
    <div class="dialog-footer">
      <el-button class="cancel" @click="dialogVisible = false">取 消</el-button>
      <el-button type="primary" @click="setwatermark">确 定</el-button>
    </div>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { getHomeInfo, putWatermark } from '@/api/baseapi'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const basicInfo = computed(() => globalStore.basicInfo)

const dialogVisible = ref(false)
const disableWatermark = ref(true)
const watermarkOpacity = ref(12)

const formatTooltip = (num: number) => {
  return num + '%'
}
const setwatermark = async () => {
  const param = {
    disableWatermark: disableWatermark.value,
    opacity: watermarkOpacity.value,
  }
  await putWatermark(param)
  getHomeInfos()
  dialogVisible.value = false
}
const getHomeInfos = async () => {
  const info = await getHomeInfo()
  globalStore.setBasicInfo(info.data)
  disableWatermark.value = info.project.disableWatermark
}

onMounted(() => {
  disableWatermark.value = basicInfo.value.project.disableWatermark
})
</script>

<style lang="scss">
.el-dialog.dialog-Watermark {
  .dialog-body {
    .dialogitem {
      text-align: left;
      margin-bottom: 10px;
      padding-left: 50px;
      line-height: 32px;
      display: flex;
      > label {
        flex-shrink: 0;
        width: 100px;
        text-align: right;
      }
      .dialogitem-r {
        width: 200px;
        margin-left: 10px;
        display: flex;
        flex-wrap: wrap;
        .el-radio {
          line-height: 32px;
          flex: 0 0 33%;
        }
        .el-slider {
          .el-slider__button-wrapper {
            .el-slider__button {
              width: 16px;
              height: 16px;
            }
          }
        }
      }
      .el-radio {
        line-height: 32px;
      }
    }
  }
}
</style>
