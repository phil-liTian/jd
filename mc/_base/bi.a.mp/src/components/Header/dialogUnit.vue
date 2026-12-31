<template>
  <el-dropdown-item @click.native="dialogUnit = true">
    <a>计数单位</a>
  </el-dropdown-item>
  <el-dialog class="dialogUnit" v-model="dialogUnit" title="计数单位" width="600px" :close-on-click-modal="false" :append-to-body="true">
    <div class="dialog-body">
      <div class="dialogitem">
        <label>计数单位选择：</label>
        <div class="dialogitem-r">
          <el-radio v-model="radioUnit" value="chinese">中国标准（万、亿）</el-radio>
          <el-radio v-model="radioUnit" value="international">国际标准（K、M，其中K表示千，M表示百万）</el-radio>
          <el-radio v-model="radioUnit" value="none">不显示计数单位</el-radio>
        </div>
      </div>
    </div>
    <div class="dialog-footer">
      <el-button class="cancel" @click="dialogUnit = false">取 消</el-button>
      <el-button type="primary" @click="setUnit">确 定</el-button>
    </div>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { getHomeInfo, putAxisunit } from '@/api/baseapi'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()

const dialogUnit = ref(false)
const radioUnit = ref('chinese')

const setUnit = async () => {
  globalStore.setPageunit(radioUnit.value)
  let param = {
    axisUnit: radioUnit.value,
  }
  await putAxisunit(param)
  getHomeInfos()
  dialogUnit.value = false
}
const getHomeInfos = async () => {
  const info = await getHomeInfo()
  globalStore.setBasicInfo(info.data)
}
</script>

<style lang="scss">
.el-dialog.dialogUnit {
  .dialog-body {
    .dialogitem {
      text-align: left;
      margin-bottom: 20px;
      padding-left: 50px;
      line-height: 32px;
      display: flex;
      > label {
        flex-shrink: 0;
        width: 100px;
        text-align: right;
      }
      .dialogitem-r {
        margin-left: 10px;
        display: flex;
        flex-wrap: wrap;
        .el-radio {
          line-height: 32px;
          flex: 0 0 33%;
          margin-right: 0;
        }
      }
      .el-radio {
        line-height: 32px;
      }
    }
  }
}
</style>
