<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg_row_content">
          <div class="mg_row_head">订单信息</div>
          <div class="mr_item">客户：[{{ formData.mallId }}]{{ formData.mallName }}</div>
          <div class="mr_item">主订单编号：{{ formData.orderNo }}</div>
          <div class="mr_item" v-if="!isTrial && !isGive && !isRepair">签约方式：{{ signTypeOptions[formData.signType] }}</div>
          <div class="mr_item">订单提交时间：{{ formData.applyTime }}</div>
          <div class="mr_item">客户主责区域：{{ formData.signArea }}</div>
          <div class="mr_item">订单提交人：{{ formData.applyName }}</div>
          <div class="mr_item">运营区域：{{ formData.optArea }}</div>
          <div class="mr_item">订单总额：{{ formData.totalAmount }}</div>
          <div class="mr_item">运营经理：{{ formData.custManager }}</div>
          <div class="mr_item" v-if="isTrial || isGive">试用原因：{{ formData.otherReason }}</div>
          <div class="mr_item" v-if="!isNoContract && !isAdditional">订单备注：{{ formData.remark }}</div>
          <div class="mr_item" v-if="isNoContract">无合同开通说明：{{ formData.noContractDesc }}</div>
          <div class="mr_item" v-if="isAdditional">补录备注：{{ formData.remark }}</div>
        </div>
        <el-form ref="formRef">
          <el-form-item label="录入京东集团确收信息" v-if="(isSign || isAdditional || isRepair) && formData.pmsJDConfirmList.length > 0">
            <div class="c_box jd">
              <div class="c_bg jd">
                <div class="c_item">
                  <el-form-item label="pa项目编码：" class="c_item_mar" label-width="117px">
                    <el-text v-if="formData.pmsJDConfirmList.length > 0" class="wd-break">{{ formData.pmsJDConfirmList[0].paCode }}</el-text>
                  </el-form-item>
                  <el-form-item label="子项目编码：" class="c_item_mar" label-width="117px">
                    <el-text v-if="formData.pmsJDConfirmList.length > 0" class="wd-break">{{ formData.pmsJDConfirmList[0].itemCode }}</el-text>
                  </el-form-item>
                  <el-form-item label="COA项目段：" class="c_item_mar" label-width="117px">
                    <el-text v-if="formData.pmsJDConfirmList.length > 0" class="wd-break">{{ formData.pmsJDConfirmList[0].coaStage }}</el-text>
                  </el-form-item>
                  <el-form-item label="履约客商：" class="c_item_mar" label-width="117px">
                    <el-text v-if="formData.pmsJDConfirmList.length > 0" class="wd-break">{{ formData.pmsJDConfirmList[0].agreementCustom }}</el-text>
                  </el-form-item>
                  <el-form-item label="星汇项目编码：" class="c_item_mar" label-width="117px">
                    <el-text v-if="formData.pmsJDConfirmList.length > 0" class="wd-break">{{ formData.pmsJDConfirmList[0].xinghuiCode }}</el-text>
                  </el-form-item>
                  <el-form-item label="收款编号：" label-width="117px">
                    <el-text v-if="formData.pmsJDConfirmList.length > 0" class="wd-break">{{ formData.pmsJDConfirmList[0].payCode }}</el-text>
                  </el-form-item>
                </div>
              </div>
            </div>
          </el-form-item>
          <div class="mg_row_content" v-if="formData?.contractList?.length">
            <div class="mg_row_head">合同信息</div>
            <div class="mg_row_scroll">
              <div class="mg_row_scroll_ul">
                <div class="mg_row_scroll_li" v-for="(item, index) in formData.contractList" :key="index">
                  <div class="rsl_descriptions_item">
                    <label>合同名称：</label>
                    <span>{{ item.contractName }}</span>
                  </div>
                  <div class="rsl_descriptions_item">
                    <label>合同编号：</label>
                    <span>{{ item.contractNo }}</span>
                  </div>
                  <div class="rsl_descriptions_item">
                    <label>合同附件：</label>
                    <el-button type="text" :icon="Link" link v-if="item.fileList.length" @click="downloadFiles(item.fileList)"
                      >下载{{ item.fileList.length }}份合同附件</el-button
                    >
                  </div>
                  <div class="rsl_descriptions_item">
                    <label>甲方合同主体：</label>
                    <span>{{ item.partyFirstList?.length ? item.partyFirstList.map((m) => m.name).join(';') : '暂无' }}</span>
                  </div>
                  <div class="rsl_descriptions_item">
                    <label>乙方合同主体：</label>
                    <span>{{ item.partySecondName }}</span>
                  </div>
                  <div class="rsl_descriptions_item">
                    <label>合同金额：</label>
                    <span>{{ item.contractDecimal }}（元）</span>
                  </div>
                  <div class="rsl_descriptions_item">
                    <label>合同周期：</label>
                    <span>{{ item.startTime }} - {{ item.endTime }}</span>
                  </div>
                  <div class="rsl_descriptions_item">
                    <label>实际签约时间：</label>
                    <span>{{ item.signTime }}</span>
                  </div>
                  <div class="rsl_descriptions_item">
                    <label style="width: 60%">合同已关联产品子订单充值总额：</label>
                    <span>{{ item.relateAmount }}（元）</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
          <template v-if="table.firstData.length">
            <el-form-item label="首签产品清单"></el-form-item>
            <div class="table_lay">
              <el-table :data="table.firstData">
                <el-table-column type="index" width="80" label="序号" />
                <el-table-column prop="prodName" width="200" label="产品" />
                <el-table-column width="250" label="产品子订单期望周期">
                  <template v-slot="scope">
                    <el-text>{{ scope.row.startTime }} 至 {{ scope.row.endTime }}</el-text>
                  </template>
                </el-table-column>
                <el-table-column prop="chargeAmount" width="200" label="本次充值金额（元）" />
                <el-table-column prop="unitPrice" width="250" label="本单期望单次调用结算价（元）" />
                <el-table-column prop="chargeCount" width="200" label="预计充值抵扣点数（点）" />
                <el-table-column prop="applyCreditCount" width="250" label="申请信用额度抵扣点数（点）" />
                <el-table-column label="操作" width="120" fixed="right">
                  <template #default="scope">
                    <el-button type="text" size="small" :disabled="isReadOnly" @click="productEdit('firstData', scope.$index)">编辑</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </template>
          <template v-if="table.renewData.length">
            <el-form-item label="续费产品清单" style="width: 100%">
              <el-text class="mx-1 red-text"
                >将在订单确认收款时重新实时判断本产品是否存在欠费，若客户使用本产品存在信用额度欠费，则在订单确认收款时扣减实时欠费金额后再计算本次充值可抵扣点数，以订单确认收款时实际充值点数为准。</el-text
              >
            </el-form-item>
            <div class="table_lay">
              <el-table :data="table.renewData">
                <el-table-column type="index" width="80" label="序号" />
                <el-table-column prop="prodName" width="200" label="产品" />
                <el-table-column width="250" label="产品子订单期望周期">
                  <template v-slot="scope">
                    <el-text>{{ scope.row.startTime }} 至 {{ scope.row.endTime }}</el-text>
                  </template>
                </el-table-column>
                <el-table-column prop="chargeAmount" width="200" label="本次充值金额（元）" />
                <el-table-column prop="unitPrice" width="250" label="本单期望单次调用结算价（元）" />
                <el-table-column prop="chargeCount" width="200" label="预计充值抵扣点数（点）" />
                <el-table-column width="250" label="此刻是否欠费">
                  <template v-slot="scope">
                    <span v-if="scope.row.isNeedReBack">是</span>
                    <span v-else>否</span>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="120" fixed="right">
                  <template #default="scope">
                    <el-button type="text" size="small" :disabled="isReadOnly" @click="productEdit('renewData', scope.$index)">编辑</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </template>
          <template v-if="table.trialData.length">
            <el-form-item label="试用产品清单"></el-form-item>
            <div class="table_lay">
              <el-table :data="table.trialData">
                <el-table-column type="index" width="80" label="序号" />
                <el-table-column prop="prodName" width="200" label="产品" />
                <el-table-column width="250" label="产品子订单期望周期">
                  <template v-slot="scope">
                    <el-text>{{ scope.row.startTime }} 至 {{ scope.row.endTime }}</el-text>
                  </template>
                </el-table-column>
                <el-table-column width="250" label="是否首次试用">
                  <template v-slot="scope">
                    <span v-if="scope.row.isFirst == 1">是</span>
                    <span v-else-if="scope.row.isFirst == 0">否</span>
                  </template>
                </el-table-column>
                <el-table-column prop="chargeAmount" width="200" label="本次充值金额（元）" />
                <el-table-column prop="unitPrice" width="250" label="本单期望单次调用结算价（元）" />
                <el-table-column prop="chargeCount" width="250" label="预计充值抵扣点数（点）" />
                <el-table-column label="操作" width="80" fixed="right">
                  <template #default="scope">
                    <el-button type="text" size="small" :disabled="isReadOnly" @click="productEdit('trialData', scope.$index)">编辑</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </template>
          <template v-if="table.giveData.length">
            <el-form-item label="赠送充值产品清单"></el-form-item>
            <div class="table_lay">
              <el-table :data="table.giveData">
                <el-table-column type="index" width="80" label="序号" />
                <el-table-column prop="prodName" width="200" label="产品" />
                <el-table-column width="250" label="产品子订单期望周期">
                  <template v-slot="scope">
                    <el-text>{{ scope.row.startTime }} 至 {{ scope.row.endTime }}</el-text>
                  </template>
                </el-table-column>
                <el-table-column prop="chargeAmount" width="250" label="本次充值金额（元）" />
                <el-table-column prop="unitPrice" width="300" label="本单期望单次调用结算价（元）" />
                <el-table-column prop="chargeCount" width="300" label="预计充值抵扣点数（点）" />
                <el-table-column label="操作" width="80" fixed="right">
                  <template #default="scope">
                    <el-button type="text" size="small" :disabled="isReadOnly" @click="productEdit('giveData', scope.$index)">编辑</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </template>
          <template v-if="table.repairData.length">
            <el-form-item label="补缴充值产品清单" style="width: 100%">
              <!-- <el-text class="mx-1 red-text">若补缴后仍因实时调用而存在欠费则需要继续补缴</el-text> -->
            </el-form-item>
            <div class="table_lay">
              <el-table :data="table.repairData">
                <el-table-column type="index" width="80" label="序号" />
                <el-table-column prop="prodName" width="300" label="产品" />
                <el-table-column prop="needReBackAmount" width="580" :label="nowStr + '欠费金额（元）'" />
                <el-table-column prop="chargeAmount" width="500" label="本次补缴（元）" />
                <el-table-column label="操作" width="80" fixed="right">
                  <template #default="scope">
                    <el-button type="text" size="small" :disabled="isReadOnly" @click="productEdit('repairData', scope.$index)">编辑</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </template>
          <el-form-item label="预计签约时间" prop="preSignTime" v-if="isNoContract">
            <el-date-picker v-model="preSignTime" type="datetime" placeholder="请选择时间" value-format="YYYY-MM-DD HH:mm:ss" :disabled="isReadOnly" />
          </el-form-item>
          <el-form-item label="" label-width="500px" v-if="!isReadOnly">
            <el-button type="primary" @click="orderApprove(2)">审批通过</el-button>
            <el-button type="primary" @click="rejectDialogVisible = true">驳回</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
    <el-dialog v-model="addDialogVisible" title="编辑" width="40%" @close="productCancel">
      <el-form :model="productForm" ref="productFormRef" :rules="productRules" class="order-form">
        <el-form-item label="选择产品" prop="productData" label-width="230px">
          <el-select v-model="productForm.productData" @change="changeProduct" value-key="id" placeholder="请选择" filterable style="width: 100%">
            <el-option v-for="item in productBirList" :key="item.id" :label="item.name" :value="item" />
          </el-select>
        </el-form-item>
        <template v-if="!isRepair">
          <el-form-item label="产品子订单期望有效期" prop="productTime" label-width="230px">
            <el-date-picker
              v-model="productForm.productTime"
              @change="changeProductTime"
              type="daterange"
              range-separator="-"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="YYYY-MM-DD HH:mm:ss"
              :default-time="defaultTimeRange"
              style="width: 100%"
            />
          </el-form-item>
          <el-form-item label="" label-width="230px" style="margin: -10px 0 0">
            <el-text class="mx-1 red-text s">注：子订单过期后本订单剩余未使用抵扣点数将失效</el-text>
          </el-form-item>
          <el-form-item label="是否首签" label-width="230px" v-if="isSign || isNoContract">
            <el-text>{{ productForm.isFirst == 1 ? '是' : '否' }}</el-text>
          </el-form-item>
          <el-form-item label="是否首次试用" label-width="230px" v-if="isTrial">
            <el-text>{{ productForm.isFirst == 1 ? '是' : '否' }}</el-text>
          </el-form-item>
          <el-form-item :label="`本次充值${isTrial || isGive ? '免费' : ''}金额(元)`" prop="chargeAmount" label-width="230px">
            <el-input-number
              v-model="productForm.chargeAmount"
              :precision="2"
              placeholder="请输入充值金额"
              :controls="false"
              :min="0.01"
              :max="200000"
              style="width: 100%"
            />
          </el-form-item>
          <el-form-item label="本单期望抵扣点数结算价单价(元)" prop="unitPrice" label-width="230px">
            <el-input-number
              v-model="productForm.unitPrice"
              :precision="4"
              placeholder="请输入单价"
              :controls="false"
              :min="0.0001"
              :max="10000"
              style="width: 100%"
            />
          </el-form-item>
          <el-form-item :label="`预计充值${isTrial || isGive ? '免费' : ''}抵扣点数(点)`" label-width="230px">
            <el-text v-if="productForm.chargeAmount && productForm.unitPrice">{{ Math.ceil(productForm.chargeAmount / productForm.unitPrice) }}</el-text>
          </el-form-item>
          <el-form-item label="申请信用额度抵扣点数(点)" prop="applyCreditCount" label-width="230px" v-if="isSign || isNoContract">
            <el-input-number
              v-model="productForm.applyCreditCount"
              placeholder="请输入抵扣点数"
              :controls="false"
              :min="0"
              :max="99999999"
              style="width: 100%"
            />
          </el-form-item>
          <el-form-item label="此刻是否欠费" label-width="230px" v-if="(isSign || isNoContract) && productForm.isFirst == 0">
            <el-text>{{ productForm.isNeedReBack ? '是' : '否' }}</el-text>
          </el-form-item>
          <el-form-item label="" label-width="230px" style="margin-top: -10px" v-if="isSign || isNoContract">
            <el-text class="mx-1 red-text s"
              >注：将在订单确认收款时重新实时判断本产品是否存在欠费，若客户使用本产品存在信用额度欠费，则在订单确认收款时扣减实时欠费金额后再计算本次充值可抵扣点数，以订单确认收款时实际充值点数为准。</el-text
            >
          </el-form-item>
        </template>
        <template v-else>
          <el-form-item label="欠费金额(元)" prop="contractName" label-width="230px">
            <el-text>{{ productForm.needReBackAmount }}</el-text>
          </el-form-item>
          <el-form-item label="" prop="contractName" label-width="230px" style="margin-top: -20px">
            <el-text class="mx-1 red-text">{{ nowStr }}</el-text>
          </el-form-item>
          <el-form-item label="本次补缴金额(元)" prop="chargeAmount" label-width="230px">
            <el-input-number
              v-model="productForm.chargeAmount"
              :precision="2"
              placeholder="请输入补缴金额"
              :controls="false"
              :min="0.01"
              :max="productForm.needReBackAmount"
              style="width: 100%"
            />
          </el-form-item>
          <el-form-item label="" prop="contractName" label-width="230px" style="margin-top: -20px">
            <el-text class="mx-1 red-text s">注：需小于等于欠费金额</el-text>
          </el-form-item>
        </template>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="productCancel">取消</el-button>
          <el-button type="primary" :disabled="btDisable" @click="productAdd(productFormRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog v-model="rejectDialogVisible" title="驳回" width="20%">
      <el-input type="textarea" v-model="rejectDesc" :rows="6" placeholder="填写驳回原因" clearable maxlength="150" show-word-limit></el-input>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="rejectDialogVisible = false">取消</el-button>
          <el-button type="primary" @click="reject">确定驳回</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { useRoute, useRouter } from 'vue-router'
import { reactive, onMounted, ref } from 'vue'
import { Link } from '@element-plus/icons-vue'
import { downloadFile } from '@/utils/download'
import { orderGet, chargeCheck, approve, apContract } from '@/api/charge'
import { getProductBirList } from '@/api/order/product'
import { dateFormat } from '@/utils/common'
import { ElMessage } from 'element-plus'

const route = useRoute()
const router = useRouter()
const isSign = route.query.d === 'sign' // 付费充值审批-双签
const isNoContract = route.query.d === 'nocontract' // 付费充值审批-无合同
const isAdditional = route.query.d === 'additional' // 无合同补录审批
const isTrial = route.query.d === 'trial' // 试用充值订单审批
const isGive = route.query.d === 'give' // 赠送充值订单审批
const isRepair = route.query.d === 'repair' // 补缴充值订单审批
const isReadOnly = route.query.a === '1' //查看详情
const nowStr = ref('')
const addDialogVisible = ref(false)
const rejectDialogVisible = ref(false)
const rejectDesc = ref('')
const preSignTime = ref('')
const btDisable = ref(false)
const formData = reactive({
  pmsJDConfirmList: [{}],
})
const productBirList = ref([])
const productEditIndex = ref(0)
const table = reactive({
  firstData: [],
  renewData: [],
  trialData: [],
  giveData: [],
  repairData: [],
})

const editTableType = ref('')
const checkData: any = ref()
const productFormRef = ref()
const productForm = reactive({
  id: '',
  isFirst: 0,
  isNeedReBack: '',
  mallId: '',
  mallName: '',
  pmsOrderId: '',
  prodCode: '',
  prodId: '',
  prodName: '',
  startTime: '',
  unitPrice: 0,
  applyCreditCount: 0,
  approveEdit: '',
  chargeAmount: 0,
  chargeCount: '',
  endTime: '',
  needReBackAmount: '',
  productTime: [],
  productData: '',
})
const productRules = reactive({
  productData: [{ required: true, trigger: 'blur', message: '请选择产品' }],
  productTime: [{ required: true, trigger: 'change', message: '请选择产品子订单期望有效期' }],
  chargeAmount: [{ required: true, trigger: 'blur', message: isRepair ? '请填写补缴金额' : '请填写充值金额' }],
  unitPrice: [{ required: true, trigger: 'blur', message: '请填写结算价单价' }],
  applyCreditCount: [{ required: true, trigger: 'blur', message: '请填写抵扣点数' }],
})
const signTypeOptions: any = {
  1: '双签',
  2: '无合同',
}
const downloadFiles = (files) => {
  if (files && files.length) {
    files.forEach((f) => {
      const { url, name } = f
      downloadFile(url, name)
    })
  }
}
const chargeOrderGet = async () => {
  const id = route.query.id
  if (!id) return
  const res: any = await orderGet({ id })
  if (res.d.bizCode === 1) {
    const _data: any = res.d?.data || {}
    if (_data) {
      if (_data.orderItemList) {
        _data.orderItemList.forEach((ele) => {
          if (ele.checkTime) {
            nowStr.value = `截至${dateFormat(ele.checkTime, 'yyyy年MM月dd日 HH时mm分ss秒')}`
          }
          let productTime = []
          if (ele.startTime && ele.endTime) {
            productTime = [ele.startTime, ele.endTime]
          }
          let productData = {}
          if (ele.prodId) {
            productData.id = ele.prodId
            productData.prodName = ele.prodName
            productData.prodCode = ele.prodCode
            productData.name = `[${ele.prodId}]${ele.prodName}`
          }
          let data = ''
          if (isSign || isNoContract) {
            data = ele.isFirst == 1 ? 'firstData' : 'renewData'
          }
          if (isTrial) {
            data = 'trialData'
          }
          if (isGive) {
            data = 'giveData'
          }
          if (isRepair) {
            data = 'repairData'
          }
          if (!isAdditional) {
            table[data].push({
              id: ele.id,
              isFirst: ele.isFirst,
              isNeedReBack: ele.isNeedReBack,
              mallId: ele.mallId,
              mallName: ele.mallName,
              pmsOrderId: ele.pmsOrderId,
              prodCode: ele.prodCode,
              prodId: ele.prodId,
              prodName: ele.prodName,
              startTime: ele.startTime,
              unitPrice: ele.unitPrice,
              applyCreditCount: ele.applyCreditCount,
              approveEdit: ele.approveEdit,
              chargeAmount: ele.chargeAmount,
              chargeCount: ele.chargeCount,
              endTime: ele.endTime,
              needReBackAmount: ele.needReBackAmount,
              productTime,
              productData,
            })
          }
        })
      }
      preSignTime.value = _data.preSignTime
      Object.assign(formData, _data)
      productForm.mallId = _data.mallId
      productForm.mallName = _data.mallName
    }
  }
}
const changeProductTime = (val) => {
  if (val?.length) {
    productForm.startTime = val[0]
    productForm.endTime = val[1]
  } else {
    productForm.startTime = ''
    productForm.endTime = ''
  }
}
const changeProduct = (v: any) => {
  if (v) {
    productForm.prodId = v.id
    productForm.prodName = v.prodName
    productForm.prodCode = v.prodCode
    check(productForm.prodId)
  }
}

const check = async (prodId: any) => {
  const res: any = await chargeCheck({
    mallId: formData.mallId,
    prodId: prodId,
  })
  if (res.d.bizCode === 1) {
    Object.assign(checkData, res.d.data)
    if (isSign || isNoContract || isTrial) {
      productForm.isFirst = res.d.data ? 0 : 1
      if (isSign || isNoContract) {
        productForm.isNeedReBack = res.d.data?.isNeedReBack
      }
    }
    if (isTrial && res.d.data && res.d.data.orderType !== 4) {
      ElMessage.error('该产品无法添加到试用产品清单')
      btDisable.value = true
      return
    }
    if (isGive && res.d.data && res.d.data?.orderType !== 5) {
      ElMessage.error('该产品无法添加到赠送充值产品清单')
      btDisable.value = true
      return
    }
    if (isRepair) {
      if (!res.d.data || !res.d.data?.isNeedReBack) {
        ElMessage.error('该产品暂无欠费')
        btDisable.value = true
        return
      }
      productForm.needReBackAmount = res.d.data?.needReBackAmount
      if (res.d.data?.checkTime) {
        nowStr.value = `截至${dateFormat(res.d.data?.checkTime, 'yyyy年MM月dd日 HH时mm分ss秒')}`
      }
    }
    btDisable.value = false
  }
}
// 获取产品下拉列表
const getProductBirData = async () => {
  let data = {
    pricingModel: 2,
  }
  if (isGive) {
    data.isDonate = 1
  }
  if (isTrial) {
    data.isProbation = 1
  }
  const res: any = await getProductBirList(data)
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((element) => {
      productBirList.value.push({
        id: element.id,
        name: `[${element.id}]${element.prodName}`,
        prodCode: element.prodCode,
        prodName: element.prodName,
      })
    })
  }
}
const productEdit = (type: string, index: number) => {
  editTableType.value = type
  productEditIndex.value = index
  Object.assign(productForm, table[type][index])
  addDialogVisible.value = true
  btDisable.value = false
}
const checkPayTableData = () => {
  table.firstData.forEach((ele, index) => {
    if (ele.isFirst != 1) {
      table.renewData.push(JSON.parse(JSON.stringify(ele)))
      table.firstData.splice(index, 1)
      return
    }
  })
  table.renewData.forEach((ele, index) => {
    if (ele.isFirst == 1) {
      table.firstData.push(JSON.parse(JSON.stringify(ele)))
      table.renewData.splice(index, 1)
      return
    }
  })
}
const productAdd = async (productFormRef: any) => {
  await productFormRef.validate((valid: boolean, fields: any) => {
    if (valid) {
      productForm.chargeCount = Math.ceil(productForm.chargeAmount / productForm.unitPrice)
      productForm.approveEdit = true

      let isSame = false
      table[editTableType.value].forEach((ele) => {
        if (productForm.prodId == ele.prodId && productForm.id != ele.id) {
          isSame = true
        }
      })

      if (isSame) {
        ElMessage.error('不能选则重复产品，请重新选择')
        productForm.prodCode = ''
        productForm.prodId = ''
        productForm.prodName = ''
        productForm.productData = ''
        return
      }
      Object.assign(table[editTableType.value][productEditIndex.value], productForm)
      if (isSign || isNoContract) {
        checkPayTableData()
      }
      addDialogVisible.value = false
    } else {
      console.log('error submit!', fields)
    }
  })
}
const productCancel = () => {
  Object.assign(productForm, {
    id: '',
    isFirst: 0,
    isNeedReBack: '',
    mallId: formData.mallId,
    mallName: formData.mallName,
    pmsOrderId: '',
    prodCode: '',
    prodId: '',
    prodName: '',
    startTime: '',
    unitPrice: 0,
    applyCreditCount: 0,
    approveEdit: '',
    chargeAmount: 0,
    chargeCount: '',
    endTime: '',
    productData: '',
    productTime: [],
  })
  addDialogVisible.value = false
}

const initOrderItemRequestList = (type: string, data: any) => {
  table[type].forEach((ele) => {
    let eleData = JSON.parse(JSON.stringify(ele))
    delete eleData.productTime
    delete eleData.productData
    data.orderItemRequestList.push(eleData)
  })
}
const reject = () => {
  if (!rejectDesc.value) {
    ElMessage.error('请填写驳回理由')
    return
  }
  orderApprove(3)
}

// 订单审核 2,通过 3驳回
const orderApprove = async (status: number) => {
  if (isNoContract && !preSignTime.value && status != 3) {
    ElMessage.error('请选择预计签约时间')
    return
  }
  let data = {
    id: route.query.id,
    rejectReason: status === 3 ? rejectDesc.value : '',
  }
  isAdditional ? (data.contractApStatus = status) : (data.orderApStatus = status)
  data.orderItemRequestList = []
  if (isNoContract) {
    data.preSignTime = preSignTime.value
  }
  if (isSign || isNoContract) {
    initOrderItemRequestList('firstData', data)
    initOrderItemRequestList('renewData', data)
  }
  if (isTrial) {
    initOrderItemRequestList('trialData', data)
  }
  if (isGive) {
    initOrderItemRequestList('giveData', data)
  }
  if (isRepair) {
    initOrderItemRequestList('repairData', data)
  }
  const res: any = isAdditional ? await apContract(data) : await approve(data)
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage.success(res.d.msg)
    router.push({
      path: '/a/pms2/recharge/order/manage',
      query: {
        orderType: formData.orderType,
      },
    })
    rejectDialogVisible.value = false
  } else {
    ElMessage.error(res.d.msg)
  }
}
onMounted(() => {
  chargeOrderGet()
  getProductBirData()
})
</script>
<style lang="scss">
.center-box {
  width: 50%;
  margin: 30px auto;
}

.title-line {
  font-size: 16px;
  color: #303133;
  line-height: 50px;
  border-bottom: 1px solid #e4e7ed;
  font-weight: 600;
  margin-bottom: 20px;
}

.err-tip {
  padding: 10px 16px;
  width: 820px;
  margin-bottom: 20px;
}

.order-form {
  .el-form-item {
    width: 550px;

    &.full_el_item {
      width: 100%;
    }

    .el-form-item__content {
      width: 100%;
    }

    .el-select,
    .el-cascader,
    .el-select-v2,
    .el-input-number,
    .el-date-editor,
    .el-input {
      width: 100%;
    }

    .el-input-number .el-input__inner {
      text-align: left;
    }

    &.tip-con {
      .el-form-item__label {
        padding-right: 26px;
      }

      .tip-i {
        position: absolute;
        left: -22px;
      }
    }

    .inner_content {
      width: 100%;

      .row_list {
        display: flex;
        width: 1032px;
        flex-wrap: wrap;

        .row_list_item {
          margin-right: 20px;
          padding-top: 10px;
          width: 30%;

          p {
            margin: 0;
            padding: 0;
            line-height: 24px;
            color: #606266;
          }
        }

        .row_list_tip {
          flex: none;
          font-size: 12px;
          color: #a5a5a5;
          line-height: 18px;
        }

        .red_tip {
          color: var(--el-color-error);
        }
      }
      .cus_check_box {
        display: inline-block;
        margin-right: 12px;
        .cus_check_box_input {
          width: 300px;
          display: inline-block;
          margin-left: 8px;
        }
      }
    }
  }

  .c_box {
    padding-left: 156px;
    width: 100%;
    max-width: 1027px;
    margin-bottom: 22px;
    &.jd {
      padding-left: 0;
      width: auto;
    }

    .c_bg {
      background: #f7f7f7;
      padding: 10px 0 10px 10px;
      border-radius: 4px;
      display: flex;
      overflow-x: scroll;
      &.jd {
        background: none;
        overflow-x: hidden;
        padding: 10px 0;
      }

      .c_item {
        background: #ffffff;
        border: 1px solid rgba(0, 0, 0, 0.08);
        border-radius: 4px;
        width: 480px;
        flex: none;
        padding: 20px 0;
        margin-right: 10px;

        .el-form-item {
          width: 397px;
        }

        .el-upload-list__item {
          line-height: 20px;
        }
      }
      .c_item_mar {
        margin-bottom: 20px;
      }
    }
  }
}

.c_box {
  padding-left: 156px;
  width: 100%;
  max-width: 1027px;
  margin-bottom: 22px;
  &.jd {
    padding-left: 0;
    width: auto;
  }

  .c_bg {
    background: #f7f7f7;
    padding: 10px 0 10px 10px;
    border-radius: 4px;
    display: flex;
    overflow-x: scroll;
    &.jd {
      background: none;
      overflow-x: hidden;
      padding: 10px 0;
    }

    .c_item {
      background: #ffffff;
      border: 1px solid rgba(0, 0, 0, 0.08);
      border-radius: 4px;
      width: 480px;
      flex: none;
      padding: 20px 0;
      margin-right: 10px;

      .el-form-item {
        width: 397px;
      }

      .el-upload-list__item {
        line-height: 20px;
      }
    }
    .c_item_mar {
      margin-bottom: 20px;
    }
  }
}
.red-text {
  font-size: 12px;
  color: #f56c6c;
  width: 100%;
  &.s {
    font-size: 12px;
  }
}
.table_lay {
  padding: 0 55px;
  margin-bottom: 30px;
}
</style>
