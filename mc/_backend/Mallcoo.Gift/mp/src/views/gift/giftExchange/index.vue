<!--坐席列表-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">礼品搜索</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
          <el-form-item label="礼品类型：" prop="GiftType">
            <el-select v-model="searchForm.GiftType" size="large" style="width: 240px">
              <el-option label="全部" value="" />
              <el-option label="Mallcoo CRM礼品" :value="1" />
              <el-option label="第三方CRM礼品" :value="2" />
              <el-option label="同步库存礼品" :value="3" />
            </el-select>
          </el-form-item>
          <el-form-item label="关键字：" prop="KeyWord">
            <el-input v-model="searchForm.KeyWord" style="width: 240px" placeholder="名称" />
          </el-form-item>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm">
              <el-icon><Search /></el-icon>&nbsp;&nbsp;查询</el-button
            >
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box"></div>
      <div class="mg-result-box">
        <el-card v-for="giftInfo in tableData.data" :class='(giftInfo as any).sc<=0?"sale_over":""'>
          <div style="width: 180px; height: 180px; display: flex; align-items: center; justify-content: center">
            <img :src="formatImgUrl((giftInfo as any).tn,300,1,3)" v-if="(giftInfo as any).iht" style="width: 100%" />
            <img :src="formatImgUrl((giftInfo as any).p,300,1,3)" v-else style="width: 100%" />
          </div>
          <template #footer>
            <h4 class="p0">{{ (giftInfo as any).MPPrice }} 积分</h4>
            <p class="p p1">{{ (giftInfo as any).n }}</p>
            <p class="p p2" v-if="(giftInfo as any).mcc == 0">库存{{ (giftInfo as any).sc }}<span>不限购</span></p>
            <p v-else class="p p2">
              库存 {{ (giftInfo as any).sc }}
              <span
                >{{ getAdvancedRestriction(giftInfo) }}限购<em>{{ (giftInfo as any).mcc }}</em
                >件</span
              >
            </p>
            <p v-if="(giftInfo as any).IsNeedCard && (giftInfo as any).MallCardTypeList" class="p3">
              {{ (giftInfo as any).MallCardTypeList.map((e: any) => e.Name).join('、') }}
            </p>
            <p class="p p2">
              累计兑换 {{ (giftInfo as any).ec }}
              <span>今日兑换 {{ (giftInfo as any).ExchangedCountByDay || 0 }}</span>
            </p>
          </template>
          <div class="btnDiv" style="text-align: center; white-space: nowrap; vertical-align: middle" v-if="checkPermission('MpExchangeGift')">
            <el-button type="info" v-if="(giftInfo as any).sc<=0" plain>售罄</el-button>
            <el-button type="primary" @click="showExchange(giftInfo)" v-else>立即兑换</el-button>
            <el-button type="warning" @click="showEdit(giftInfo)" style="margin-top: 10px; margin-left: 0px">查看礼品</el-button>
          </div>
          <i></i>
        </el-card>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
      <!--修改权重-->
      <el-dialog v-model="isShowExchange" title="购物车" width="800px" v-if="isShowExchange" :close-on-click-modal="false" :close-on-press-escape="false">
        <el-form ref="exchangeFormDataRef" :model="exchangeFormData" label-width="100px">
          <el-form-item label-width="0">
            <el-descriptions direction="vertical" :column="3" size="small" border style="width: 100%" align="center">
              <el-descriptions-item label="名称" align="center">{{ exchangeFormData.Name }}</el-descriptions-item>
              <el-descriptions-item label="数量" align="center">
                <el-form-item label="" prop="Count" style="width: 200px" label-width="0px" min="1"> <el-input-number v-model="exchangeFormData.Count" min="1"> </el-input-number> </el-form-item
              ></el-descriptions-item>
              <el-descriptions-item label="单价" align="center">{{ exchangeFormData.MPPrice || 0 }}积分</el-descriptions-item>
            </el-descriptions>
          </el-form-item>
          <el-form-item label="总价：" prop=""> {{ exchangeFormData.Count * exchangeFormData.MPPrice }}积分 </el-form-item>
          <el-form-item label="手机号：" prop="QueryMobile">
            <el-input v-model="exchangeFormData.QueryMobile"></el-input>
          </el-form-item>
          <el-form-item label="会员卡号：" prop="QueryCardNo">
            <el-input v-model="exchangeFormData.QueryCardNo"></el-input>
          </el-form-item>
          <el-form-item label="备注：" prop="Remarks">
            <el-input v-model="exchangeFormData.Remarks" :rows="4" :maxlength="50" type="textarea"></el-input>
            <span style="display: inline-block; width: 100%; text-align: right"> 限50个字</span>
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="isShowExchange = !isShowExchange">关闭</el-button>
            <el-button type="primary" @click="doCardInfo">提交</el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog v-model="isShowDoExchange" title="确认" width="800px" v-if="isShowDoExchange" :close-on-click-modal="false" :close-on-press-escape="false">
        <el-form ref="doExchangeFormDataRef" :model="exchangeFormData" label-width="100px">
          <el-form-item label="会员卡号：" prop="CardNo">
            {{ exchangeFormData.CardNo }}
          </el-form-item>
          <el-form-item label="用户名：" prop="NickName">
            {{ exchangeFormData.NickName }}
          </el-form-item>
          <el-form-item label="会员等级：" prop="Level">
            {{ exchangeFormData.Level }}
          </el-form-item>
          <el-form-item label="开卡日期：" prop="CreateTime">
            {{ exchangeFormData.CreateTime }}
          </el-form-item>
          <el-form-item label="当前积分：" prop="Bonus">
            {{ exchangeFormData.Bonus }}
          </el-form-item>
          <el-form-item label="" label-width="0px"> 是否确认兑换?消耗{{ exchangeFormData.Count * exchangeFormData.MPPrice }}积分 </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <div v-if="exchangeFormData.IsMPGiftUseNow" style="color: red; display: inline-block; margin-right: 10px">注意：本礼品支持兑换并发放礼品券后,直接为用户核销礼品券</div>
            <el-button type="primary" plain @click="isShowDoExchange = !isShowDoExchange">取消</el-button>
            <el-button type="primary" @click="exchange" v-if="exchangeFormData.IsMPGiftUseNow">兑换并核销</el-button>
            <el-button type="primary" @click="exchange" v-else>确认</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { getExchangePageList, getCardInfo, doExchange, getCouponUseStatus, preCheckForExchangeGift } from '@/api/giftExchange'
import { formatImgUrl, uploadSuccess } from '@/utils'
import config from '@/utils/config'
import store from '@/store'
const route = useRoute()
const use_Router = useRouter()
let mallId: number = store.getters.mallId
const exchangeFormDataRef = ref<FormInstance>()
const doExchangeFormDataRef = ref<FormInstance>()
let isShowExchange = ref(false)
let isShowDoExchange = ref(false)
const searchForm = reactive({
  GiftType: '',
  KeyWord: '',
  IsMPGift: true,
})

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  loading: true,
})

let exchangeFormData = reactive({
  ID: 0,
  Name: '',
  Count: 1,
  MPPrice: 0,
  Mobile: '',
  CardNo: '',
  NickName: '',
  Level: '',
  CreateTime: '',
  Bonus: '',
  IsMPGiftUseNow: false,
  QueryMobile: '',
  QueryCardNo: '',
  Remarks: '',
})
const showExchange = async (row: any) => {
  const res: any = await preCheckForExchangeGift({
    MallID: mallId,
    ID: row.id,
  })
  if (res.m == 1 && res.d) {
    Object.assign(exchangeFormData, {
      ID: res.d.id,
      Name: res.d.name,
      Count: 1,
      MPPrice: res.d.price,
      Mobile: '',
      CardNo: '',
      IsMPGiftUseNow: res.d.isUseNow == 1 ? true : false,
      QueryMobile: route.query.mobile,
      QueryCardNo: '',
      NickName: '',
      Level: '',
      CreateTime: '',
      Bonus: '',
      Remarks: '',
    })
    isShowExchange.value = true
  } else {
    ElMessage.error(res.e || '网络异常，请稍后重试')
  }
}
const showEdit = (row: any) => {
  use_Router.push({
    path: '/a/gift/Gift/Edit',
    query: {
      mallId: mallId,
      giftId: `${row.id || 0}`,
    },
  })
}
const doCardInfo = async () => {
  if (!exchangeFormData.QueryMobile && !exchangeFormData.QueryCardNo) {
    ElMessage.error('请输入手机号或者会员卡号')
    return
  }
  const loading = ElLoading.service({
    lock: true,
    text: '获取会员信息中。。。',
    background: 'rgba(0, 0, 0, 0.7)',
  })
  try {
    const res: any = await getCardInfo({
      MallID: mallId,
      CardNo: exchangeFormData.QueryCardNo,
      Mobile: exchangeFormData.QueryMobile,
    })
    if (res.m == 1) {
      Object.assign(exchangeFormData, {
        ...res.d,
      })
      isShowDoExchange.value = true
    } else {
      ElMessage.error(res.e || '网络异常，请稍后重试')
    }
  } catch (error) {
    ElMessage.error('异常')
  } finally {
    loading.close()
  }
}
const exchange = async () => {
  const loading = ElLoading.service({
    lock: true,
    text: '兑换中。。。',
    background: 'rgba(0, 0, 0, 0.7)',
  })
  try {
    const res: any = await doExchange({
      MallID: mallId,
      ...exchangeFormData,
    })
    if (res.m == 1) {
      loading.close()
      if (res.d.IsMPGiftUseNow) {
        const useloading = ElLoading.service({
          lock: true,
          text: '核销中。。。',
          background: 'rgba(0, 0, 0, 0.7)',
        })
        setTimeout(async () => {
          await getCouponStatus(res.d.OrderId, useloading)
        }, 1000)
      } else {
        ElMessage.success('兑换成功')
        isShowDoExchange.value = false
        isShowExchange.value = false
      }
    } else {
      loading.close()
      ElMessage.error(res.e || '网络异常，请稍后重试')
    }
  } catch (error) {
    loading.close()
    ElMessage.error('异常')
  }
}
const getCouponStatus = async (orderId: any, useloading: any) => {
  const res: any = await getCouponUseStatus({
    MallID: mallId,
    ID: orderId,
  })
  if (res.m == 1 && res.d) {
    if (!res.d.IsUseRes) {
      setTimeout(async () => {
        await getCouponStatus(orderId, useloading)
      }, 1000)
    } else if (res.d.IsUse) {
      ElMessage.success('操作成功')
      useloading.close()
      isShowDoExchange.value = false
      isShowExchange.value = false
    } else {
      ElMessage.error(res.e || '网络异常，请稍后重试')
      useloading.close()
    }
  } else {
    ElMessage.error(res.e || '网络异常，请稍后重试')
    useloading.close()
  }
}
//获取列表
const getData = async () => {
  Object.assign(tableData, {
    loading: true,
  })
  const res: any = await getExchangePageList({
    pi: tableData.pageIndex,
    ps: tableData.pageSize,
    ...searchForm,
    mid: mallId,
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

//点击查询
const submitForm = () => {
  getData()
}

//刷新
const refresh = () => {
  Object.assign(tableData, {
    pageIndex: 1,
    pageSize: 10,
  })
}

const getAdvancedRestriction = (giftInfo: any) => {
  var xgTxt = ''
  if (giftInfo.IsAdvancedRestriction) {
    switch (giftInfo.AdvancedRestriction) {
      case 2:
        xgTxt = '每周'
        break
      case 3:
        xgTxt = '每月'
        break
      default:
        xgTxt = '每日'
        break
    }
  }
  return xgTxt
}
// 翻页
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}
onMounted(async () => {
  getData()
})
</script>
<style lang="css" scoped>
.el-card {
  position: relative;
  border: 1px solid #ddd;
  padding: 10px;
  margin-top: 20px;
  display: inline-block;
  width: 200px;
  margin: 0 15px;
}
.el-card .btnDiv {
  position: absolute;
  left: 50%;
  top: 50%;
  margin-left: -41px;
  z-index: 1;
  display: flex; /* 使用Flexbox布局 */
  justify-content: center; /* 水平居中按钮 */
  align-items: center; /* 垂直居中按钮 */
  flex-direction: column; /* 设置flex容器的主轴方向为垂直 */
  text-align: center; /* 这个属性对于Flex布局来说不是必需的，可以省略 */
}
.el-card .btnDiv button {
  display: none;
}
.el-card:hover .btnDiv button {
  display: block;
}
.sale_over .btnDiv button {
  display: block;
}
.el-card i {
  display: none;
  position: absolute;
  left: 0;
  top: 0;
  right: 0;
  bottom: 0;
  background: rgba(255, 255, 255, 0.7);
}

.el-card:hover i {
  display: block;
}
.sale_over i {
  display: block;
}
.el-card /deep/.el-card__body {
  padding: 0px;
}
.el-card /deep/.el-card__footer {
  padding: 0px;
}
.p0 {
  font-size: 18px;
  margin-top: 10px;
  margin-bottom: 10px;
  font-weight: 300 !important;
}
.p {
  margin-top: 0;
}
.p1 {
  display: inline-block;
  width: 100%;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  font-size: 14px;
}
.p2 {
  font-size: 12px;
}
.p3 {
  font-size: 12px;
  color: #999;
}
.p2 span {
  margin-left: 10px;
}
</style>
