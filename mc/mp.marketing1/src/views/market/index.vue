<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="rform" label-width="120px" size="large" :model="form" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="营销活动名称">
                  <el-input v-model.trim="form.activityName" placeholder="请输入营销活动名称" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="营销活动规则">
                  <el-select style="width: 100%" v-model="form.activityRuleId" clearable placeholder="请选择营销活动规则">
                    <el-option
                      v-for="item in activityoptions"
                      :value="item.activityRuleId"
                      :label="item.activityRuleName"
                      :key="item.activityRuleId"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="活动状态">
                  <el-select v-model="form.activityStatus" style="width: 100%" clearable placeholder="请选择状态">
                    <el-option :value="1" label="上线"></el-option>
                    <el-option :value="0" label="下线"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="活动有效期">
                  <el-date-picker
                    v-model="form.time"
                    type="datetimerange"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    range-separator="至"
                    @change="timeHandle"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    style="width: 100%"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="团购ID">
                  <el-input v-model.trim="form.goodsId" placeholder="请输入团购ID" maxlength="64" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="default" :icon="Search" round @click="searchHandle">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain type="primary" @click="addActivityHandle">新增活动</el-button>
        </div>

        <div class="mg-result-box">
          <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading">
            <el-table-column prop="id" label="营销活动ID" width="100"></el-table-column>
            <el-table-column prop="activityName" label="营销活动名称" width="180"></el-table-column>
            <el-table-column prop="activityRuleName" label="活动规则" width="180"></el-table-column>
            <el-table-column prop="goodsNum" label="活动商品数" width="100"></el-table-column>
            <el-table-column prop="usefulOrderCount" label="订单数量" width="120">
              <template v-slot="{ row }">
                <el-button type="text" size="small" @click="goTuanList(row)" v-if="row.typeMark !== 0">{{ row.usefulOrderCount }}</el-button>
                <span v-else>--</span>
              </template>
            </el-table-column>
            <el-table-column prop="createTime" label="创建时间" width="180"></el-table-column>
            <el-table-column prop="name" label="活动有效期" width="180">
              <template v-slot="scope">
                <div v-if="scope.row.activityPeriodType == 1">长期有效</div>
                <div v-else>
                  <div>{{ scope.row.activityStartTime }}</div>
                  <div>{{ scope.row.activityEndTime }}</div>
                </div>
              </template>
            </el-table-column>
            <el-table-column prop="status" label="活动状态" width="180">
              <template v-slot="scope">
                <el-tag type="success" v-if="scope.row.activityStatus == 1"> 已上线 </el-tag>
                <el-tag type="info" v-if="scope.row.activityStatus == 0"> 已下线 </el-tag>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="200">
              <template v-slot="scope">
                <el-button type="text" size="small" @click="editActivityHandle(scope.row, 1)" v-if="scope.row.activityStatus !== 0">查看</el-button>
                <el-button type="text" size="small" @click="statusHandle(scope.row, '1')" v-if="scope.row.activityStatus == 0">上线</el-button>
                <el-button type="text" size="small" @click="statusHandle(scope.row, '2')" v-if="scope.row.activityStatus == 1">下线</el-button>
                <el-button type="text" size="small" @click="editActivityHandle(scope.row, 2)" v-if="scope.row.activityStatus == 0">编辑</el-button>
                <el-button type="text" size="small" @click="statusHandle(scope.row, '3')" v-if="scope.row.activityStatus == 0">删除</el-button>
              </template>
            </el-table-column>
            <el-table-column prop="updater" label="操作人" min-width="160"> </el-table-column>
            <el-table-column prop="updateTime" label="最后操作时间" width="200"> </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="table.total > 0"
            :total="table.total"
            :current-page="table.pageIndex"
            :page-size="table.pageSize"
            layout="total, prev, pager, next, jumper"
            @current-change="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
  <el-dialog title="温馨提示" v-model="isShowDialog" width="500px" :before-close="closeHandle">
    <span>确定要{{ msg }}吗?</span>
    <div class="tips" v-if="statedata.activityStatus == 0">注意：下线营销活动不会同步下架团购，如需下架请至团购列表手动操作</div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="isShowDialog = false">取 消</el-button>
        <el-button type="primary" @click="confirmHandle" :disabled="isDisabled">确 定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts">
import { defineComponent, reactive, onMounted, ref } from 'vue'
import { useRouter, onBeforeRouteLeave } from 'vue-router'
import { useStore } from 'vuex'
import { getActivityRules, getActivityInfoList, activityInfoStatusUpdate } from '@/api/market'
import { ElMessage } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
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
    let form = reactive({
      activityName: '',
      activityRuleId: '',
      activityStartTime: '',
      activityEndTime: '',
      activityStatus: '',
      time: [],
      goodsId: '',
    })
    let activityoptions = ref([])
    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 0,
      pageData: [],
      listLoading: false,
    })

    let isShowDialog = ref(false)
    let msg = ref('')
    let statedata = reactive({
      id: '',
      isDelete: 0,
      activityStatus: 1,
      mallID: store.getters.mallId,
    })
    let isDisabled = ref(false)

    let paginationFunc = (cur: number) => {
      table.pageIndex = cur
      getActivityInfo()
    }
    let timeHandle = (val: any) => {
      if (val) {
        let [activityStartTime, activityEndTime] = form.time
        form.activityStartTime = activityStartTime
        form.activityEndTime = activityEndTime
      } else {
        form.activityStartTime = ''
        form.activityEndTime = ''
      }
    }

    let getActivity = async () => {
      let res: any = await getActivityRules()
      if (res.m == 1) {
        activityoptions.value = res.d
      }
    }

    let getActivityInfo = async () => {
      let { time, ...data } = form
      let { pageIndex, pageSize } = table
      table.listLoading = true
      let res: any = await getActivityInfoList({ ...data, pageIndex, pageSize, mallId: store.getters.mallId })
      table.listLoading = false

      if (res.m == 1) {
        table.pageData = res?.d?.list
        table.total = res?.d?.totalCount
      }
    }

    let searchHandle = () => {
      getActivityInfo()
    }
    let statusHandle = async (row: any, type: string) => {
      isShowDialog.value = true
      msg.value = msgo[type]
      statedata.id = row.id
      statedata.activityStatus = 1
      statedata.isDelete = 0

      switch (type) {
        case '1':
          statedata.activityStatus = 1
          break
        case '2':
          statedata.activityStatus = 0
          break
        case '3':
          statedata.isDelete = 1
          break
      }
    }

    let closeHandle = () => {}
    let confirmHandle = async () => {
      let data = statedata
      isDisabled.value = true
      let res: any = await activityInfoStatusUpdate(data)
      if (res.m == 1) {
        ElMessage.success({
          message: '操作成功',
          type: 'success',
          offset: 70,
          duration: 1300,
          onClose: () => {
            isShowDialog.value = false
            getActivityInfo()
          },
        })
      }
      isDisabled.value = false
    }
    let confirmHandleLast = _.throttle(confirmHandle, 5000)
    let addActivityHandle = () => {
      router.push({
        name: 'MarketDetail',
        query: { mallID: store.getters.mallId },
      })
    }

    let editActivityHandle = (row: any, isedit: number) => {
      let { id, activityRuleId: ruleid } = row
      router.push({
        name: 'MarketDetail',
        query: { mallID: store.getters.mallId, id, ruleid, isedit },
      })
    }

    const goTuanList = (row: any) => {
      if (row.id) {
        const url = `${process.env.VUE_APP_TUANBASE_URL}/Order/OrderList?activityId=${row.id}&mallID=${store.getters.mallId}&groupID=3`
        window.open(url)
      }
    }

    onMounted(async () => {
      getActivity()
      getActivityInfo()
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
      Search,
      form,
      statedata,
      table,
      activityoptions,
      timeHandle,
      searchHandle,
      statusHandle,
      paginationFunc,
      msg,
      isShowDialog,
      closeHandle,
      confirmHandle,
      isDisabled,
      confirmHandleLast,
      addActivityHandle,
      editActivityHandle,
      goTuanList,
    }
  },
})
</script>
<style lang="scss">
.tips {
  color: #F56C6C;
}
</style>
