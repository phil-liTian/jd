<!--坐席列表-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">订单列表查询</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="兑换日期：" prop="StartTime">
                <custom-date-time
                  ref="orderTime"
                  v-model="searchForm"
                  beginKey="StartTime"
                  endKey="EndTime"
                  :cFormat="'YYYY-MM-DD'"
                  :cType="'daterange'"
                  :useTime="'true'"
                ></custom-date-time>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="库存来源：" prop="GiftType">
                <el-select v-model="searchForm.GiftType" placeholder="全部" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="Mallcoo CRM礼品" value="1" />
                  <el-option label="第三方CRM礼品" value="2" />
                  <el-option label="同步库存礼品" value="3" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="发券状态：" prop="SendCouponStatus">
                <el-select v-model="searchForm.SendCouponStatus" placeholder="全部" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="未发券" value="0" />
                  <el-option label="已发券" value="1" />
                  <el-option label="发券超时" value="2" />
                  <el-option label="部分已发券" value="4" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="兑换状态：" prop="OrderStatus">
                <el-select v-model="searchForm.OrderStatus" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="订单成功" value="Success" />
                  <el-option label="支付中" value="Exchanging" />
                  <el-option label="已支付" value="Payed" />
                  <el-option label="已关闭" value="Failed" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="关键字：" prop="Keyword">
                <el-input v-model="searchForm.Keyword" style="width: 240px" placeholder="订单号、会员卡号、礼品名称、手机号" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="扣积分状态：" prop="ReduceFeeStatus">
                <el-select v-model="searchForm.ReduceFeeStatus" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="未扣减" :value="0" />
                  <el-option label="扣减成功" :value="1" />
                  <el-option label="扣减超时" :value="2" />
                  <el-option label="已退还" :value="3" />
                  <el-option label="扣减失败" :value="4" />
                  <el-option label="部分已退还" :value="5" />
                  <el-option label="退还失败" :value="6" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="支付方式：" prop="PayType">
                <el-select v-model="searchForm.PayType" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="全积分支付" :value="0" />
                  <el-option label="混合支付" :value="1" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="礼品分类：" prop="GiftCategoryID">
                <el-select v-model="searchForm.GiftCategoryID" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option v-for="item in categorys" :key="item.ID" :label="item.Name" :value="item.ID" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="客服台礼品：" prop="IsMPGift">
                <el-select v-model="searchForm.IsMPGift" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="是" :value="true" />
                  <el-option label="否" :value="false" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm">
              <el-icon><Search /></el-icon>&nbsp;&nbsp;查询</el-button
            >
            <!-- <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button> -->
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="refreshData"
          ><el-icon><Refresh /></el-icon>&nbsp;&nbsp;刷新</el-button
        >
        <el-button plain type="primary" @click="exportData()" v-if="checkPermission('RecordDownLoad')"
          ><el-icon><Download /></el-icon>&nbsp;&nbsp;导出</el-button
        >
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData.data" ref="multipleTable" stripe @sort-change="handleSortChange" v-loading="tableData.loading">
          <el-table-column label="订单号" width="220" prop="OrderNo"></el-table-column>
          <el-table-column label="礼品名称" width="180" prop="GiftName" show-overflow-tooltip></el-table-column>
          <el-table-column label="礼品编号" width="100" prop="GiftID"></el-table-column>
          <el-table-column label="库存来源" width="150" prop="GiftTypeName"></el-table-column>
          <el-table-column label="礼品分类" width="180" prop="GiftCategoryName"></el-table-column>
          <el-table-column label="第三方礼品编码" width="130" prop="GiftNo"></el-table-column>
          <el-table-column label="姓名(昵称)" width="120" prop="UserName"></el-table-column>
          <el-table-column label="手机号" width="120" prop="Mobile"></el-table-column>
          <el-table-column label="会员卡号" width="120" prop="CardNo"></el-table-column>
          <el-table-column label="兑换数量" width="180" prop="RealCount">
            <template v-slot="scope">
              {{ scope.row.RealCount }}
              <span v-if="scope.row.RefundCount > 0" style="color: red">(已退{{ scope.row.RefundCount }})</span>
            </template>
          </el-table-column>
          <el-table-column label="兑换时间" width="180" prop="CreateTime"></el-table-column>
          <el-table-column label="物流方式" width="180" prop="ExpressTypeName"> </el-table-column>
          <el-table-column label="发货状态" width="180" prop="ShipStatus">
            <template v-slot="scope">
              <template v-if="scope.row.ShipStatus == 0"> -- </template>
              <template v-else>
                {{ scope.row.ShipStatusName }}
              </template>
            </template>
          </el-table-column>
          <el-table-column label="收货信息" width="180" prop="Address" show-overflow-tooltip>
            <template v-slot="scope">
              <template v-if="scope.row.ExpressType == 0"> -- </template>
              <template v-else>
                {{ scope.row.ShippingName + '   ' + scope.row.ShippingMobile + '   ' + scope.row.ProvincialAreas + '   ' + scope.row.ShippingAddress }}
              </template>
            </template>
          </el-table-column>
          <el-table-column label="支付方式" width="180" prop="GiftPayTypeName"></el-table-column>
          <el-table-column label="支付积分" width="180" prop="RealFee">
            <template v-slot="scope">
              <template
                v-if="scope.row.ReduceFeeStatus == -1 || scope.row.ReduceFeeStatus == 1 || scope.row.ReduceFeeStatus == 5 || scope.row.ReduceFeeStatus == 3"
              >
                {{ scope.row.RealFee.toFixed(0) }}
              </template>
              <template v-else> -- </template>
            </template>
          </el-table-column>
          <el-table-column label="支付金额" width="180" prop="PayMoney">
            <template v-slot="scope">
              <template v-if="scope.row.PayStatus != 2 && scope.row.PayStatus != 3 && scope.row.PayStatus != 5"> -- </template>
              <template v-else>
                {{ scope.row.PayMoney }}
              </template>
            </template>
          </el-table-column>
          <el-table-column label="优惠金额" width="180" prop="DiscountMoney">
            <template v-slot="scope">
              <template v-if="scope.row.DiscountDeductStatus != 2 && scope.row.DiscountDeductStatus != 3 && scope.row.DiscountDeductStatus != -1">
                --
              </template>
              <template v-else>
                {{ scope.row.DiscountMoney.toFixed(2) }}
              </template>
            </template>
          </el-table-column>
          <el-table-column label="支付状态" width="180" prop="PayStatusName">
            <template v-slot="scope">
              <template v-if="scope.row.PayStatus == 0"> -- </template>
              <template v-else>
                {{ scope.row.PayStatusName }}
              </template>
            </template>
          </el-table-column>
          <el-table-column label="扣参与次数状态" width="180" prop="DiscountCoreDeductStatusName">
            <template v-slot="scope">
              <template v-if="scope.row.DiscountCoreDeductStatus == 0"> -- </template>
              <template v-else>
                {{ scope.row.DiscountCoreDeductStatusName }}
              </template>
            </template>
          </el-table-column>
          <el-table-column label="扣优惠状态" width="180" prop="DiscountDeductStatusName">
            <template v-slot="scope">
              <template v-if="scope.row.DiscountDeductStatus == 0"> -- </template>
              <template v-else>
                {{ scope.row.DiscountDeductStatusName }}
              </template>
            </template>
          </el-table-column>
          <el-table-column label="是否有退款" width="180" prop="IsHasRefund">
            <template v-slot="scope">
              <template v-if="scope.row.IsHasRefund">
                <el-button link type="primary" size="small" @click="gotoRefundOrder(scope.row)">
                  <el-icon><View /></el-icon>&nbsp;&nbsp;是
                </el-button>
              </template>
              <template v-else> 否 </template>
            </template>
          </el-table-column>
          <el-table-column label="退还数量" width="180" prop="RefundCount">
            <template v-slot="scope">
              <template v-if="scope.row.RefundCount > 0">
                {{ scope.row.RefundCount }}
              </template>
              <template v-else> -- </template>
            </template>
          </el-table-column>
          <el-table-column label="退还积分" width="180" prop="RefundBonus">
            <template v-slot="scope">
              <template v-if="scope.row.RefundBonus > 0">
                {{ scope.row.RefundBonus }}
              </template>
              <template v-else> -- </template>
            </template>
          </el-table-column>
          <el-table-column label="退还金额" width="180" prop="RefundAmount">
            <template v-slot="scope">
              <template v-if="scope.row.RefundAmount > 0">
                {{ scope.row.RefundAmount.toFixed(2) }}
              </template>
              <template v-else> -- </template>
            </template>
          </el-table-column>
          <el-table-column label="退还优惠" width="180" prop="DiscountMoney">
            <template v-slot="scope">
              <template v-if="scope.row.RefundDiscountMoney > 0"> {{ scope.row.RefundDiscountMoney.toFixed(2) }} </template>
              <template v-else-if="scope.row.RefundCount > 0"> {{ scope.row.DiscountMoney.toFixed(2) }} </template>
              <template v-else> -- </template>
            </template>
          </el-table-column>
          <el-table-column label="扣积分状态" width="100" prop="ReduceFeeStatusName" fixed="right">
            <template v-slot="scope">
              <template v-if="scope.row.ReduceFeeStatus == -1"> -- </template>
              <template v-else-if="scope.row.GiftPayType == 1 && scope.row.RealFee == 0"> -- </template>
              <template v-else>
                {{ scope.row.ReduceFeeStatusName }}
              </template>
            </template>
          </el-table-column>
          <el-table-column label="发券状态" width="100" prop="SendCouponStatusName" fixed="right">
            <template v-slot="scope">
              <template v-if="scope.row.ReduceFeeStatus == -1"> -- </template>
              <template v-else-if="scope.row.ExpressType == 0">
                {{ scope.row.SendCouponStatusName }}
              </template>
              <template v-else> -- </template>
            </template>
          </el-table-column>
          <el-table-column label="订单状态" width="100" prop="StatusName" fixed="right">
            <template v-slot="scope">
              <template v-if="scope.row.GiftPayType == 1 && scope.row.Status == 2"> 支付中 </template>
              <template v-else>
                {{ scope.row.StatusName }}
              </template>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" width="100" align="center">
            <template v-slot="scope">
              <template v-if="scope.row.ReduceFeeStatus == -1"> -- </template>
              <template v-else>
                <template v-if="scope.row.Status != 1">
                  <template v-if="scope.row.ReduceFeeStatus == 2">
                    <el-button link type="primary" size="small" @click="commonDeal(scope.row, 1)">
                      <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;手动处理 </el-button
                    ><br />
                  </template>
                  <template
                    v-if="
                      scope.row.ExpressType != 1 &&
                      scope.row.GiftPayType == 0 &&
                      scope.row.ReduceFeeStatus == 1 &&
                      (scope.row.DiscountCoreDeductStatus == 0 || scope.row.DiscountCoreDeductStatus == 2)
                    "
                  >
                    <template v-if="scope.row.SendCouponStatus == 0 || scope.row.SendCouponStatus == 2">
                      <el-button link type="primary" size="small" @click="reSendCoupon(scope.row)">
                        <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;补发券 </el-button
                      ><br />
                      <el-button link type="primary" size="small" @click="commonDeal(scope.row, 3)">
                        <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;手动处理 </el-button
                      ><br />
                    </template>
                  </template>
                  <template
                    v-if="
                      scope.row.ExpressType != 1 &&
                      scope.row.PayStatus == 2 &&
                      (scope.row.DiscountCoreDeductStatus == 0 || scope.row.DiscountCoreDeductStatus == 2)
                    "
                  >
                    <template v-if="scope.row.SendCouponStatus == 0 || scope.row.SendCouponStatus == 2">
                      <el-button link type="primary" size="small" @click="reSendCoupon(scope.row)">
                        <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;补发券 </el-button
                      ><br />
                      <el-button link type="primary" size="small" @click="commonDeal(scope.row, 3)">
                        <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;手动处理 </el-button
                      ><br />
                    </template>
                    <template v-else>
                      <el-button link type="primary" size="small" @click="commonDeal(scope.row, 2)">
                        <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;手动处理 </el-button
                      ><br />
                    </template>
                  </template>
                </template>
                <template
                  v-else-if="scope.row.Status == 1 && scope.row.SendCouponStatus == 4 && (scope.row.CouponList == null || scope.row.CouponList.Count == 0)"
                >
                  <el-button link type="primary" size="small" @click="reSendCoupon(scope.row)">
                    <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;补发券 </el-button
                  ><br />
                  <el-button link type="primary" size="small" @click="commonDeal(scope.row, 3)">
                    <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;手动处理 </el-button
                  ><br />
                </template>
                <template v-if="scope.row.Status == 1 && scope.row.ShipStatus == 1 && !scope.row.IsHasRefund">
                  <el-button link type="primary" size="small" @click="ship(scope.row)">
                    <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;确认发货 </el-button
                  ><br />
                </template>
                <el-button link type="primary" size="small" @click="showLog(scope.row)">
                  <el-icon><View /></el-icon>&nbsp;&nbsp;查看日志 </el-button
                ><br />
                <el-button link type="primary" size="small" @click="showUpdateRemarks(scope.row)">
                  <el-icon v-if="scope.row.Remarks"><View /></el-icon> <el-icon v-else><MagicStick /></el-icon>&nbsp;&nbsp;{{
                    scope.row.Remarks ? '查看备注' : '备注'
                  }}</el-button
                ><br />
              </template>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
      <!--日志-->
      <el-dialog v-model="IsShowLog" title="日志详情" width="60%">
        <el-table :data="logData.Logs" stripe>
          <el-table-column prop="OperationDesc" label="说明" />
          <el-table-column prop="ThirdLog" label="日志" width="180" />
          <el-table-column prop="OperatorId" label="操作人" width="180" v-if="logData.IsMpBackground"> </el-table-column>
          <el-table-column prop="Operator" label="操作人姓名" width="180" v-if="logData.IsMpBackground"> </el-table-column>
          <el-table-column prop="UID" label="UID" width="180" v-if="!logData.IsMpBackground">
            <template v-slot="scope">
              {{ scope.row.Status == 33 ? scope.row.OperatorId : scope.row.UID }}
            </template>
          </el-table-column>
          <el-table-column prop="UserName" label="姓名（昵称）" width="180" v-if="!logData.IsMpBackground">
            <template v-slot="scope">
              {{ scope.row.Status == 33 ? scope.row.Operator : scope.row.UserName }}
            </template>
          </el-table-column>
          <el-table-column prop="CreateTime" label="时间" width="180" />
        </el-table>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowLog = !IsShowLog">取消</el-button>
          </span>
        </template>
      </el-dialog>
      <!--修改金额-->
      <el-dialog v-model="IsShowShip" title="提示" width="800px" @close="resetForm(shipFormDataRef)" v-if="IsShowShip">
        <el-form ref="shipFormDataRef" :model="shipFormData" label-width="100px">
          <el-form-item label="" label-width="0"> 请在下方输入发货信息： </el-form-item>
          <el-form-item label="快递公司：" prop="ExpressCode" :rules="[{ required: true, message: '请选择快递公司', trigger: 'blur' }]">
            <el-select v-model="shipFormData.ExpressCode" style="width: 500px" filterable placeholder="请选择快递公司">
              <el-option v-for="item in expressCompanys" :key="item.CompanyCode" :label="item.CompanyName" :value="item.CompanyCode" />
            </el-select>
          </el-form-item>
          <el-form-item label="运单号：" prop="TrackingNumber" :rules="[{ required: true, message: '请填写运单号', trigger: 'blur' }]">
            <el-input v-model="shipFormData.TrackingNumber" style="width: 500px" />
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowShip = !IsShowShip">取消</el-button>
            <el-button type="primary" @click="doShip(shipFormDataRef)">确认</el-button>
          </span>
        </template>
      </el-dialog>

      <!--修改金额-->
      <el-dialog v-model="IsMessageTips" :title="changeOrderFormData.Title" width="800px" @close="resetForm(changeOrderFormDataRef)" v-if="IsMessageTips">
        <el-form ref="changeOrderFormDataRef" :model="changeOrderFormData" label-width="0">
          <el-form-item label="" label-width="0" :style="'color:' + (changeOrderFormData.color ? changeOrderFormData.color : '#000')">
            {{ changeOrderFormData.ContentTxt }}</el-form-item
          >
          <el-form-item label="" prop="OpVal" :rules="[{ required: true, message: '请选择', trigger: 'blur' }]" v-if="changeOrderFormData.OpType == 1">
            <el-radio-group v-model="changeOrderFormData.OpVal">
              <el-radio :value="0">标记为未扣积分</el-radio>
              <el-radio :value="1">标记为已退积分</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item
            label=""
            prop="OpVal"
            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]"
            v-if="changeOrderFormData.OpType == 2 || changeOrderFormData.OpType == 3"
          >
            <el-radio-group v-model="changeOrderFormData.OpVal">
              <el-radio :value="0">标记为已发券</el-radio>
              <el-radio :value="1">标记为已退积分</el-radio>
            </el-radio-group>
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsMessageTips = !IsMessageTips">取消</el-button>
            <el-button type="primary" @click="doOrderUpdate(changeOrderFormDataRef)">确认</el-button>
          </span>
        </template>
      </el-dialog>
      <!--修改备注-->
      <el-dialog
        v-model="IsShowUpdateRemarks"
        title=""
        width="800px"
        @close="resetForm(updateRemarksFormDataRef)"
        v-if="IsShowUpdateRemarks"
        :show-close="false"
        :close-on-click-modal="false"
        :close-on-press-escape="false"
      >
        <el-form ref="updateRemarksFormDataRef" :model="updateRemarksFormData" label-width="100px">
          <el-form-item label="" label-width="0"> 请输入订单备注： </el-form-item>
          <el-form-item label="" prop="Remarks" label-width="0">
            <el-input v-model="updateRemarksFormData.Remarks" :rows="5" :maxlength="50" type="textarea"></el-input>
            <span style="display: inline-block; width: 100%; text-align: right"> 限50个字</span>
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowUpdateRemarks = !IsShowUpdateRemarks">取消</el-button>
            <el-button type="primary" @click="doUpdateRemarks(updateRemarksFormDataRef)">保存</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getOrderPageList, recordExport, getLogByOrderId, confirmSend, updateGiftOrder, updateRemarks } from '@/api/order'
import { getGiftCategoryListByMallID } from '@/api/category'
import { getExpressCompanys } from '@/api/expressCompanys'
import customDateTime from '@/components/customDateTime/index.vue'
import config from '@/utils/config'
import store from '@/store'
import moment from 'moment'
interface Category {
  ID: string | number
  Name: string
}
const components = {
  customDateTime,
}
const use_Router = useRouter()
const route = useRoute()
const changeRankFormDataRef = ref<FormInstance>()
const changeStockFormDataRef = ref<FormInstance>()
const changeBonusFormDataRef = ref<FormInstance>()
const changePayMoneyFormDataRef = ref<FormInstance>()
const shipFormDataRef = ref<FormInstance>()
const changeOrderFormDataRef = ref<FormInstance>()
const updateRemarksFormDataRef = ref<FormInstance>()
let mallId: number = store.getters.mallId
const expressCompanys = ref([])
let categorys: any = ref<Category[]>([])
let IsShowChangeRank = ref(false)
let IsShowChangeStock = ref(false)
let IsShowChangeBonus = ref(false)
let IsShowChangePayMoney = ref(false)
let IsShowShip = ref(false)
let IsMessageTips = ref(false)
let IsShowUpdateRemarks = ref(false)
const end = new Date()
const start = new Date()
end.setTime(end.getTime() + 3600 * 1000 * 24)
start.setTime(start.getTime() - 3600 * 1000 * 24 * 30)

const endStr = moment(end).format('YYYY-MM-DD')

const startStr = moment(start).format('YYYY-MM-DD')

const searchForm = reactive({
  StartTime: startStr, // 或者null
  EndTime: endStr, // 或者null
  SendCouponStatus: '',
  OrderStatus: '',
  ReduceFeeStatus: '',
  SortBy: '',
  SortDirection: '',
  GiftType: '',
  PayType: '',
  Keyword: '',
  CateName: '',
  Status: '',
  IsMPGift: '',
  GiftCategoryID: '',
  GID: route.query.giftId,
})
let changeRankFormData = reactive({
  Name: '', // 或者null
  OrderRank: undefined,
})

let changeStockFormData = reactive({
  Name: '', // 或者null
  CouponCount: undefined, // 或者null
  UpdateCouponCount: undefined,
})

let changeBonusFormData = reactive({
  Name: '', // 或者null
  Bonus: undefined, // 或者null
  UpdateBonus: undefined,
})

let changePayMoneyFormData = reactive({
  Name: '', // 或者null
  PayMoney: undefined, // 或者null
  UpdatePayMoney: undefined,
})

let shipFormData = reactive({
  ID: '', // 或者null
  ExpressCode: '', // 或者null
  CompanyName: '',
  TrackingNumber: '',
})
let updateRemarksFormData = reactive({
  ID: '', // 或者null
  Remarks: '',
})
let changeOrderFormData = reactive({
  ID: '', // 或者null
  ContentTxt: '', // 或者null
  Title: '',
  OpType: undefined,
  OpVal: 0,
  color: undefined,
})
const showModel = ref(false)
const rowId: any = ref('')
const IsShowLog = ref(false)
let logData = ref({
  IsMpBackground: false,
  Logs: [],
})
let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  loading: true,
})
const showUpdateRemarks = (row: any) => {
  Object.assign(updateRemarksFormData, {
    ID: row.ID, // 或者null
    Remarks: row.Remarks, // 或者null
  })
  IsShowUpdateRemarks.value = true
}
const doUpdateRemarks = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid: any, fields: any) => {
    if (valid) {
      let res: any = await updateRemarks({ ...updateRemarksFormData, MallID: mallId })
      if (res.m == 1) {
        getData()
        IsShowUpdateRemarks.value = false
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}
//刷新
const refreshData = () => {
  Object.assign(tableData, {
    pageIndex: 1,
    pageSize: 10,
  })
  getData()
}
const ship = (row: any) => {
  Object.assign(shipFormData, {
    ID: row.ID, // 或者null
    ExpressCode: '', // 或者null
    CompanyName: '',
    TrackingNumber: '',
  })
  IsShowShip.value = true
}

const doShip = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid: any, fields: any) => {
    if (valid) {
      var company: any = expressCompanys.value.find((item: any) => item.CompanyCode == shipFormData.ExpressCode)
      if (!company) {
        ElMessage.error('请选择快递公司')
        return
      }
      let res: any = await confirmSend({ ...shipFormData, ExpressName: company.CompanyName, MallID: mallId })
      if (res.m == 1) {
        getData()
        IsShowShip.value = false
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}
//获取数据
const getData = async () => {
  Object.assign(shipFormData, {
    loading: true,
  })
  const res: any = await getOrderPageList({
    MallID: mallId,
    PageIndex: tableData.pageIndex,
    PageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.m === 1) {
    const result = res.d ? res.d : []
    Object.assign(tableData, {
      data: result,
      totalCount: res.c ? res.c : 0,
      loading: false,
    })
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
      loading: false,
    })
  }
}
const exportData = async () => {
  const res: any = await recordExport({
    MallID: mallId,
    PageIndex: tableData.pageIndex,
    PageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.m) {
    goExportExcelList('已成功加入下载列表', '', 3000, () => {
      window.open(`${config.baseUrl}/Export/ExportExcelList?mallID=${mallId}&groupID=6`)
    })
  } else {
    ElMessage.error(res.e || '操作失败')
  }
}
// 显示 MessageBox 并设置自动关闭
const goExportExcelList = (message: any, title: any, duration: any, callback: Function) => {
  ElMessage({
    message: message,
    type: 'success',
  })

  // 设置定时器，在指定的 duration 时间后调用实例的 close 方法关闭对话框
  setTimeout(() => {
    callback()
  }, duration)
}
//点击查询
const submitForm = () => {
  getData()
}

//排序
const handleSortChange = (data: any) => {
  var prop = data.prop
  var order = data.order
  if (order == 'descending') {
    order = 'desc'
  } else if (order == 'ascending') {
    order = 'asc'
  }
  ;(searchForm.SortBy = prop), (searchForm.SortDirection = order), (tableData.pageIndex = 1)
  tableData.pageSize = 10
  getData()
}

// 翻页
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const resetForm = (formEl: any) => {
  if (!formEl) return
  formEl.resetFields()
}
//获取状态的样式
const getStatusExtCss = (statusExt: number) => {
  if (statusExt == 0) {
    return 'label-warning'
  } else if (statusExt > 0) {
    return 'label-success'
  } else {
    return 'label-danger'
  }
}
//变更权重
const changeRank = (row: any) => {
  Object.assign(changeRankFormData, { ...row })
  IsShowChangeRank.value = true
}

const doChangeRank = async (row: any) => {
  //updateGiftRank, updateGiftStock, updateGiftBonus, updateGiftMoney
  let res: any = await updateGiftRank({ ...changeRankFormData, Count: changeRankFormData.OrderRank })
  if (res.m == 1) {
    getData()
    IsShowChangeRank.value = false
  } else {
    ElMessage.error(res.e || '网络异常，请稍后重试')
  }
}

//变更库存
const changeStock = (row: any) => {
  Object.assign(changeStockFormData, { ...row, UpdateCouponCount: undefined })
  IsShowChangeStock.value = true
}

const doChangeStock = async (row: any) => {
  let res: any = await updateGiftStock({ ...changeStockFormData, Count: changeStockFormData.UpdateCouponCount })
  if (res.m == 1) {
    getData()
    IsShowChangeStock.value = false
  } else {
    ElMessage.error(res.e || '网络异常，请稍后重试')
  }
}

//变更积分
const changeBonus = (row: any) => {
  Object.assign(changeBonusFormData, { ...row, UpdateBonus: undefined })
  IsShowChangeBonus.value = true
}

const doChangeBonus = async (row: any) => {
  let res: any = await updateGiftBonus({ ...changeBonusFormData, Bonus: changeBonusFormData.UpdateBonus })
  if (res.m == 1) {
    getData()
    IsShowChangeBonus.value = false
  } else {
    ElMessage.error(res.e || '网络异常，请稍后重试')
  }
}

//变更积分
const changePayMoney = (row: any) => {
  console.log(row)
  Object.assign(changePayMoneyFormData, { ...row, UpdatePayMoney: undefined })
  IsShowChangePayMoney.value = true
}

const doChangePayMoney = async (row: any) => {
  let res: any = await updateGiftMoney({ ...changePayMoneyFormData, Money: changePayMoneyFormData.UpdatePayMoney })
  if (res.m == 1) {
    getData()
    IsShowChangePayMoney.value = false
  } else {
    ElMessage.error(res.e || '网络异常，请稍后重试')
  }
}

const doUpdateStatus = (row: any, status: number) => {
  var message = ''
  switch (status) {
    case -1:
      message = '确认要删除此礼品吗？'
      break
    case 0:
      message = '确认要冻结此礼品吗？'
      break
    case 1:
      message = '确认要启用该礼品吗？'
      break
    default:
      break
  }
  if (!message) {
    ElMessage.error('参数异常')
    return
  }
  ElMessageBox.confirm(message, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(async () => {
      let res: any = await updateStatus({ ...row, Status: status })
      if (res.m == 1) {
        getData()
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
      }
    })
    .catch(() => {})
}
const gotoRefundOrder = (row: any) => {
  const url = use_Router.resolve({
    path: '/a/gift/RefundOrder/List',
    query: {
      mallId: mallId,
      orderNo: row.OrderNo,
    },
  }).href
  window.open(url, '_blank')
}
const showLog = async (row: any) => {
  const res: any = await getLogByOrderId({
    MallID: mallId,
    ID: row.ID,
  })
  if (res.m === 1) {
    const result = res.d
      ? res.d
      : {
          IsMpBackground: false,
          Logs: [],
        }
    logData.value = result
  } else {
    logData.value = {
      IsMpBackground: false,
      Logs: [],
    }
  }
  IsShowLog.value = true
}
const commonDeal = (row: any, type: number) => {
  var msg =
    '请务必确认是否已发券，若实际未发券，则根据客户意愿进行后台发券或者在CRM平台退积分，然后再标记为已发券或已退积分；若实际已发券，则直接标记为已发券；'
  if (type == 1) {
    msg = '请务必在CRM平台确认是否已扣积分，若实际未扣积分，则直接标记为未扣积分；若实际已扣积分，则需要在CRM平台退还积分，然后再标记为已退积分。'
    Object.assign(changeOrderFormData, {
      ID: row.ID, // 或者null
      Title: '手动处理',
      ContentTxt: msg, // 或者null
      OpType: 1,
      OpVal: 0,
      color: 'red',
    })
  } else if (type == 2) {
    Object.assign(changeOrderFormData, {
      ID: row.ID, // 或者null
      Title: '手动处理',
      ContentTxt: msg, // 或者null
      OpType: 2,
      OpVal: 0,
      color: 'red',
    })
  } else if (type == 3) {
    msg = '若补发券仍未成功，则根据客户意愿进行后台发券或者在CRM平台退积分,然后再标记成已发券或者已退积分。'
    Object.assign(changeOrderFormData, {
      ID: row.ID, // 或者null
      Title: '手动处理',
      ContentTxt: msg, // 或者null
      OpType: 2,
      OpVal: 0,
      color: 'red',
    })
  } else {
    ElMessage.error('参数异常')
    return
  }
  IsMessageTips.value = true
}
const reSendCoupon = (row: any) => {
  var msg = '确认要补发券吗？'
  Object.assign(changeOrderFormData, {
    ID: row.ID, // 或者null
    Title: '手动处理',
    ContentTxt: msg, // 或者null
    OpType: 4,
    OpVal: 0,
    color: undefined,
  })
  IsMessageTips.value = true
}
const doOrderUpdate = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid: any, fields: any) => {
    if (valid) {
      let res: any = await updateGiftOrder({ ...changeOrderFormData, MallID: mallId })
      if (res.m == 1) {
        getData()
        IsMessageTips.value = false
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}
onMounted(async () => {
  getData()
  const res: any = await getGiftCategoryListByMallID({ MallID: mallId })
  if (res.m == 1 && res.d) {
    categorys.value = res.d
  }
  const companysRes: any = await getExpressCompanys({ MallID: mallId })
  if (companysRes.m == 1 && companysRes.d) {
    expressCompanys.value = companysRes.d
  }
})
</script>
<style lang="scss" scoped>
.label-info {
  background-color: #5bc0de;
}
.label-warning {
  background-color: #f0ad4e;
}
.label-danger {
  background-color: #dfba49;
}
.label-success {
  background-color: #5cb85c;
}
</style>
