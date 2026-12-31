<template>
  <div class="tool">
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

  <el-dialog v-model="context.dialogVisible" title="微信图文素材 新增" width="1200px">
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
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Search, Plus, Edit, Delete, Refresh } from '@element-plus/icons-vue'
import Pagination from '@/components/pagination/index.vue' // Secondary package based on el-pagination
import { getList, create, del } from '@/api/weixin/articleTemplate'
import Item from './item.vue'
import EditOne from './edit.vue'

const props = defineProps(['ismask', 'isview'])
const route = useRoute()
const router = useRouter()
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
  let res: any = await getList(mallId, searchData.value.pageIndex, searchData.value.pageSize)
  pager.value = res?.data || []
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
    if (editOneForm.articleList.some((t: any) => t.sysData && t.sysData.type == 1 && !t.sysData.listType)) {
      ElMessage.error('保存失败，请选择类别及相关信息')
      return
    }
    fillMpsysData(editOneForm)
    const res: any = await create(editOneForm)
    if (res.bizCode != 1) {
      ElMessage.error('保存失败，详情：' + res.msg)
      return
    }
    ElMessage.success('保存成功')
    context.value.dialogVisible = false
    onSearch()
  } catch (err) {
    ElMessage.error('保存异常，详情：' + err)
  } finally {
    loading.close()
  }
}

const listType2ToActivityTypeMap: any = {
  ActivityList: { activityType: 1, cmsType: 'list' },
  ActivityCategory: { activityType: 1, cmsType: 'list' },
  ActivityDetail: { activityType: 1, cmsType: 'detail' },
  PromotionList: { activityType: 2, cmsType: 'list' },
  PromotionCategory: { activityType: 2, cmsType: 'list' },
  PromotionDetail: { activityType: 2, cmsType: 'detail' },
  MallGrouponList: { activityType: 3, cmsType: 'list' },
  MallGrouponCategory: { activityType: 3, cmsType: 'list' },
  MallGrouponDetail: { activityType: 3, cmsType: 'detail' },
  ShopList: { activityType: 7, cmsType: 'list' },
  ShopDetail: { activityType: 7, cmsType: 'detail' },
}

const fillMpsysData = (editOneForm: any) => {
  editOneForm.articleList.forEach((article: any) => {
    if (article.sysData) {
      article.targetPageType = article.sysData.type
      if (article.targetPageType == 1 && article.sysData.listType && article.sysData.listType2 && article.sysData.listType2.includes('Detail')) {
        article.targetPageType = 2
      }
      // article.type = article.sysData.type == 1 ? article.sysData.type : article.sysData.sysyFunc
      if (article.sysData.type == 1) {
        const activityTypeObj = listType2ToActivityTypeMap[article.sysData.listType2]
        article.type = activityTypeObj.activityType
      } else {
        article.type = article.sysData.sysyFunc
      }
      article.categoryId == article.sysData.listType4
      article.subCategoryId == article.sysData.listType5
      article.refId = article.sysData.listType3Val?.ID
      article.link = article.sysData.link
      if (article.targetPageType == 3) {
        article.url = article.link
      }
    }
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
