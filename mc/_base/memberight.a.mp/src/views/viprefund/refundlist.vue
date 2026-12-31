<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div v-show="activeName === 'first'">
        <div class="mg-search-box">
          <el-form ref="sform" label-width="170px" size="large" :model="form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="会员卡号">
                  <el-input v-model="form.cardNo" placeholder="请输入会员卡号" clearable maxlength="30"> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input v-model="form.mobile" placeholder="请输入手机号" clearable maxlength="30"> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户ID">
                  <el-input v-model="form.userID" placeholder="请输入用户ID" clearable maxlength="20"> </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input v-model="form.keyword" placeholder="请输入姓名、身份证号" clearable maxlength="50"> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="订单号">
                  <el-input v-model="form.orderNo" placeholder="请输入订单号" clearable maxlength="30"> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="退单号">
                  <el-input v-model="form.refundNo" placeholder="请输入退单号" clearable maxlength="30"> </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8" v-show="IsRefundAudit">
                <el-form-item label="审核状态">
                  <el-select v-model="form.auditState" style="width: 100%" clearable filterable placeholder="请选择审核状态">
                    <el-option v-for="item in auditStateList" :value="item.value" :label="item.name" :key="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="退单状态">
                  <el-select v-model="form.refundState" style="width: 100%" clearable filterable placeholder="请选择退单状态">
                    <el-option v-for="item in refundStateList" :value="item.value" :label="item.name" :key="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                  <el-form-item label="退款时间">
                  <el-date-picker
                    :default-time="refundDefaultTime"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    v-model="form.refundTime"
                    :clearable="false"
                    type="datetimerange"
                    range-separator="-"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    style="width: 100%"
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="default" :icon="search" @click="getList" round class="search-btn wd-80">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button
            size="default"
            type="primary"
            @click="exportList"
            >Excel导出退单</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading">
            <el-table-column prop="ID" label="退单号" width="220"></el-table-column>
            <el-table-column prop="OrderNo" label="订单号" width="230"></el-table-column>
            <el-table-column prop="CardNo" label="会员卡号" width="170"></el-table-column>
            <el-table-column prop="UserID" label="用户ID"></el-table-column>
            <el-table-column prop="CardLevelName" label="卡级名称"></el-table-column>
            <el-table-column prop="SkuID" label="规格ID"></el-table-column>
            <el-table-column prop="Mobile" label="手机号" width="130"></el-table-column>
            <el-table-column v-if="IsRefundAudit" prop="CreateTime" label="申请时间" width="170"></el-table-column>
            <el-table-column prop="RefundTimeDesc" label="退款时间" width="170"></el-table-column>
            <el-table-column prop="RefundStateDesc" label="退款状态" width="100">
              <template v-slot="{ row }">
                <span>{{ row.RefundStateDesc }}</span>
                <el-tooltip
                  class="item"
                  effect="dark"
                  :content="row.RefundFailReason"
                  placement="top"
                  v-if="showRefundFailMsg(row)">
                  <el-icon color="#e6a23c"><QuestionFilled /></el-icon>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column v-if="IsRefundAudit" prop="AuditStateDesc" label="审核状态" width="100">
              <template v-slot="{ row }">
                <span>{{ row.AuditStateDesc }}</span>
                <el-tooltip
                  class="item"
                  effect="dark"
                  :content="row.RejectReason"
                  placement="top"
                  v-if="showAuditMsg(row)">
                  <el-icon color="#e6a23c"><QuestionFilled /></el-icon>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column prop="TotalPrice" label="实际支付"></el-table-column>
            <el-table-column prop="RefundPrice" label="退款金额"></el-table-column>
            <el-table-column prop="RefundReason" label="退款原因" width="220"></el-table-column>
            <el-table-column label="操作" width="120" fixed="right">
              <template v-slot="{ row }">
                <el-button
                  type="text"
                  size="small"
                  @click="$router.push({ name: 'refunddetail', query: { mallID, orderID: row.OrderID,refundNo:row.ID } })"
                  >详情</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="row.CanReRefund"
                  @click="reRefundApply(row.ID)"
                  :disabled="!checkPermission('OrderRefundEdit',siteID)"
                  >重新退款</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="table.total > 0"
            :total="table.total"
            v-model:page="table.PageIndex"
            v-model:limit="table.PageSize"
            layout="total, prev, pager, next, jumper"
            @current-change="changePage"
          />
        </div>
      </div>
    </div>
  </div>
</template>
<script lang="ts" >
import { onMounted, reactive, toRefs, markRaw } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getPage,exportRefund,reRefund } from '@/api/vip'
import { useStore } from 'vuex'
import { onBeforeRouteLeave } from 'vue-router'
import { Search } from '@element-plus/icons-vue'
import config from '@/utils/config'

export default {
  name: 'configures',
  data(): any {
    return {
      siteID:Number(process.env.VUE_APP_SITE_ID_MEMBERPRO),
      refundDefaultTime: [new Date(2023, 2, 1, 0, 0, 0), new Date(2023, 3, 1, 23, 59, 59)],
      auditStateList: [
        { value: 0, name: '全部' },
        { value: 1, name: '待审核' },
        { value: 2, name: '审核通过' },
        { value: 3, name: '审核驳回' },
      ],
      refundStateList: [
        { value: 0, name: '全部' },
        { value: 1, name: '未退款' },
        { value: 2, name: '退款中' },
        { value: 3, name: '退款成功' },
        { value: 4, name: '退款失败' },
      ],
    }
  },
  components: {

  },
  setup(): any {
    const store = useStore()
    const mallId: number = store.getters.mallId
    const search: any = markRaw(Search)

    const state = reactive({
      activeName: 'first',
      form: {
        cardNo: '',
        mobile:'',
        userID: '',
        keyword:'',
        orderNo:'',
        refundNo:'',
        auditState:0,
        refundState:0,
        refundTime: ['', '']
      },
      IsRefundAudit:false,
      table: {
        pageIndex: 1,
        pageSize: 10,
        listLoading: false,
        pageData: [],
        total: 0,
      },
      mallID: store.getters.mallId,
      options: [],
    })

    const getList = async () => {
      state.table.listLoading = true
      const data = getPageSearch();
      const res: any = await getPage(data)
      state.table.listLoading = false
      state.table.pageData = res?.d?.OrderRefundList
      state.IsRefundAudit = res?.d?.IsRefundAudit
      state.table.total = res.d.TotalCount
    }

    //获取搜索入参对象
    const getPageSearch = () => {
      const data = {
        mallID: mallId,
        cardNo:state.form.cardNo,
        mobile:state.form.mobile,
        userID:state.form.userID,
        keyword:state.form.keyword,
        orderNo:state.form.orderNo,
        refundNo:state.form.refundNo,
        auditState:state.form.auditState,
        refundState:state.form.refundState,
        refundTimeStart:state.form.refundTime?.[0],
        refundTimeEnd:state.form.refundTime?.[1],
        pageIndex: state.table.pageIndex,
        pageSize: state.table.pageSize,
      }
      return data;
    }

    const changePage = (val: any) => {
      state.table.pageIndex = val
      getList()
    }

    //excel导出列表数据
    const exportList = async () => {
      state.table.listLoading = true
      const data = getPageSearch();
      const res: any = await exportRefund(data)
      state.table.listLoading = false
      if(res.m == 1){
        ElMessage({type: 'success',dangerouslyUseHTMLString:true,message: "文件导出中，请至<a href='" + config.local + "a/home/export/mlist?mallID=" + mallId + "&groupID=6'>下载中心</a>查看"})
      }
      else{
        ElMessage({type: 'error',message: res.e})
      }
    }

    //重新退款
    const reRefundApply = async (refundNo:string) => {
      ElMessageBox.confirm('确定是否需要重新退款？', '重新退款', {
        confirmButtonText: '确认',
        cancelButtonText: '取消'
      }).then(async (d: any) => {
        const data = {
          mallID:mallId,
          refundNo:refundNo
        }
        const res: any = await reRefund(data)
        if(res.m == 1){
          ElMessage({type: 'success',message: res.e})
          getList();
        }
        else{
          ElMessage({type: 'error',message: res.e})
        }
      })
    }

    //是否展示审核意见
    const showAuditMsg = (val: any) => {
      //审核通过或者驳回
      if(val.AuditState == 3){
        //有输入审核意见
        if(val.RejectReason){
          return true;
        }
      }
    }

    //是否展示退款失败原因
    const showRefundFailMsg = (val: any) => {
      if(val.RefundState == 4){
        return true;
      }
    }

    onMounted(() => {
      getList()
    })

    onBeforeRouteLeave((to, from, next) => {
      if (to.name == 'configuresview' && to.query.id) {
        store.dispatch('app/cacheComponent', [from.name])
      } else {
        store.dispatch('app/cacheComponent', [])
      }
      next()
    })

    return {
      search,
      ...toRefs(state),
      getList,
      changePage,
      exportList,
      reRefundApply,
      showAuditMsg,
      showRefundFailMsg,
    }
  },
}
</script>
