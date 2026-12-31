<template>
  <!-- 页面元素 -->
  <!-- 筛选器/文本 -->
  <el-drawer
    v-model="drawer"
    :title="propsitem.id ? (propsitem.editType === 'linkage' ? '联动' : '编辑') + propsitem.name : '新建' + propsitem.name"
    :append-to-body="true"
    @close="close"
    size="500"
  >
    <component :is="temps[propsitem.type + 'Temp']" :propsitem="propsitem" @changeitem="changeitem" @cancel="cancel" />
  </el-drawer>
</template>

<!-- 新建页面元素 即新建个卡片， 然后将卡片添加到 dashboard，并渲染 -->

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import textTemp from './temps/text/textTemp.vue'
import filterTemp from './temps/filter/filterTemp.vue'
import { postBookmark, putBookmark } from '@/api/biapi'
const router = useRouter()
const route = useRoute()
const dashboardID = route.query.dashboardID

const temps = {
  textTemp: textTemp,
  filterTemp: filterTemp,
}

const props = defineProps<{
  propsitem: any
}>()
const emit = defineEmits(['close', 'addbookmark', 'updatebookmark'])
const eleitem = props.propsitem

const drawer = ref(false)
drawer.value = true

const cancel = () => {
  emit('close')
}

/**
 *
 * elementSet:{
 *  content:'',
 *  location: 'Dashboard' / 'FilterBar', 没有字段默认'Dashboard'
 * }
 *
 */
const changeitem = (item) => {
  const definition = {
    parameter: {},
    settings: {
      elementSet: JSON.stringify({ content: item, location: item.location }),
    },
  }
  let param = {
    nameCN: '',
    category: eleitem.type,
    definition,
    dashboardIDs: [dashboardID],
  }
  if (eleitem.id) {
    param.id = eleitem.id
    putBookmark(param).then((v) => {
      ElMessage.success('更新成功')
      emit('close')
      emit('updatebookmark', param)
    })
  } else {
    postBookmark(param).then((v) => {
      ElMessage.success('新增成功')
      emit('close')
      emit('addbookmark')
    })
  }
}
const close = () => {
  emit('close')
}
onMounted(() => {})
</script>

<style lang="scss" scoped></style>
