<template>
  <div class="tool" v-if="!props.isview">
    <el-button type="primary" plain :icon="Plus" @click="onNew">新增</el-button>
  </div>
  <template v-if="!pager.listLoading">
    <template v-for="item in pager.data">
      <Item :ismask="props.ismask" :isview="props.isview" :item="item" :selectedItem="selectedItem" @selectItem="selectItem" @refreshFromSub="onSearch" />
    </template>
  </template>
  <div class="mg-pagination-box">
    <pagination
      v-show="pager.totalCount > 0"
      :total="pager.totalCount"
      :page.sync="pager.pageIndex"
      :limit.sync="pager.pageSize"
      @pagination="paginationFunc"
    />
  </div>

  <el-dialog v-model="context.dialogVisible" title="微信图片素材 新增" width="30%">
    <template v-if="context.dialogVisible">
      <EditOne ref="editOneRef" />
    </template>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="info" @click="context.dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="onSave">保存</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import type, { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Search, Plus } from '@element-plus/icons-vue'
import Pagination from '@/components/pagination/index.vue' // Secondary package based on el-pagination
import { getList, create, del } from '@/api/weixin/material'
import Item from './item.vue'
import EditOne from './edit.vue'

const props = defineProps(['ismask', 'isview'])
const route = useRoute()
const mallId = route.query.mallID
const searchData: any = ref({ mallId: mallId })
const pager: any = ref({ totalCount: 0, pageIndex: 1, pageSize: 10 })
const context = ref({
  dialogVisible: false,
})

const onSearch = async () => {
  pager.value.listLoading = true
  const loading = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
  searchData.value.pageIndex = pager.value.pageIndex
  searchData.value.pageSize = pager.value.pageSize
  let result: any = await getList(mallId, searchData.value.pageIndex, searchData.value.pageSize)
  pager.value = result?.data || []
  pager.value.listLoading = false
  loading.close()
}

const paginationFunc = (e: any) => {
  pager.value.pageIndex = e.page
  pager.value.pageSize = e.limit
  onSearch()
}

const onNew = () => {
  context.value.dialogVisible = true
}

const editOneRef: any = ref({})
const onSave = async () => {
  const loading = ElLoading.service({ fullscreen: true })
  try {
    let editOneForm = editOneRef.value.getNewForm()
    const res: any = await create(editOneForm)
    if (res.bizCode != 1) {
      ElMessage.error('保存失败，详情：' + res.msg)
      return
    }
    ElMessage.success('保存成功')
    context.value.dialogVisible = false
    onSearch()
  } catch (err) {
    ElMessage.error('保存失败，详情：' + err)
  } finally {
    loading.close()
  }
}

const onDel = async (index: number, row: any, toStatus: any) => {
  ElMessageBox.confirm('确定删除该记录吗？', '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  })
    .then(() => {
      doDel(row)
    })
    .catch(() => {})
}
const doDel = async (row: any) => {
  del(mallId, row.id)
    .then((res: any) => {
      if (res.bizCode == 1) {
        ElMessage.success('删除成功')
      } else {
        ElMessage.error('删除失败，详情：' + res.msg)
      }
    })
    .catch((err) => {
      ElMessage.error('删除失败，详情：' + err)
    })
    .finally(() => {
      onSearch()
    })
}

const selectedItem = ref(null)
const selectItem = (item: any) => {
  selectedItem.value = item
}
const getSelectedItem = () => {
  return selectedItem.value
}
defineExpose({ getSelectedItem })
onMounted(() => {
  onSearch()
})
</script>

<style scoped>
.title {
  text-align: left;
  margin-bottom: 10px;
  font-size: larger;
  font-weight: bold;
}

.tool {
  text-align: left;
  margin-bottom: 10px;
}
</style>
