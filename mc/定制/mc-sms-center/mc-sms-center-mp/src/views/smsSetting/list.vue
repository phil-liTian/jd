<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="120px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="商场" prop="categoryId">
                  <el-select
                  style="width: 100%"
                    v-model="searchData.MallId"
                    filterable
                    remote
                    reserve-keyword
                    clearable
                    default-first-option
                    placeholder="请输入关键词"
                    :loading="selectLoading"
                  >
                    <el-option v-for="item in mallList" :key="item.MallID" :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="发送类型">
                  <el-select style="width: 100%" v-model="searchData.SmsSendType" clearable placeholder="请选择">
                    <el-option :value="item.Key" :label="item.Value" v-for="(item, index) in enumDataDict.SmsSendTypeEnum" :key="index"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="所属">
                  <el-select style="width: 100%" v-model="searchData.Owner" clearable placeholder="请选择">
                    <el-option :value="item.Key" :label="item.Value" v-for="(item, index) in enumDataDict.Owner" :key="index"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="供应商">
                   <el-input v-model="searchData.Supplier" placeholder="供应商" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="账号">
                  <el-input v-model="searchData.UserId" placeholder="账号" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="短信类型">
                  <el-select style="width: 100%" v-model="searchData.SmsType" clearable placeholder="请选择">
                    <el-option :value="item.Key" :label="item.Value" v-for="(item, index) in enumDataDict.SmsType" :key="index"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select style="width: 100%" v-model="searchData.Status" clearable placeholder="请选择">
                    <el-option :value="item.Key" :label="item.Value" v-for="(item, index) in enumDataDict.SmsState" :key="index"></el-option>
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
          <el-button :icon="Plus" plain @click="edit(0)" type="primary">常规新增</el-button>
          <el-button :icon="Plus" plain @click="shortcutEdit(0)" type="primary">快捷新增</el-button>
          <!-- <el-button :icon="Plus" plain @click="goOldPage" type="primary">旧版配置</el-button> -->
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="MallID" label="商场ID" width="100"></el-table-column>
            <el-table-column prop="MallName" label="商场名称" width="150"></el-table-column>
            <el-table-column prop="SmsSendType_Desc" label="发送类型" width="100"></el-table-column>
            <el-table-column prop="Owner_Desc" label="所属" width="100"></el-table-column>
            <el-table-column prop="Supplier" label="供应商" width="140"></el-table-column>
            <el-table-column prop="UserId" label="账号" width="150" show-overflow-tooltip></el-table-column>
            <el-table-column prop="SmsType_Desc" label="短信类型" width="180"></el-table-column>
            <el-table-column prop="Sign" label="签名" width="160"></el-table-column>
            <el-table-column prop="CreateTime" label="创建人/创建时间" width="160">
              <template v-slot="{ row }">{{ row.Creator }}<br />{{ row.CreateTime }}</template>
            </el-table-column>
            <el-table-column prop="CreateTime" label="更新人/更新时间" width="160">
              <template v-slot="{ row }">{{ row.Updater }}<br />{{ row.UpdateTime }} </template>
            </el-table-column>
            <el-table-column prop="Status_Desc" label="状态" width="80" fixed="right" align="center"></el-table-column>
            <el-table-column prop="operation" label="操作" fixed="right" width="220" align="center">
              <template v-slot="{ row }">
                <el-button type="text" size="small" @click="show(row.Id)">查看</el-button>
                <el-button type="text" size="small" @click="edit(row.Id)">编辑</el-button>
                <el-button type="text" size="small" @click="copy(row.Id)">克隆</el-button>
                <el-button type="text" size="small" v-if="row.Status == 0"  @click="updateStatus(row.Id,-1,'冻结')">冻结</el-button>
                <el-button type="text" size="small" v-if="row.Status == -1" @click="updateStatus(row.Id,0,'恢复')">恢复</el-button>
                <el-button type="text" size="small" @click="updateStatus(row.Id,-2,'删除')">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="table.total > 0" :total="table.total" :page="table.pageIndex" :limit="table.pageSize" @pagination="paginationFunc" />
        </div>
      </div>
    </div>
  </div>
</template>
  
<script lang="ts">
import Pagination from '@/components/Pagination/index.vue'
import { getList } from '@/api/project'
import { getSmsSettingPage, updateSmsSettingStatus } from '@/api/smsSetting'
import { getEnumDataDict,getAllMallListV2 } from '@/api/common'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'
import { defineComponent, ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Edit, Plus } from '@element-plus/icons-vue'
import config from '@/utils/config'
export default defineComponent({
  components: { Pagination },
  setup() {
    const store = useStore()
    const router = useRouter()

    let searchData: any = reactive({})
    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 20,
      pageData: [],
      listLoading: true,
    })
    let mallList: any = ref([])
    let tableData = ref([])
    let changeStockDialog = ref(false)
    let loading = ref(false)
    let changeRow: any = ref({})
    let incCount = ref(0)
    let enumDataDict: any = ref({})
    let selectLoading = ref(false)
    let getMallList = async () => {
      let res: any = await getAllMallListV2()
      if (res.d) mallList.value = res.d
    }
    let getSmsSetingList = async () => {
      table.listLoading = true
      searchData.pageIndex = table.pageIndex
      searchData.pageSize = table.pageSize
      let response: any = await getSmsSettingPage(searchData)
      if (response.m == 1) {
        tableData.value = response.d.data.Data
        table.total = response.d.data.TotalCount
      }
      table.listLoading = false
    }

    let paginationFunc = async (e: any) => {
      table.pageIndex = e.page
      table.pageSize = e.limit
      table.listLoading = true
      await getSmsSetingList()
    }

    let searchFuc = async () => {
      table.pageIndex = 1
      table.listLoading = true
      await getSmsSetingList()
    }

    let getEnumDict = async () => {
      let response: any = await getEnumDataDict(reactive({ ClassName: 'SmsSendTypeEnum,Owner,SmsType,SmsState' }))
      if (response.m == 1 && response.d && response.d.data) {
        enumDataDict.value = { ...response.d.data }
      }
    }

    let edit = (id: any) => {
      router.push(`/a/smscenter/smsSetting/edit?id=${id}`)
    }

    let copy = (id: any) => {
      router.push(`/a/smscenter/smsSetting/edit?id=${id}&type=1`)
    }

    let show=(id: any)=>{
      router.push(`/a/smscenter/smsSetting/edit?id=${id}&type=2`)
    }

    let shortcutEdit=(id: any)=>{
      router.push(`/a/smscenter/smsSetting/shortcutEdit`)
    }
    let updateStatus = (id: String, status: any,statusName:String) => {
      ElMessageBox.confirm(`确定${statusName}吗？`, 'Warning', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          let response: any = await updateSmsSettingStatus({Id:id,Status:status})
          if(response.m==1){
              if(response.d.bizCode==1){
                ElMessage.success("操作成功")
                searchFuc()
              }else{
                ElMessage.error(response.d.msg||"网络异常请稍后重试")
              }
          }else{
            ElMessage.error(response.m||"网络异常请稍后重试")
          }
        })
        .catch(() => {

        })
    }
    let goOldPage=() => { 
      window.open(`${config.thirdApi_mp_domain}SmsSetting/ManageSmsSetting`, '_blank');
    }
    onMounted(async () => {
      getSmsSetingList()
      getEnumDict()
      getMallList()
    })

    return {
      searchData,
      Plus,
      Edit,
      table,
      changeStockDialog,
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
      getSmsSetingList,
      selectLoading,
      mallList,
      copy,
      updateStatus,
      show,
      shortcutEdit,
      goOldPage
    }
  },
})
</script>
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}

.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>