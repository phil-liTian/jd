<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg_row_content">
          <div class="mg_row_head">订单信息</div>
          <div class="mr_item">客户：[{{ formData.customerId }}]{{ formData.customerName }}</div>
          <div class="mr_item">主订单编号：{{ formData.orderNo }}</div>
          <div class="mr_item" v-if="!isFree">签约方式：{{ signTypeOptions[formData.signType] }}</div>
          <div class="mr_item">订单提交时间：{{ formData.applyTime }}</div>
          <!-- <div class="mr_item">下单人所属区域：{{ formData.signArea }}</div> -->
          <div class="mr_item">下单人：{{ formData.applyName }}</div>
          <div class="mr_item" v-if="isFree">免费申请原因：{{ formData.otherReason }}</div>
          <div class="mr_item" v-if="!isNoContract">订单备注：{{ formData.remark }}</div>
          <div class="mr_item" v-if="isNoContract">无合同开通说明：{{ formData.noContractDesc }}</div>
          <div class="mr_item" v-if="isAdditional">原计划签约时间：{{ formData.preSignTime }}</div>
          <div class="mr_item" v-if="isAdditional">实际补录提交时间：{{ formData.actualAdditionalTime }}</div>
          <div class="mr_item" v-if="isAdditional">补录备注：{{ formData.remark }}</div>
        </div>
        <el-form ref="formRef">
          <el-form-item label="录入京东集团确收信息" v-if="(isPay || isAdditional) && formData.pmsJDConfirmList?.length > 0">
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
                    <span>{{ item.partyFirstList?.length ? item.partyFirstList.map((m) => m.companyName).join(';') : '暂无' }}</span>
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
          <template v-if="table.payBookData.length">
            <el-form-item label="付费产品清单"></el-form-item>
            <el-form-item label="记账抵扣"></el-form-item>
            <div class="table_lay">
              <el-table :data="table.payBookData" border>
                <el-table-column type="index" width="80" label="序号" />
                <el-table-column prop="prodName" width="200" label="产品" />
                <el-table-column width="200" label="产品子项">
                  <template v-slot="scope">
                    <div v-for="(item, index) in scope.row.itemProductItemModels">
                      <el-text>{{ item.prodItemName }}</el-text>
                      <div class="table_line" v-if="index != scope.row.itemProductItemModels.length - 1"></div>
                    </div>
                  </template>
                </el-table-column>
                <el-table-column prop="" width="200" label="服务有效期">
                  <template v-slot="scope">
                    <div>{{ scope.row.startTime }}</div>
                    <div>{{ scope.row.endTime }}</div>
                  </template>
                </el-table-column>
                <el-table-column prop="rechargeAmount" min-width="180" v-if="formData.needAdd != 2" label="首轮充值金额（元）" />
                <el-table-column min-width="120" label="抵扣模式">
                  <template v-slot="scope">
                    <el-text>记账抵扣</el-text>
                  </template>
                </el-table-column>
                <el-table-column min-width="120" label="计量单位">
                  <template v-slot="scope">
                    <el-text>{{ deductionUnitData[scope.row.deductionUnit] }}</el-text>
                  </template>
                </el-table-column>
                <el-table-column min-width="200" label="记账模式">
                  <template v-slot="scope">
                    <div v-for="(item, index) in scope.row.itemProductItemModels">
                      <el-text>{{ bookKeepingData[item.bookKeepingType] }}</el-text>
                      <div class="table_line" v-if="index != scope.row.itemProductItemModels.length - 1"></div>
                    </div>
                  </template>
                </el-table-column>
                <el-table-column min-width="220" label="产品子项抵扣单价（元）">
                  <template v-slot="scope">
                    <div v-for="(item, index) in scope.row.itemProductItemModels">
                      <el-text v-if="item.bookKeepingType == 1">{{ item.bookKeepingTypeStr }}</el-text>
                      <el-text v-if="item.bookKeepingType == 2">{{ item.unitPrice }}</el-text>
                      <div class="table_line" v-if="index != scope.row.itemProductItemModels.length - 1"></div>
                    </div>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="120" fixed="right" v-if="!isReadOnly && !isAdditional">
                  <template #default="scope">
                    <el-button type="text" size="small" @click="productEdit('payBookData', scope.$index)">编辑</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </template>
          <template v-if="table.freeBookData.length">
            <el-form-item label="免费产品清单"></el-form-item>
            <el-form-item label="记账抵扣"></el-form-item>
            <div class="table_lay">
              <el-table :data="table.freeBookData" border>
                <el-table-column type="index" width="80" label="序号" />
                <el-table-column prop="prodName" width="240" label="产品" />
                <el-table-column width="240" label="产品子项">
                  <template v-slot="scope">
                    <div v-for="(item, index) in scope.row.itemProductItemModels">
                      <el-text>{{ item.prodItemName }}</el-text>
                      <div class="table_line" v-if="index != scope.row.itemProductItemModels.length - 1"></div>
                    </div>
                  </template>
                </el-table-column>
                <el-table-column prop="" min-width="280" label="服务有效期">
                  <template v-slot="scope">
                    <div>{{ scope.row.startTime }}</div>
                    <div>{{ scope.row.endTime }}</div>
                  </template>
                </el-table-column>
                <el-table-column min-width="240" label="抵扣模式">
                  <template v-slot="scope">
                    <el-text>记账抵扣</el-text>
                  </template>
                </el-table-column>
                <el-table-column prop="rechargeAmount" min-width="220" label="免费充值抵扣量" />
                <el-table-column min-width="240" label="计量单位">
                  <template v-slot="scope">
                    <el-text>{{ deductionUnitData[scope.row.deductionUnit] }}</el-text>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="120" fixed="right" v-if="!isReadOnly && !isAdditional">
                  <template #default="scope">
                    <el-button type="text" size="small" @click="productEdit('freeBookData', scope.$index)">编辑</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </template>
          <el-form-item label="是否需补录合同" prop="" v-if="isNoContract">
            <el-text>{{ formData.needAdd == 1 ? '是' : '否' }}</el-text>
          </el-form-item>
          <el-form-item label="查看附件" prop="" v-if="isNoContract && formData.needAdd == 2">
            <el-button type="text" :icon="Link" link v-if="formData.fileList.length" @click="downloadFiles(formData.fileList)"
              >下载{{ formData.fileList.length }}份合同附件</el-button
            >
          </el-form-item>
          <el-form-item label="预计签约时间" prop="preSignTime" v-if="isNoContract && formData.needAdd == 1">
            <el-date-picker v-model="preSignTime" type="datetime" placeholder="请选择时间" value-format="YYYY-MM-DD HH:mm:ss" :disabled="isReadOnly" />
          </el-form-item>
          <el-form-item label="" label-width="500px" v-if="!isReadOnly && !(formData.orderApStatus == 2 && formData.contractApStatus == 2)">
            <el-button type="primary" @click="orderApprove(2)">审批通过</el-button>
            <el-button type="primary" @click="rejectDialogVisible = true">驳回</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
    <el-dialog v-model="addDialogVisible" title="编辑" width="750px" @close="productCancel">
      <el-form :model="productForm" ref="productFormRef" :rules="productRules" class="order-form">
        <el-form-item prop="deductionAttribute" label="选择抵扣模式" label-width="230px">
          <el-select v-model="productForm.deductionAttribute" style="width: 100%" @change="changeDeduction" placeholder="请选择">
            <!-- <el-option :value="1" label="资源包抵扣"></el-option>
            <el-option :value="2" label="资金抵扣"></el-option> -->
            <el-option :value="3" label="记账抵扣"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="选择产品" prop="productData" label-width="230px">
          <el-select
            v-model="productForm.productData"
            @change="changeProduct"
            value-key="id"
            placeholder="请选择"
            :disabled="!productForm.deductionAttribute || productForm.id != ''"
            filterable
            style="width: 100%"
          >
            <el-option v-for="item in productBirList" :key="item.id" :label="item.name" :value="item" />
          </el-select>
        </el-form-item>
        <el-form-item prop="startTime" :label="formData.needAdd == 2 || isFree ? '服务开始时间' : '服务激活时间'" label-width="230px">
          <el-date-picker v-model="productForm.startTime" type="date" value-format="YYYY-MM-DD" @change="checkStartTime" :default-time="checkData.startTime" />
        </el-form-item>
        <el-form-item prop="endTime" label="服务到期时间" label-width="230px">
          <el-date-picker v-model="productForm.endTime" type="date" value-format="YYYY-MM-DD" @change="checkEndTime" :default-time="checkData.endTime" />
        </el-form-item>
        <el-form-item label="免费充值抵扣量" prop="rechargeAmount" label-width="230px" v-if="isFree">
          <el-input-number
            v-model="productForm.rechargeAmount"
            placeholder="请输入免费充值抵扣量"
            :controls="false"
            :min="0"
            :max="99999999"
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="计量单位" prop="" label-width="230px" v-if="isFree">
          <el-text>{{ productForm.itemProductItemModels[0]?.unit }}</el-text>
        </el-form-item>
        <el-form-item label="首轮预充值金额(含税)" prop="chargeAmount" label-width="230px" v-if="isPay && formData.needAdd != 2">
          <el-input-number
            v-model="productForm.rechargeAmount"
            :precision="4"
            placeholder="请输入充值金额"
            :controls="false"
            :min="0.0001"
            :max="99999999.99"
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="当前产品信用欠费（元）" label-width="230px" v-if="isPay && checkData.isNeedReBack">
          <el-text>{{ checkData.needReBackAmount }}</el-text>
        </el-form-item>
        <el-form-item label="" label-width="230px" v-if="isPay">
          <template #label><el-text style="font-weight: bold; text-decoration: underline">产品功能</el-text></template></el-form-item
        >
        <template v-for="item in productForm.itemProductItemModels" v-if="isPay && productForm.itemProductItemModels.length">
          <el-form-item :label="`【${item.prodItemName}】抵扣税前单价（元）`" prop="keepingItemId" label-width="230px" v-if="item.bookKeepingType == 1">
            <el-select v-model="item.keepingItemId" value-key="id" placeholder="请选择起始梯价" filterable style="width: 100%" v-if="formData.needAdd != 2">
              <template v-for="items in item.items" :key="items.itemId">
                <el-option :label="`${items.unitPrice}[0-${items.quantity}]`" :value="items.itemId" v-if="items.quantity <= item.grade" />
              </template>
            </el-select>
            <el-text v-if="formData.needAdd == 2">{{ item.items[0].unitPrice }}[0-{{ item.items[0].quantity }}]</el-text>
          </el-form-item>
          <el-form-item label="梯度重置节点" prop="" label-width="230px" v-if="item.bookKeepingType == 1">
            <el-table :data="table.nodeData" border>
              <el-table-column type="index" width="80" label="序号" />
              <el-table-column prop="times" width="240" label="梯度重置日期" />
            </el-table>
          </el-form-item>
          <el-form-item :label="`【${item.prodItemName}】抵扣税前单价（元）`" prop="unitPrice" label-width="230px" v-if="item.bookKeepingType == 2">
            <el-input-number
              v-model="item.unitPrice"
              :precision="4"
              placeholder="请输入充值金额"
              :controls="false"
              :min="0.0001"
              :max="99999999.99"
              style="width: 100%"
              v-if="formData.needAdd != 2"
            />
            <el-text v-if="formData.needAdd == 2">{{ item.unitPrice }}</el-text>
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
import { OrderGet, OrderApprove, ApContract, ChargeCheck } from '@/api/customer'
import { getProductBirList } from '@/api/order/product'
import { dateFormat } from '@/utils/common'
import { ElMessage } from 'element-plus'

const route = useRoute()
const router = useRouter()
const isPay = route.query.d === 'pay' // 付费订单审批-双签
const isNoContract = route.query.d === 'nocontract' // 付费订单审批-无合同
const isAdditional = route.query.d === 'additional' // 无合同补录审批
const isFree = route.query.d === 'free' // 免费订单审批

const isReadOnly = route.query.a === '1' //查看详情
const nowStr = ref('')
const addDialogVisible = ref(false)
const rejectDialogVisible = ref(false)
const rejectDesc = ref('')
const preSignTime = ref('')
const btDisable = ref(false)
const formData: any = reactive({
  customerId: '',
  customerName: '',
  actualAdditionalTime: '',
  preSignTime: '',
  orderNo: '',
  payTime: '',
  applyName: '',
  rejectReason: '',
  needAdd: '',
  signType: '', // 1-双签 2-无合同
  remark: '',
  noContractDesc: '',
  contractList: [],
  orderItemRequestList: [],
  otherReason: '',
  otherReasonId: '',
  jdConfirmList: [{}],
  tempStorage: 1, //1:提交 2:保存草稿/暂存
  orderType: isFree ? 2 : 1,
  fileList: [],
  needRecording: '',
  id: '',
})
const productBirList = ref([])
const productEditIndex = ref(0)
const defaultime = ref(new Date())
const table = reactive({
  payBookData: [], //付费产品--记账抵扣
  freeBookData: [], //免费产品--记账抵扣
  nodeData: [],
})

const editTableType = ref('')
const editProductProdId = ref('')
const checkData: any = reactive({})
const productFormRef = ref()
const productForm = reactive({
  approveEdit: false,
  customerId: '',
  customerName: '',
  deductionAttribute: '',
  endTime: '',
  id: '',
  isDelete: '',
  itemProductItemModels: [],
  pmsOrderId: '',
  prodCode: '',
  prodId: '',
  prodName: '',
  rechargeAmount: '',
  startTime: '',
  productData: '',
  deductionUnit: '',
})
const deductionUnitData = {
  1: '条',
  2: '点',
  3: 'token',
  4: '单',
}
const bookKeepingData = {
  1: '梯度记账',
  2: '跟随订单定价',
}
const productRules = reactive({
  deductionAttribute: [{ required: true, trigger: 'blur', message: '请选择抵扣模式' }],
  productData: [{ required: true, trigger: 'blur', message: '请选择产品' }],
  startTime: [{ required: true, trigger: 'change', message: isFree || formData.needAdd == 2 ? '请选择服务开始日期' : '请选择服务激活日期' }],
  endTime: [{ required: true, trigger: 'change', message: '请选择服务到期时间' }],
  rechargeAmount: [{ required: true, trigger: 'blur', message: isPay ? '请填写充值金额' : '请填写充值抵扣量' }],
})
const signTypeOptions: any = {
  1: '双签',
  2: '无合同',
}
const downloadFiles = (files) => {
  if (files && files.length) {
    files.forEach((f) => {
      const { url, fileName } = f
      downloadFile(url, fileName)
    })
  }
}
const chargeOrderGet = async () => {
  const id = route.query.id
  if (!id) return
  const res: any = await OrderGet({ id })
  if (res.d.bizCode === 1) {
    const _data: any = res.d?.data || {}
    if (_data) {
      let contractList = []
      if (_data.contractList) {
        _data.contractList.forEach((ele) => {
          let week = []
          if (ele.startTime && ele.endTime) {
            week = [ele.startTime, ele.endTime]
          }
          if (ele.fileList?.length) {
            ele.fileList.forEach((f) => (f.cdisabled = true))
          }
          contractList.push({
            contractNo: ele.contractNo,
            contractName: ele.contractName,
            contractDecimal: ele.contractDecimal,
            partyFirstId: ele.partyFirstId,
            partyFirstName: ele.partyFirstName,
            partyFirstList: ele.partyFirstList,
            partySecondId: ele.partySecondId,
            partySecondName: ele.partySecondName,
            week,
            startTime: ele.startTime,
            endTime: ele.endTime,
            signTime: ele.signTime,
            fileList: ele.fileList,
            cdisabled: true,
            id: ele.id,
          })
        })
      }
      let orderItemRequestList = []
      if (_data.orderItemList) {
        _data.orderItemList.forEach((ele) => {
          let productData = {}
          if (ele.prodId) {
            productData.id = ele.prodId
            productData.prodName = ele.prodName
            productData.prodCode = ele.prodCode
            productData.name = `[${ele.prodId}]${ele.prodName}`
          }
          let data = isFree ? 'freeBookData' : 'payBookData'
          let unit
          let itemProductItemModels = []
          switch (ele.deductionUnit) {
            case 1:
              unit = '条'
              break
            case 2:
              unit = '点'
              break
            case 3:
              unit = 'token'
              break
            case 4:
              unit = '单'
              break
          }
          if (ele.itemProductDTOS) {
            itemProductItemModels = ele.itemProductDTOS.map((m) => ({
              keepingItemId: m.keepingItemId,
              bookKeepingType: m.bookKeepingType,
              chargeCount: m.chargeCount,
              endTime: m.endTime,
              startTime: m.startTime,
              prodItemId: m.prodItemId,
              prodItemName: m.prodItemName,
              unitPrice: m.unitPrice,
              items: m.items,
              grade: m.grade,
              rechargeAmount: ele.rechargeAmount,
              unit,
            }))
            itemProductItemModels.forEach((element) => {
              if (element.bookKeepingType == 1 && !isFree) {
                let findItem = element.items.find((f) => f.itemId == element.keepingItemId)
                element.bookKeepingTypeStr = `${findItem?.unitPrice}[0-${findItem?.quantity}]`
              }
            })
          }
          // if (!isAdditional) {
            table[data].push({
              id: ele.id,
              customerId: ele.customerId,
              customerName: ele.customerName,
              pmsOrderId: ele.pmsOrderId,
              prodCode: ele.prodCode,
              prodId: ele.prodId,
              prodName: ele.prodName,
              startTime: ele.startTime,
              unitPrice: ele.unitPrice,
              approveEdit: ele.approveEdit,
              endTime: ele.endTime,
              deductionAttribute: ele.deductionAttribute,
              deductionUnit: ele.deductionUnit,
              rechargeAmount: ele.rechargeAmount,
              itemProductItemModels,
              productData,
            })
          // }
        })
      }
      preSignTime.value = _data.preSignTime
      Object.assign(formData, _data)
      productForm.customerId = _data.customerId
      productForm.customerName = _data.customerName
    }
  }
}

const changeProduct = (v: any) => {
  if (v) {
    productForm.prodId = v.id
    productForm.prodName = v.prodName
    productForm.prodCode = v.prodCode
    productForm.itemProductItemModels = []
    v.itemList.forEach((ele) => {
      productForm.deductionUnit = ele.deductionUnit
      productForm.itemProductItemModels.push({
        keepingItemId: '',
        unit: ele.unit,
        prodId: v.id,
        deductionUnit: ele.deductionUnit,
        prodItemId: ele.id,
        prodItemName: ele.prodItemName,
        unitPrice: '',
      })
    })
    check(productForm.prodId)
  }
}

const check = async (prodId: any) => {
  const res: any = await ChargeCheck({
    customerId: formData.customerId,
    prodId: prodId,
    isNoContact: formData.needAdd == 2,
  })
  if (res.d.bizCode === 1) {
    if (formData.needAdd == 2 && !res.d.data.canUse) {
      ElMessage.error('该产品没有合同是审批通过状态的付费订单，无法使用')
      productForm.productData = ''
      return
    }
    Object.assign(checkData, res.d.data)
    checkData.items.forEach((element) => {
      productForm.itemProductItemModels.forEach((ele) => {
        if (element.prodItemId == ele.prodItemId) {
          ele.unitPrice = formData.needAdd == 2 ? element.unitPrice : ele.unitPrice
          ele.bookKeepingType = element.bookKeepingType
          ele.grade = element.grade
          ele.items = element.items
          ele.keepingItemId = element.bookKeepingType == 1 && formData.needAdd == 2 ? element.items[0].itemId : ele.keepingItemId
        }
      })
    })
    btDisable.value = false
  }
}
const checkStartTime = (val) => {
  let beginTime = new Date(checkData.beginTime)
  let time = new Date(val)
  if (time.getTime() <= beginTime.getTime() && formData.needAdd != 2 && !isFree) {
    ElMessage.error('开始时间不能早于等于' + checkData.beginTime)
    productForm.startTime = ''
    return
  }
  if (productForm.endTime) {
    let startTime = new Date(val)
    let endTime = new Date(productForm.endTime)
    if (endTime.getTime() <= startTime.getTime()) {
      ElMessage.error(`服务${formData.needAdd == 2 || isFree ? '开始' : '激活'}开始日期不能晚于等于服务到期时间`)
      productForm.endTime = ''
      return
    }
  }
  productForm.startTime += ' 00:00:00'
  initNodeTime()
}
const checkEndTime = (val) => {
  if (productForm.startTime) {
    let startTime = new Date(productForm.startTime)
    let endTime = new Date(val)
    if (endTime.getTime() <= startTime.getTime()) {
      ElMessage.error(`服务到期时间不能早于等于服务${formData.needAdd == 2 || isFree ? '开始' : '激活'}开始日期`)
      productForm.endTime = ''
      return
    }
  }
  productForm.endTime += ' 23:59:59'
  initNodeTime()
}
const initNodeTime = () => {
  if (isFree) {
    return
  }
  table.nodeData = []
  if (productForm.startTime && productForm.endTime) {
    let startTime = new Date(productForm.startTime)
    let endTime = new Date(productForm.endTime)
    while (startTime.getTime() < endTime.getTime()) {
      if (formData.needAdd != 2) {
        startTime.setFullYear(startTime.getFullYear() + 1)
        // 处理闰年的2月29号问题
        if (new Date(productForm.startTime).getMonth() === 1 && new Date(productForm.startTime).getDate() === 29) {
          // 如果今天是2月29号，检查明年是否是闰年
          let nextYearIsLeap = (startTime.getFullYear() % 4 === 0 && startTime.getFullYear() % 100 !== 0) || startTime.getFullYear() % 400 === 0
          if (!nextYearIsLeap) {
            // 如果明年不是闰年，将日期设置为2月28号
            startTime.setMonth(1) // 设置为2月
            startTime.setDate(28) // 设置为28号
          }
        }
      }
      if (formData.needAdd == 2) {
        startTime.setMonth(startTime.getMonth() + 1)
        if (startTime.getDate() !== new Date(productForm.startTime).getDate()) {
          if (startTime.getDate() == 1 || startTime.getDate() == 2 || startTime.getDate() == 3) {
            startTime.setDate(0)
          }
          if (isBigMonth(startTime)) {
            startTime.setDate(new Date(productForm.startTime).getDate())
          }
        }
      }
      if (startTime.getTime() < endTime.getTime()) {
        let time = new Date(startTime.getTime())
        time.setDate(time.getDate() - 1)
        table.nodeData.push({ times: timestampToDate(time.getTime()) })
      }
    }
    table.nodeData.push({ times: productForm.endTime })
  }
}
const isBigMonth = (date: any) => {
  let month = date.getMonth()
  // 判断是否是大月
  return month === 0 || month === 2 || month === 4 || month === 6 || month === 7 || month === 9 || month === 11
}

const timestampToDate = (timestamp) => {
  const date = new Date(timestamp)
  const year = date.getFullYear()
  const month = (date.getMonth() + 1).toString().padStart(2, '0')
  const day = date.getDate().toString().padStart(2, '0')
  return `${year}-${month}-${day} 23:59:59`
}

const changeDeduction = () => {
  productForm.productData = ''
  productForm.itemProductItemModels = []
}
// 获取产品下拉列表
const getProductBirData = async () => {
  let data = {
    pricingModel: 2,
    isSearchItem: 1,
    deductionAttribute: 3,
  }
  const res: any = await getProductBirList(data)
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    productBirList.value = []
    result.forEach((element) => {
      element.itemList?.forEach((ele) => {
        switch (ele.deductionUnit) {
          case 1:
            ele.unit = '条'
            break
          case 2:
            ele.unit = '点'
            break
          case 3:
            ele.unit = 'token'
            break
          case 4:
            ele.unit = '单'
            break
        }
      })
      productBirList.value.push({
        id: element.id,
        name: `[${element.id}]${element.prodName}`,
        prodCode: element.prodCode,
        prodName: element.prodName,
        itemList: element.itemList,
      })
    })
  }
}
const productEdit = (type: string, index: number) => {
  editTableType.value = type
  productEditIndex.value = index
  Object.assign(productForm, table[type][index])
  editProductProdId.value = productForm.prodId
  addDialogVisible.value = true
  btDisable.value = false
  check(productForm.prodId)
  initNodeTime()
}

const checkKeepingItemId = () => {
  let value = false
  if (formData.needAdd != 2 && isPay) {
    productForm.itemProductItemModels.forEach((ele) => {
      if (!ele.keepingItemId && ele.bookKeepingType == 1) {
        value = true
      }
    })
  }
  return value
}
const checkUnitPrice = () => {
  let value = false
  if (formData.needAdd != 2 && isPay) {
    productForm.itemProductItemModels.forEach((ele) => {
      if (!ele.unitPrice && ele.bookKeepingType == 2) {
        value = true
      }
    })
  }
  return value
}

const productAdd = async (productFormRef: any) => {
  await productFormRef.validate((valid: boolean, fields: any) => {
    if (valid) {
      if (checkKeepingItemId()) {
        ElMessage.error('请选择起始梯价')
        return
      }
      if (checkUnitPrice()) {
        ElMessage.error('请输入充值金额')
        return
      }
      productForm.approveEdit = true
      let data = isFree ? 'freeBookData' : 'payBookData'
      let isSame = false
      table[data].forEach((ele) => {
        if (productForm.prodId == ele.prodId) {
          isSame = editProductProdId.value != ele.prodId
        }
      })

      if (isSame) {
        ElMessage.error('不能选则重复产品，请重新选择')
        productForm.prodCode = ''
        productForm.prodId = ''
        productForm.prodName = ''
        productForm.productData = ''
        productForm.endTime = ''
        productForm.rechargeAmount = ''
        productForm.itemProductItemModels = []
        productForm.deductionUnit = ''
        return
      }
      productForm.itemProductItemModels.forEach((element) => {
        if (element.bookKeepingType == 1 && !isFree) {
          let findItem = element.items.find((f) => f.itemId == element.keepingItemId)
          element.bookKeepingTypeStr = `${findItem?.unitPrice}[0-${findItem?.quantity}]`
        }
      })
      Object.assign(table[editTableType.value][productEditIndex.value], productForm)
      addDialogVisible.value = false
    } else {
      console.log('error submit!', fields)
    }
  })
}
const productCancel = () => {
  Object.assign(productForm, {
    id: '',
    customerId: formData.customerId,
    customerName: formData.customerName,
    pmsOrderId: '',
    prodCode: '',
    prodId: '',
    prodName: '',
    startTime: '',
    approveEdit: false,
    endTime: '',
    productData: '',
    deductionAttribute: '',
    rechargeAmount: '',
    isDelete: '',
    deductionUnit: '',
    itemProductItemModels: [],
  })
  table.nodeData = []
  addDialogVisible.value = false
}

const initOrderItemRequestList = (type: string, data: any) => {
  table[type].forEach((ele) => {
    let eleData = JSON.parse(JSON.stringify(ele))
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
  if (isNoContract && !preSignTime.value && status != 3 && formData.needAdd != 2) {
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
  if (isPay || isNoContract) {
    initOrderItemRequestList('payBookData', data)
  }
  if (isFree) {
    initOrderItemRequestList('freeBookData', data)
  }

  const res: any = isAdditional ? await ApContract(data) : await OrderApprove(data)
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage.success(res.d.msg)
    router.push({
      path: '/a/pms2/customer/order/manage',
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
.table_line {
  width: 150%;
  height: 1px;
  background: #ebeef5;
  margin: 10px 0 10px -20px;
}
</style>
