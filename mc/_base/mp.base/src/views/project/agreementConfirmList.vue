<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="rform" label-width="120px" size="large" :model="formData" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="用户ID">
                  <el-input style="width: 80%" v-model.trim="formData.userId" placeholder="请输入用户ID" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="授权版本号">
                  <el-input style="width: 80%" v-model.trim="formData.versionId" placeholder="请输入授权版本号" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="default" :icon="Search" round @click="searchHandle">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
      <el-alert title="用户协议历史版本" type="info" :closable="false" class="mg-b-20" />
      <div class="mg-result-box">
        <el-table :data="tableData.list" ref="multipleTable" stripe v-loading="tableData.listLoading">
          <el-table-column prop="userId" label="用户ID" width="150"></el-table-column>
          <el-table-column prop="versionId" label="授权版本号" width="280"></el-table-column>
          <el-table-column prop="versionName" label="版本名称" width="360"></el-table-column>
          <el-table-column prop="createTime" label="授权时间" width="200"></el-table-column>
          <el-table-column prop="" label="操作" width="180">
            <template v-slot='scope'>
            <div @click="handleShowDetail(scope.row.versionId)">授权明细</div>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <!-- <el-pagination
          v-show="table.totalCount > 0"
          :total="table.totalCount"
          :current-page="table.pageIndex"
          :page-size="table.pageSize"
          layout="totalCount, prev, pager, next, jumper"
          @current-change="paginationFunc"
        /> -->
      </div>
    </div>
  </div>
  <el-dialog title="用户协议设置" v-model="isShowDialog" width="60%" :before-close="closeHandle">
    <el-table :data="detailData" ref="multipleTable" stripe v-loading="tableData.listLoading">
      <el-table-column prop="userAgreementId" label="ID" width="150"></el-table-column>
      <el-table-column prop="tipsCopywriting" label="提示文案" width="280"></el-table-column>
      <el-table-column prop="isLoginAuth" label="授权后才可登录" width="360"></el-table-column>
      <el-table-column prop="isAuth" label="是否授权" width="200"></el-table-column>
    </el-table>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="primary" @click="isShowDialog = false">确 定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts">
import { defineComponent, reactive, onMounted, ref } from 'vue'
import { useRouter, onBeforeRouteLeave } from 'vue-router'
import { useStore } from 'vuex'
import { getActivityRules, getActivityInfoList, activityInfoStatusUpdate } from '@/api/market'
import { getAuthorizationrecord } from '@/api/project'
import { ElMessage } from 'element-plus'
import { Search, Download, Upload, Setting, Plus, Refresh } from '@element-plus/icons-vue'
import _ from 'lodash'
interface msgi {
  [propName: string]: string
}
const msgo: msgi = { '1': '上线', '2': '下线', '3': '删除' }

export default defineComponent({
  name: 'MarketIndex',
  setup() {
    const router = useRouter()
    const store = useStore()
    let isShowDialog = ref(false)
    let formData = reactive({
      userId: '',
      versionId: '',
    })
    let arr:any[] = []
    let tableData = reactive({
      pageIndex: 1,
      pageSize: 10,
      totalCount: 0,
      totalPage: 0,
      list: [],
      listLoading: false,
    })
    let detailData:any[] = []
    let msg = ref('')

    let isDisabled = ref(false)

    let paginationFunc = (cur: number) => {
      tableData.pageIndex = cur
    }

    let getAuthorizationrecordData = async () => {
      let postData = {
        lastId: 0,
        pageIndex: 0,
        pageSize: 0,
        prePageIndex: 0,
        projectId: 0,
        userId: 0,
        versionId: 0,
      }
      let res: any = await getAuthorizationrecord({ ...postData })
      if (res.m == 1) {
        tableData = res.d
      }
    }
    let handleShowDetail = (id:string)=>{
      // let filterData = tableData.list.find((item) => {
      //   return (item.versionId = id)
      // })
      // detailData = filterData.details
      isShowDialog.value =  true
    }
    let closeHandle = () => {}
    // let confirmHandle = async () => {
    //   let data = statedata
    //   isDisabled.value = true
    //   let res: any = await activityInfoStatusUpdate(data)
    //   if (res.m == 1) {
    //     ElMessage.success({
    //       message: '操作成功',
    //       type: 'success',
    //       offset: 70,
    //       duration: 1300,
    //       onClose: () => {},
    //     })
    //   }
    //   isDisabled.value = false
    // }
    // let confirmHandleLast = _.throttle(confirmHandle, 5000)
    let addMallCategory = () => {
      router.push({
        name: 'mallCategoryAdd',
        query: { mallID: store.getters.mallId },
      })
    }

    let editActivityHandle = (row: any, isedit: number) => {
      let { id, activityRuleId: ruleid } = row
      router.push({
        name: 'mallCategoryAdd',
        query: { mallID: store.getters.mallId, id, ruleid, isedit },
      })
    }

    onMounted(async () => {
      getAuthorizationrecordData()
    })

    onBeforeRouteLeave((to, from, next) => {
      if (to.name == 'MarketDetail' && to.query.id) {
        store.dispatch('app/cacheComponent', [from.name])
      } else {
        store.dispatch('app/cacheComponent', [])
      }
      next()
    })

    return {
      getAuthorizationrecordData,
      isShowDialog,
      detailData,
      handleShowDetail,
      Search,
      Download,
      Upload,
      Setting,
      Plus,
      Refresh,
      formData,
      tableData,
      paginationFunc,
      msg,
      closeHandle,
      // confirmHandle,
      isDisabled,
      // confirmHandleLast,
      addMallCategory,
      editActivityHandle,
    }
  },
})
</script>
<style lang="scss">
.mg-header-text {
  display: flex;
  justify-content: space-between;
  height: 57px;
  line-height: 57px;
  padding: 0px 20px;
  background-color: #eee;
}
.mg-operation-box {
  border: 0;
}
.mg-header-text {
  display: flex;
  justify-content: space-between;
  height: 57px;
  line-height: 57px;
  padding: 0px 20px;
  background-color: #eee;
}
.mg-operation-box {
  border: 0;
}
</style>
