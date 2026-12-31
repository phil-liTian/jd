<template>
  <div class="customnode">
    <i class="iconfont" :class="nodeitem.icon" @mousedown="mousedown" @mouseup="mouseup" @mousemove="mousemove" />
    <!-- <span :class="nodeitem.type" @click.stop="labelclick">{{ nodeitem.label }}</span> -->
    <span v-if="!editnodename" :class="nodeitem.type" @dblclick.stop="labeldbclick">{{ nodeitem.label }}</span>
    <el-input v-if="editnodename" ref="dbnameref" v-model="nodename" size="small" @blur="blur" />
  </div>
</template>

<script lang="ts" setup>
import { ref, nextTick } from 'vue'

const props = defineProps<{
  nodeData: {}
}>()
const emit = defineEmits(['nodeClick', 'labelclick'])

let nodeitem = ref()
nodeitem.value = props.nodeData.item

let ismousedown = ref(false)
let ismousemove = ref(false)
const mousedown = () => {
  ismousedown.value = true
}
const mouseup = () => {
  if (ismousemove.value) {
  } else {
    emit('nodeClick')
  }
  ismousedown.value = false
}
const mousemove = () => {
  if (ismousedown.value) {
    ismousemove.value = true
  } else {
    ismousemove.value = false
  }
}

let nodename = ref('')
let dbnameref = ref(null)
let editnodename = ref(false)
// 点击label 如果节点不移动且是 数据源节点 触发
const labeldbclick = () => {
  editnodename.value = true
  nodename.value = nodeitem.value.label
  nextTick(() => {
    dbnameref.value.focus()
  })
  // const nodetype = nodeitem.value?.type ?? ''
  // if (nodetype && nodetype === 'datasource' && !ismousemove.value) {
  //   emit('labelclick')
  // }
}
const blur = () => {
  editnodename.value = false
  nodeitem.value.label = nodename.value
}
</script>
<style lang="scss" scoped>
.customnode {
  width: 100%;
  height: 100%;
  text-align: center;
  i {
    width: 44px;
    height: 36px;
    line-height: 36px;
    display: inline-block;
    font-size: 20px;
    background: #fff;
    border: 1px solid #dfe3e8;
    &:active {
      border: 1px solid #5f99ff;
    }
  }
  > span {
    display: block;
    width: 150px;
    margin-left: -53px;
    color: #999;
    font-size: 12px;
    margin-top: 2px;
    word-break: keep-all;
    &:hover {
      cursor: text;
    }
    // &.datasource {
    //   cursor: pointer;
    //   &:hover {
    //     color: #5F99FF;
    //   }
    // }
  }
  .el-input {
    width: 100px;
    margin-left: -25px;
    text-align: center;
  }
}
</style>
