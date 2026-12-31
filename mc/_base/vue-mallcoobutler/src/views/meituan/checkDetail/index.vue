<template>
  <div class="wrap">
    <div class="wrapView">
      <van-cell-group inset>
        <van-cell title="核销身份" :value="detailData.verifyDesc"></van-cell>
      </van-cell-group>
      <van-cell-group class="martp12" inset>
        <van-cell title="订单基本信息" :value="detailData.mtOrderId"></van-cell>
        <van-cell title="可用团购数量" :value="detailData.canUseCodeList?.length"></van-cell>
        <van-cell title="" :value="detailData.dgName">
          <template #title>
            <van-row :gutter="12">
              <van-col>团单名称</van-col>
              <van-col>
                <div @click="handleCapyData(detailData.dgName)" class="icon icon-copy"></div>
              </van-col>
            </van-row>
          </template>
        </van-cell>
        <van-cell title="团单ID" :value="detailData.dgMtId">
          <template #title>
            <van-row :gutter="12">
              <van-col>团单ID</van-col>
              <van-col>
                <div @click="handleCapyData(detailData.dgMtId)" class="icon icon-copy"></div>
              </van-col>
            </van-row>
          </template>
        </van-cell>
        <van-cell title="购买时间" :value="detailData.orderCreateDate"> </van-cell>
        <van-cell title="截止时间" :value="detailData.endTime"> </van-cell>
      </van-cell-group>
    </div>
    <div v-if="!detailData.canUse && !!detailData.canNotUseDesc" class="verify-tips">
      {{ detailData.canNotUseDesc }}
    </div>
    <div class="fixb_btn">
      <div :class="['button', 'btn2', { disabled: !detailData.canUse }]" @click="handlebtmBtns">我要核销</div>
    </div>
  </div>
  <van-dialog v-model:show="dialogObj.failShow" title="" confirm-button-text="返回">
    <div class="diabox">
      <van-icon style="font-size: 70px; color: red" name="close" />
      <van-row style="font-size: 20px; font-weight: 600; margin-top: 24px">核销失败</van-row>
      <van-row v-for="(item, index) in dialogObj.resultList" :key="index">{{ item.desc }}</van-row>
    </div>
  </van-dialog>
  <van-dialog v-model:show="dialogObj.successObj.show" title="" @cancel="cancelHandler" @confirm="confirmHandler" show-cancel-button cancel-button-text="查看详情" confirm-button-text="返回">
    <div class="diabox">
      <template v-if="dialogObj.successObj.type === 'all'">
        <van-icon name="passed" style="font-size: 70px; color: green" />
        <div style="font-size: 20px; font-weight: 600; margin-top: 24px">核销成功</div>
      </template>
      <template v-else>
        <van-icon name="fail" style="font-size: 70px; color: #000" />
        <van-cell v-for="(item, index) in dialogObj.resultList" :key="index" :title="item.desc"></van-cell>
        <div style="font-size: 20px; font-weight: 600; margin-top: 24px">部分核销成功</div>
      </template>
    </div>
  </van-dialog>
  <van-dialog v-model:show="dialogObj.verifyShow" title="请向用户确认以下信息" show-cancel-button cancel-button-text="放弃核销" confirm-button-text="确认核销" @cancel="cancelHandler" @confirm="confirmHandler">
    <div class="diabox">
      <div class="dia-rows">
        <div class="dia-rows-sub">团单ID:</div>
        <div class="dia-row-sub12 van-multi-ellipsis--l2">{{ detailData.dgMtId }}</div>
      </div>
      <div class="dia-rows">
        <div class="dia-rows-sub">团单名称:</div>
        <div class="dia-row-sub12 van-multi-ellipsis--l2">{{ detailData.dgName }}</div>
      </div>
      <div class="dia-rows">
        <div class="dia-rows-sub">可核销数量:</div>
        <div class="dia-row-sub12 van-multi-ellipsis--l2">{{ detailData.canUseCodeList?.length }}</div>
      </div>
      <van-divider style="width: 100%" class="martp12" :style="{ color: '#666', borderColor: '#666', padding: '0 16px' }"></van-divider>
      <div>本次核销数量</div>
      <van-stepper :min="1" :max="detailData.canUseCodeList?.length" class="martp12" v-model="dialogObj.verifyCount" />
      <van-button class="martp12" @click="dialogObj.verifyCount = detailData.canUseCodeList?.length" type="primary" size="small">全 部 </van-button>
    </div>
  </van-dialog>
</template>
<script lang="ts" setup>
import { showToast } from '@nutui/nutui'
import clipboard3 from 'vue-clipboard3'
const { toClipboard } = clipboard3()
const route = useRoute()
const router = useRouter()
const detailData = ref<any>({})
const vcode = ref<any>(route.query.code || '')
const dialogObj = ref<any>({
  failShow: false,
  successObj: {
    show: false,
    type: 'all', //partial//部分 全部
  },
  couponId: '',
  resultList: [], //核销结果
  verfiyList: [],
  verifyShow: false,
  verifyCount: 1,
})
const use_Router = useRouter()
onMounted(() => {
  getDetailByCode()
})
const getDetailByCode = async () => {
  const res: any = await mtGetDetailByCodeAPI({
    code: vcode.value,
    mallId: useUserStore().mid,
    shopId: useUserStore().sid,
  })
  if (res?.d?.bizCode === 1) {
    res.d.data.verifyDesc = useUserStore()?.name
    detailData.value = res?.d?.data
    dialogObj.value.verifyCount = res.d?.data.canUseCodeList?.length
    // if (res?.data?.canuse) {
    // } else {
    //   showToast.fail(res?.data?.canNotUseDesc || '不可核销')
    // }
  } else {
    showToast.fail(res?.d?.msg || '不可核销')
  }
}

//弹框确认控制按钮
const confirmHandler = async () => {
  if (dialogObj.value.verifyShow) {
    //确认核销
    const res: any = await mtOperateUseAPI({
      mallId: useUserStore().mid,
      shopId: useUserStore().sid,
      codeList: detailData.value.canUseCodeList?.slice(0, dialogObj.value.verifyCount),
    })
    dialogObj.value.verifyShow = false
    if (res?.d.bizCode === 1) {
      const verifyResult = res?.d?.data
      let successCount = 0
      verifyResult?.forEach((item: any) => {
        if (item.bizCode != 1) {
          item.desc = `${item.code}核销失败原因：${item.bizMsg}`
        } else {
          successCount += 1
          item.desc = `${item.code}核销成功`
        }
      })
      dialogObj.value.resultList = verifyResult
      dialogObj.value.couponId = res.d?.data?.couponId
      if (successCount === 0) {
        //全部失败
        dialogObj.value.failShow = true
      } else {
        dialogObj.value.successObj = {
          show: true,
          type: successCount === dialogObj.value.verifyCount ? 'all' : 'part',
        }
      }
    } else {
      dialogObj.value.failShow = true
    }
  } else {
    //核销成功（返回）
    openNewPage(`${config.local}/m/butler/meituan/couponVerify`, router)
  }
}
//弹框取消控制按钮
const cancelHandler = async () => {
  if (dialogObj.value.successObj.show) {
    //查看详情
    openNewPage(`${config.local}/m/butler/meituan/verifyList?keywords=${vcode.value}`, router)
  } else {
    // openNewPage(`${config.local}/m/butler/meituan/couponVerify?code=${vcode.value}`, router)
  }
}
const handlebtmBtns = () => {
  if (detailData.value.canUse) {
    dialogObj.value.verifyShow = true
  }
}
async function handleCapyData(copytext: any) {
  try {
    await toClipboard(copytext + '')
    showToast.success('复制成功')
  } catch {
    showToast.fail('复制失败')
  }
}
</script>
<style lang="scss" scoped>
.wrap {
  background: #f4f4f4;
  height: 100vh;
  margin-top: 12px;
  .wrapView {
    padding-bottom: 100px;
  }
}
.diabox {
  padding: 24px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  .diaimg {
    width: 100px;
    height: 100px;
  }
  .dia-rows {
    display: flex;
    align-items: center;
    font-size: 14px;
    margin-bottom: 6px;
    color: #38adff;

    .dia-rows-sub {
      color: #303133;
      width: 80px;
      text-align: right;
      vertical-align: top;
      margin-right: 8px;
    }
    .dia-row-sub12 {
      text-align: left;
      width: 240px;
    }
  }
}
.verify-tips {
  position: fixed;
  left: 0;
  width: 100%;
  bottom: 64px;
  height: 32px;
  line-height: 32px;
  font-size: 12px;
  color: #3aa0ff;
  background: rgba(58, 160, 255, 0.3);
  text-align: center;
}
.icon-copy {
  font-size: 12px;
}
</style>
