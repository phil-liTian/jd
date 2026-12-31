<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pd-t-20">
        <el-row v-show="detailData.IsRefundAudit">
            <el-col :span="4"></el-col>
            <el-col :span="16">
                <el-steps :active="refundActive" finish-status="success">
                    <el-step title="待处理"></el-step>
                    <el-step title="待退款"></el-step>
                    <el-step title="已处理"></el-step>
                </el-steps>
            </el-col>
        </el-row>
        <div class="field-container">
            <el-row>
                <el-col :span="3"><div :class="'wait-aduit sub-title ' + getRefundStateDescColor(detailData)"><h3>{{ detailData.RefundStateDesc }}</h3></div></el-col>
                <el-col :span="10">
                    <div v-show="detailData.AuditState == 1">
                        <el-button size="default" type="primary" @click="auditPass" :disabled="!checkPermission('OrderRefundAudit',siteID)" :loading="loading">审核通过</el-button>
                        <el-button size="default" @click="auditRejectShow" :disabled="!checkPermission('OrderRefundAudit',siteID)" :loading="loading">审核驳回</el-button>
                    </div>

                    <label class="color-red" v-show="showRejectReason(detailData)">{{detailData.RejectReason}}</label>

                    <label class="color-red" v-show="showRefundFailReason(detailData)">{{detailData.RefundFailReason}}</label>
                    <label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</label>
                    <el-button v-show="detailData.CanReRefund" size="default" type="primary" @click="reRefundApply" :disabled="!checkPermission('OrderRefundEdit',siteID)">重新退款</el-button>
                </el-col>
            </el-row>


            <el-form ref="ruleFormRef" :model="detailData" label-width="170px" size="large" :status-icon="false" v-loading="loading">
            <el-row>
                <div class="sub-title"><h3>退款信息</h3></div>
            </el-row>
            <el-row>
                <el-col :span="6">
                    <el-form-item label="退单号">{{detailData.RefundID}}</el-form-item>
                </el-col>
                <el-col :span="6">
                    <el-form-item label="退款金额">{{detailData.RefundPrice}} 元</el-form-item>
                </el-col>
                <el-col :span="6">
                    <el-form-item label="退款原因">{{detailData.RefundReason}}</el-form-item>
                </el-col>
                <el-col :span="6" v-show="detailData.IsRefundAudit">
                    <el-form-item label="申请时间">{{detailData.RefundApplyTime}}</el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="6" v-show="showAuditState(detailData)">
                    <el-form-item label="审核状态">{{detailData.AuditStateDesc}}</el-form-item>
                </el-col>
                <el-col :span="6" v-show="detailData.RefundState == 3">
                    <el-form-item label="退款时间">{{detailData.RefundTime}}</el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <div class="line-split"></div>
            </el-row>
            <el-row>
                <div class="sub-title"><h3>订单信息</h3></div>
            </el-row>
            <el-row>
                <el-col :span="6">
                    <el-form-item label="订单号">{{detailData.OrderNo}}</el-form-item>
                </el-col>
                <el-col :span="6">
                    <el-form-item label="付款方式">{{detailData.BuyTheWayTypeDesc}}</el-form-item>
                </el-col>
                <el-col :span="6">
                    <el-form-item label="实际支付">{{detailData.TotalPrice}} 元</el-form-item>
                </el-col>
                <el-col :span="6">
                    <el-form-item label="生效时间">{{detailData.EnableTime}}</el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="6">
                    <el-form-item label="失效时间">{{detailData.ExpireTime}}</el-form-item>
                </el-col>
                <el-col :span="6">
                    <el-form-item label="购买时间">{{detailData.BuyTime}}</el-form-item>
                </el-col>
            </el-row>

            <el-row>
                <div class="line-split"></div>
            </el-row>
            <el-row>
                <div class="sub-title"><h3>付费会员信息</h3></div>
            </el-row>
            <el-row>
                <el-col :span="6">
                    <el-form-item label="姓名">{{detailData.NickName}}</el-form-item>
                </el-col>
                <el-col :span="6">
                    <el-form-item label="会员卡号">{{detailData.CardNo}}</el-form-item>
                </el-col>
                <el-col :span="6">
                    <el-form-item label="用户id">{{detailData.UserID}}</el-form-item>
                </el-col>
                <el-col :span="6">
                    <el-form-item label="手机号">{{detailData.Mobile}}</el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="6">
                    <el-form-item label="卡级名称">{{detailData.CardLevelName}}</el-form-item>
                </el-col>
                <el-col :span="6">
                    <el-form-item label="规格名称">{{detailData.SkuName}}（{{detailData.SkuID}}）</el-form-item>
                </el-col>
            </el-row>

            <el-row>
                <div class="line-split"></div>
            </el-row>
            <el-row>
                <div class="sub-title"><h3>权益作废</h3></div>
            </el-row>
            <el-row>
                <el-col :span="2"></el-col>
                <el-col :span="6">
                    <label>合计 <span class="privilege-num">{{ detailData.CouponCount }}</span> 张券和 <span class="privilege-num">{{ detailData.SumBonus }}</span> 积分</label>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="2"></el-col>
                <el-col :span="16">
                    <el-table :data="table.privilegePageData" ref="multipleTable" stripe>
                        <el-table-column prop="BusinessTypeDesc" label="发放渠道"></el-table-column>
                        <el-table-column prop="ThirdPartyID1" label="奖励活动ID"></el-table-column>
                        <el-table-column prop="ThirdPartyName1" label="奖励活动名称"></el-table-column>
                        <el-table-column prop="ResourceTypeDesc" label="奖励类型"></el-table-column>
                        <el-table-column prop="ResourceContent" label="奖励内容"></el-table-column>
                        <!-- <el-table-column prop="CouponVCode" label="券码"></el-table-column> -->
                        <el-table-column prop="InvalidResultDesc" label="作废结果">
                          <template v-slot="{ row }">
                            <span>{{ row.InvalidResultDesc }}</span>
                            <el-tooltip
                              class="item"
                              effect="dark"
                              content="积分不足，已扣到零"
                              placement="top"
                              v-if="showInvalidResultMsg(row)">
                              <el-icon color="#e6a23c"><QuestionFilled /></el-icon>
                            </el-tooltip>
                          </template>
                        </el-table-column>
                        <el-table-column prop="InvalidFailDesc" label="失败原因"></el-table-column>
                    </el-table>
                </el-col>
            </el-row>


            <el-row>
                <div class="line-split mt20"></div>
            </el-row>
            <el-row>
                <div class="sub-title"><h3>操作记录</h3></div>
            </el-row>
            <el-row>
                <el-col :span="2"></el-col>
                <el-col :span="16">
                    <el-table :data="table.logPageData" ref="multipleTable" stripe>
                        <el-table-column prop="Desc" label="说明"></el-table-column>
                        <el-table-column prop="OperateID" label="操作人（UID）"></el-table-column>
                        <el-table-column prop="OperateName" label="操作人（名称）"></el-table-column>
                        <el-table-column prop="OperateTime" label="时间"></el-table-column>
                    </el-table>
                </el-col>
            </el-row>

            </el-form>
        </div>
      </div>
    </div>

    <!--审核驳回弹窗-->
    <el-dialog title="审核驳回" v-model="dialogAuditVisible" width="600px">
      <el-form
        :model="auditData"
        label-width="100px"
        ref="auditFormRef"
        :rules="auditRules"
        key="auditData"
        size="large"
      >
        <el-form-item label="驳回原因" prop="auditRejectReason">
          <el-input
            placeholder="请输入"
            v-model="auditData.auditRejectReason"
            type="textarea"
            :rows="5"
          >
          </el-input>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogAuditVisible = false" :loading="loading">取 消</el-button>
        <el-button type="primary" @click="auditReject(auditFormRef)" :loading="loading" :disabled="!checkPermission('OrderRefundAudit',siteID)">确认驳回</el-button>
      </template>
    </el-dialog>

  </div>
</template>

<script lang="ts">
import { useRouter, useRoute } from 'vue-router'
import { reactive, toRefs, onMounted,ref } from 'vue'
import { getRefundDetail,RefundAudit,reRefund } from '@/api/vip'
import { useStore } from 'vuex'
import { ElMessage,ElMessageBox } from 'element-plus'

import type { ElForm } from 'element-plus'
type FormInstance = InstanceType<typeof ElForm>

export default {
  data() {
    return {
      siteID:Number(process.env.VUE_APP_SITE_ID_MEMBERPRO),
    }
  },
  components: {
    
  },
  setup(): any {
    const state = reactive({
      route: useRoute(),
      router: useRouter(),
      mallId: useStore().getters.mallId,
      //退款步骤
      refundActive:1,
      detailData:{
        OrderID:0,
        RefundID:""
      },
      table:{
        privilegePageData:[],

        logPageData:[],
      },
      dialogAuditVisible:false,
      auditData:{
        auditRejectReason:""
      },
      auditFormRef: ref<FormInstance>(),
      auditRules:{
        auditRejectReason: [
          { required: true, message: '请输入审核驳回理由', trigger: 'blur' },
        ],
      },
      loading: false,
    })

    //获取退款单详情
    const getDetail = async () => {
        state.loading = true;
        const requestData = {
            mallID: state.mallId,
            orderID:state.route.query.orderID,
            refundNo:state.route.query.refundNo
        }
        const res: any = await getRefundDetail(requestData);
        state.loading = false;
        if(res.m != 1){
            ElMessage({type: 'error',message: res.e})
            return;
        }

        state.detailData = res.d;
        state.table.privilegePageData = res.d.PrivilegeResultList;
        state.table.logPageData = res.d.RefundLogList;

        //TODO 退款步骤变更
        state.refundActive = res.d.RefundActive;
    }

    //退款审核通过
    const auditPass = async() => {
        audit(true);
    }

    //退款审核驳回 显示弹窗
    const auditRejectShow = async() => {
        state.dialogAuditVisible = true;
    }

    //退款审核驳回
    const auditReject = async(auditData: FormInstance | undefined) => {
        auditData.validate(async (val: boolean) => {
          if(val) {
            audit(false);
            state.dialogAuditVisible = false;
          }
        })
    }

    //退款审核
    const audit = async (auditPass: boolean) => {
        state.loading = true;
        const requestData = {
            mallID: state.mallId,
            orderID:state.detailData.OrderID,
            refundNo:state.detailData.RefundID,
            auditPass:auditPass,
            auditRejectReason:state.auditData.auditRejectReason
        }
        const res: any = await RefundAudit(requestData);
        state.loading = false;
        if(res.m != 1){
            ElMessage({type: 'error',message: res.e})
            return false;
        }

        getDetail();

        return true;
    }

    //重新退款
    const reRefundApply = async () => {
      ElMessageBox.confirm('确定是否需要重新退款？', '重新退款', {
        confirmButtonText: '确认',
        cancelButtonText: '取消'
      }).then(async (d: any) => {
        const data = {
          mallID:state.mallId,
          refundNo:""
        }
        if(state.route.query.refundNo){
            data.refundNo = state.route.query.refundNo.toString();
        }
        const res: any = await reRefund(data)
        if(res.m == 1){
          ElMessage({type: 'success',message: res.e})
          getDetail();
        }
        else{
          ElMessage({type: 'error',message: res.e})
        }
      })
    }

    //显示审核驳回理由
    const showRejectReason =(data: any) => {
      return data.AuditState == 3 && data.RefundState == 4;
    }

    //显示退款失败原因
    const showRefundFailReason = (data: any) => {
      return data.RefundState == 4 && data.AuditState == 2
    }

    //显示退款信息-审核状态
    const showAuditState = (data: any) => {
      return data.IsRefundAudit && data.AuditState == 2;
    }

    //显示权益作废结果的特殊说明
    const showInvalidResultMsg = (data: any) => {
      if(data.InvalidResult != 2){
        return false;
      }
      if(data.ResourceType == 4 && data.BackQuantity < data.Quantity){
        return true;
      }
      return false;
    }

    //获取 退款总状态 的颜色
    const getRefundStateDescColor = (data: any) => {
      if(data.RefundState == 3){
        return "color-blue";
      }else{
        return "color-red";
      }
    }

    onMounted(() => {
        getDetail();
    })

    return {
      ...toRefs(state),
      auditPass,
      auditRejectShow,
      auditReject,
      reRefundApply,
      showRejectReason,
      showRefundFailReason,
      showAuditState,
      showInvalidResultMsg,
      getRefundStateDescColor
    }
  }
}
</script>

<style lang="scss">
  .line-split{
    width: 100%;
    height:1px;
    border-top: solid 1px;
    border-top-color: #cbc6c6;
  }

  .sub-title {
    width: 170px;
    text-align: right;
    padding-right: 40px;
  }

  .wait-aduit{
    margin-top:-10px;
  }
  .wt5{
    padding-top:15px;
  }
  .mt20{
    margin-top:20px;
  }

  .color-red{
    color: red;
  }

  .color-blue{
    color:#409eff
  }

  .privilege-num{
    color:#35a7dd
  }
</style>