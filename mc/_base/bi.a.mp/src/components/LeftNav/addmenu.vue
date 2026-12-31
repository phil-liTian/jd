<template>
  <el-popover placement="right-end" title="" trigger="click" :hide-after="0">
    <div class="thmemRightMenu">
      <div class="item" v-if="commonJs._point('BI报表_文件夹_新建')" @click="openAdd('file')">
        <el-icon><CirclePlusFilled /></el-icon><span>添加文件夹</span>
      </div>
      <div class="item" v-if="commonJs._point('BI报表_仪盘表_新建') || commonJs._point('DS_F0007')" @click="openAdd('dashboard')">
        <el-icon><CirclePlusFilled /></el-icon><span>添加页面</span>
      </div>
    </div>
    <template #reference><span class="el-dropdown-link">+添加</span> </template>
  </el-popover>

  <editFileDialog v-if="isShowDialog" :propsFileInfo="fileInfo" @changeMenu="changeMenu" @close="isShowDialog = false" />
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import bus from '@/plugin/bus'
import commonJs from '@/script/common'
import editFileDialog from './editFileDialog.vue'

const props = defineProps<{
  propsEditInfo?: any
}>()

const isAdd = ref(false)
const isShowDialog = ref(false)
const dialogfile = ref(false)
const fileInfo = ref({})
const isFileType = ref(false)

const openAdd = (command: any) => {
  isShowDialog.value = true
  isAdd.value = true
  dialogfile.value = true
  if (command == 'file') {
    fileInfo.value.isFile = true
  } else {
    fileInfo.value.isFile = false
  }
}
const changeMenu = () => {
  bus.emit('update-menu')
}
</script>

<style lang="scss" scoped>
.el-dropdown-link {
  display: block;
  border-radius: 22px;
  @include high_color1($highcolor-cheng);
  @include high_border1($highcolor-cheng);
  width: 100px;
  height: 32px;
  line-height: 32px;
  cursor: pointer;
}
.thmemRightMenu {
  .item {
    line-height: 36px;
    font-size: 14px;
    padding: 0 15px;
    cursor: pointer;
    @include theme_color2($highcolor-cheng);
    display: flex;
    align-items: center;
    &:hover,
    &:focus {
      background: none !important;
      @include high_color1($highcolor-cheng);
    }

    i {
      margin-right: 5px;
    }
  }
}
</style>
