<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ $route.meta.title }}
        </h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="120px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="通知人姓名">
                  <el-input v-model="searchData.NoticeUserName" placeholder="通知人姓名" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select style="width: 100%" v-model="searchData.Status" clearable placeholder="请选择">
                    <el-option :value="0" :label="'冻结'"></el-option>
                    <el-option :value="1" :label="'正常'"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="default" :icon="Search" round @click="searchFuc">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button :icon="Plus" plain @click="edit(0)" type="primary">新增通知</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="NoticeUserName" label="通知人姓名"></el-table-column>
            <el-table-column prop="NoticeUserEmail" label="邮箱"></el-table-column>
            <el-table-column prop="NoticeMalls" label="商场名单">
              <template v-slot="{ row }"
                ><el-link type="primary" v-if="row.NoticeMalls && row.NoticeMalls.length > 0" @click="showNoticeMall(row.NoticeMalls)"
                  >查看({{ row.NoticeMalls.length }})</el-link
                ></template
              >
            </el-table-column>
            <el-table-column prop="CreateTime" label="创建人/创建时间" width="280">
              <template v-slot="{ row }">{{ row.Creator }}<br />{{ row.CreateTime }}</template>
            </el-table-column>
            <el-table-column prop="CreateTime" label="更新人/更新时间" width="280">
              <template v-slot="{ row }">{{ row.Updater }}<br />{{ row.UpdateTime }} </template>
            </el-table-column>
            <el-table-column prop="Status" label="状态" width="280">
              <template v-slot="{ row }">
                <el-button type="success" v-if="row.Status == 1" @click="updateNotice(row.Id, 0, '冻结')">{{ row.Status_Desc }}</el-button>
                <el-button type="danger" v-if="row.Status == 0" @click="updateNotice(row.Id, 1, '恢复')">{{ row.Status_Desc }}</el-button>
              </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作" fixed="right" width="100">
              <template v-slot="{ row }">
                <el-button type="text" size="small" @click="edit(row.Id)">编辑</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="table.total > 0" :total="table.total" :page="table.pageIndex" :limit="table.pageSize" @pagination="paginationFunc" />
        </div>
      </div>
    </div>
    <el-dialog v-model="noticeMallsDialog" title="商场名单" width="1200px" v-if="noticeMallsDialog">
      <el-tag
        v-for="(item, index) in noticeMalls"
        style="overflow: hidden; white-space: nowrap; text-overflow: ellipsis; width: 200px; margin-right: 10px; margin-bottom: 10px"
        >{{ item.MallName }}【{{ item.MallId }}】</el-tag
      >
    </el-dialog>
  </div>
</template>

<script lang="ts">
import Pagination from '@/components/Pagination/index.vue'
import { getList } from '@/api/project'
import { getSmsBalanceNoticePage, updateSmsBalanceNoticeStatus } from '@/api/balanceNotice'
import { getEnumDataDict, getAllMallList } from '@/api/common'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'

import { defineComponent, ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Edit, Plus } from '@element-plus/icons-vue'
import customDateTime from '@/components/customDateTimeV2/index.vue'
export default defineComponent({
  components: { Pagination, customDateTime },
  setup() {
    const store = useStore()
    const router = useRouter()

    const end = new Date()
    const start = new Date()
    start.setTime(start.getTime() - 3600 * 1000 * 24 * 30)
    end.setTime(end.getTime() + 3600 * 1000 * 24 * 1)
    let searchData: any = reactive({
      Status: 1,
      NoticeUserName: '',
    })
    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 20,
      pageData: [],
      listLoading: false,
    })
    let mallList: any = ref([])
    let tableData = ref([])
    let loading = ref(false)
    let changeRow: any = ref({})
    let incCount = ref(0)
    let enumDataDict: any = ref({})
    let selectLoading = ref(false)
    let noticeMalls: any = ref([])
    let getData = async () => {
      table.listLoading = true
      searchData.pageIndex = table.pageIndex
      searchData.pageSize = table.pageSize
      let response: any = await getSmsBalanceNoticePage(searchData)
      if (response.m == 1) {
        tableData.value = response.d.data.Data
        table.total = response.d.data.TotalCount
      }
      table.listLoading = false
    }

    let paginationFunc = async (e: any) => {
      table.pageIndex = e.page
      table.pageSize = e.limit
      await getData()
    }

    let searchFuc = async () => {
      table.pageIndex = 1
      await getData()
    }

    let getEnumDict = async () => {
      let response: any = await getEnumDataDict(reactive({ ClassName: 'SmsBalanceNoticeStatus' }))
      if (response.m == 1 && response.d && response.d.data) {
        enumDataDict.value = { ...response.d.data }
      }
    }

    let edit = (id: any) => {
      router.push(`/a/smscenter/balanceNotice/edit?id=${id}`)
    }
    let getMallList = async () => {
      let res: any = await getAllMallList()
      if (res.d) mallList.value = res.d
    }
    onMounted(async () => {
      // getSmsRecord()
      getMallList()
      getEnumDict()
      getData()
    })
    //弹框
    let noticeMallsDialog = ref(false)
    let showNoticeMall = (showNoticeMalls: any) => {
      noticeMalls.value = showNoticeMalls
      noticeMallsDialog.value = true
      console.log(noticeMalls, 'noticeMalls')
    }
    let updateNotice = (id: Number, status: any, statusName: String) => {
      ElMessageBox.confirm(`确定${statusName}吗？`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          let response: any = await updateSmsBalanceNoticeStatus({ Id: id, Status: status })
          if (response.m == 1) {
            if (response.d.bizCode == 1) {
              ElMessage.success('操作成功')
              searchFuc()
            } else {
              ElMessage.error(response.d.msg || '网络异常请稍后重试')
            }
          } else {
            ElMessage.error(response.m || '网络异常请稍后重试')
          }
        })
        .catch(() => {})
    }
    return {
      searchData,
      table,
      tableData,
      changeRow,
      incCount,
      enumDataDict,
      getList,
      paginationFunc,
      edit,
      searchFuc,
      Search,
      loading,
      getData,
      selectLoading,
      mallList,
      noticeMallsDialog,
      showNoticeMall,
      noticeMalls,
      updateNotice,
      Plus,
    }
  },
})
</script>
<style scoped lang="scss">
.el-custom-form-item {
  margin-bottom: 0px;
}
pre {
  width: 100%;
  display: block;
  padding: 0px 9.5px;
  font-size: 13px;
  line-height: 1.428571429;
  color: #333;
  word-break: break-all;
  word-wrap: break-word;
  background-color: #f5f5f5;
  border: 1px solid #ccc;
  max-height: 400px;
  overflow-y: auto;
}
pre code {
  background: none;
  border: 0;
  box-shadow: none;
  overflow: visible;
  padding: 0;
  font-size: inherit;
  white-space: pre-wrap;
}
</style>
