<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-tabs v-model="type" @tab-click="handleClick">
          <el-tab-pane :label="item.label" :name="item.name" v-for="(item, index) in list" :key="index"></el-tab-pane>
        </el-tabs>
        <component :is="renderDynamicComponent" :type="type" :key="type" />
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { useRouter, useRoute } from 'vue-router'
import type { TabsPaneContext } from 'element-plus'
import { ElMessage } from 'element-plus'
import { ref, reactive, onMounted, getCurrentInstance, shallowRef, Ref } from 'vue'
import posterList from './components/list/posterList.vue'
import otherList from './components/list/otherList.vue'

const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || 0)
const list = reactive([
  {
    name: 1,
    label: '图片',
    component: posterList,
  },
  {
    name: 2,
    label: '文字',
    component: otherList,
  },
  {
    name: 3,
    label: '语音',
    component: otherList,
  },
  {
    name: 4,
    label: '视频',
    component: otherList,
  },
  {
    name: 5,
    label: '文件',
    component: otherList,
  },
])

let type = ref(1)

// 渲染的动态组件
const renderDynamicComponent = shallowRef(posterList) as Ref<any>

const handleClick = (tab: TabsPaneContext, event: Event) => {
  type.value = tab.props.name as number
  renderDynamicComponent.value = list.find((item) => {
    return item.name === type.value
  })?.component
}

onMounted(() => {})
</script>

<style lang="scss" scoped></style>
