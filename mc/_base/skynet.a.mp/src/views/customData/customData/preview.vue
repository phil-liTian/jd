<template>
  <!-- 数据预览 -->
  <el-dialog custom-class="preview-dialog" v-model="previewVisible" title="数据预览" width="90%" @close="cancle">
    <div class="previewtable" v-loading="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
      <span>数据预览仅显示50条</span>
      <el-table :data="previewData" :max-height="previewMaxHeight" border style="width: 100%"
        ><el-table-column type="index" width="50" />
        <el-table-column v-for="(column, index) in previewColumns" :key="index" :prop="column.prop" :label="column.label" width="200" />
      </el-table>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="primary" round @click="cancle">关 闭</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import _ from 'lodash'
import { postViewPreview, getViewPreview } from '@/api/dataGather'

const route = useRoute()
const props = defineProps<{
  previewVisible: boolean
  viewId: any
  relation: any
}>()
const emit = defineEmits(['cancle'])

let visible = ref(false)
visible.value = props.previewVisible
let loading = ref(true)

let previewData = ref([])
let previewColumns: any = ref([])
const getdata = async () => {
  let v: any = props.viewId ? await getViewPreview(props.viewId) : await postViewPreview(props.relation)
  loading.value = false
  const columnsKeys = Object.keys(v.columns)
  previewColumns.value = columnsKeys.map((c: any) => {
    return {
      prop: c,
      label: v.columns[c],
    }
  })
  previewData.value = v.rows
}
getdata()

const cancle = () => {
  emit('cancle')
}

let previewMaxHeight = ref(0)
const getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  previewMaxHeight.value = height - 300
}
getMaxHeight()
window.onresize = function () {
  getMaxHeight()
}
</script>
