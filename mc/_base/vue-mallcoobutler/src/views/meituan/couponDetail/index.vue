<template>
  <div class="wrap">
    <div class="wrapview">
      <van-cell-group inset class="martp12">
        <van-cell>
          <template #title>
            <van-row :gutter="12">
              <div class="dgnameBox">
                <div class="dgname">{{ detailData.dgName }}</div>
                <div @click="handleCapyData(detailData.dgName)" class="icon icon-copy"></div>
              </div>
            </van-row>
          </template>
          <template #value>
            <div style="color: #38adff">{{ useStatusObj[detailData.useState] || '' }}</div>
          </template>
        </van-cell>
        <van-cell :value="detailData.mtOrderId">
          <template #title>
            <van-row :gutter="12">
              <van-col>用户订单号</van-col>
              <van-col>
                <div @click="handleCapyData(detailData.mtOrderId)" class="icon icon-copy"></div>
              </van-col>
            </van-row>
          </template>
        </van-cell>

        <template v-if="!!detailData.oldCode">
          <van-cell>
            <template #title>
              <van-row :gutter="12">
                <van-col>原券码</van-col>
                <van-col>
                  <div @click="handleCapyData(detailData.oldCode)" class="icon icon-copy"></div>
                </van-col>
              </van-row>
            </template>
            <template #value>
              <div class="codethrogh">{{ detailData.oldCode }}</div>
            </template>
          </van-cell>
          <van-cell :value="detailData.code">
            <template #title>
              <van-row :gutter="12">
                <van-col>新发券码</van-col>
                <van-col>
                  <div @click="handleCapyData(detailData.code)" class="icon icon-copy"></div>
                </van-col>
              </van-row>
            </template>
          </van-cell>
        </template>
        <template v-else>
          <van-cell :value="detailData.code">
            <template #title>
              <van-row :gutter="12">
                <van-col>券码</van-col>
                <van-col>
                  <div @click="handleCapyData(detailData.code)" class="icon icon-copy"></div>
                </van-col>
              </van-row>
            </template>
          </van-cell>
        </template>
        <van-cell :value="detailData.mtOrderId">
          <template #title>
            <van-row :gutter="12">
              <van-col>团单ID</van-col>
              <van-col>
                <div @click="handleCapyData(detailData.dgMtId)" class="icon icon-copy"></div>
              </van-col>
            </van-row>
          </template>
        </van-cell>
      </van-cell-group>
      <van-cell-group inset class="martp12">
        <van-cell title="" :value="detailData.mobile">
          <template #title><div style="font-weight: 500; font-size: 20px">用户信息</div></template>
        </van-cell>
      </van-cell-group>
      <van-cell-group inset class="martp12" v-if="detailData?.couponLifeCycleModelList?.length">
        <van-cell title="">
          <template #title><div style="font-weight: 500; font-size: 20px">生命周期记录</div></template>
        </van-cell>
        <van-steps direction="vertical" :active="detailData.couponLifeCycleModelList?.length - 1">
          <van-step v-for="(item, index) in detailData.couponLifeCycleModelList" :key="index">
            <div class="stepdis">
              <div>{{ item.leftTit }}</div>
              <div v-if="index != 0">{{ item.rightTit }}</div>
            </div>
            <div class="stepdis">
              <div>{{ item.leftSub }}</div>
              <div v-if="index != 0">{{ item.rightSub }}</div>
            </div>
          </van-step>
        </van-steps>
      </van-cell-group>
    </div>
    <div v-if="!detailData.canCancelUse && !!detailData.canNotCancelUseDesc" class="verify-tips">
      {{ detailData.canNotCancelUseDesc }}
    </div>
    <div class="fixb_btn">
      <div :class="['button', 'btn2', { disabled: !detailData.canCancelUse }]" @click="handlebtmBtns">我要撤销核销</div>
    </div>
  </div>
  <van-dialog v-model:show="dialogObj.statusObj.show" title="" confirm-button-text="知道了" @confirm="confirmHandler">
    <div class="diabox">
      <template v-if="dialogObj.statusObj.type === 'success'">
        <van-icon name="passed" style="font-size: 70px; color: green" />
        <van-row style="font-size: 20px; font-weight: 600; margin-top: 24px">撤销核销成功</van-row>
      </template>
      <template v-else>
        <van-icon style="font-size: 70px; color: red" name="close" />
        <van-row style="font-size: 20px; font-weight: 600; margin-top: 24px">撤销核销失败</van-row>
        <van-row>{{ dialogObj.statusObj.text }}</van-row>
      </template>
    </div>
  </van-dialog>

  <van-dialog v-model:show="dialogObj.verifyShow" title="请确认是否撤销核销" show-cancel-button cancel-button-text="放弃撤销" confirm-button-text="确认撤销" @cancel="cancelHandler" @confirm="confirmHandler">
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
        <div class="dia-rows-sub">所属用户:</div>
        <div class="dia-row-sub12 van-multi-ellipsis--l2">{{ detailData.canuseCodeList?.length }}</div>
      </div>
      <div class="dia-wxinfo">
        <text>请告知用户: 1. 撤销核销后将重新发放相同数量新券码给用户，继承原先有效期，可在有效期内继续使用 2.如未使用将在券过期后由美团点评平台退款</text>
      </div>
    </div>
  </van-dialog>
</template>
<script lang="ts" setup>
import { showToast } from '@nutui/nutui'
import clipboard3 from 'vue-clipboard3'
const { toClipboard } = clipboard3()
const route = useRoute()
const router = useRouter()
const couponId = ref(route.query.couponId || '')
const detailData = ref<any>({})
const dialogObj = ref<any>({
  statusObj: {
    show: false,
    status: 'success', //fail
    text: '',
  },
  verifyShow: false,
})
const useStatusObj = ref<any>({
  1: '未使用',
  2: '已使用',
  3: '已过期',
  4: '已退款 （未消费退款）',
  5: '退款中',
  6: '已退款 （已消费退）',
})
const couponChangeObj = ref<any>({
  1: '用户购买',
  2: '核销',
  3: '撤销核销',
  4: '过期',
  5: '退款中',
  6: '已消费退',
  7: '状态变更',
})
const use_Router = useRouter()
onMounted(() => {
  getDetailByCode()
})
const getDetailByCode = async () => {
  const res: any = await mtGetDetailByCodeAPI({
    couponId: couponId.value,
    mallId: useUserStore().mid,
    shopId: useUserStore().sid,
  })
  if (res.d?.bizCode === 1) {
    res.d?.data?.couponLifeCycleModelList?.forEach((item: any) => {
      item.leftTit = couponChangeObj.value[item.changeType]
      item.leftSub = item.createTime
      item.rightTit = item.changeIdenName
      item.rightSub = item.creator
    })
    detailData.value = res.d.data
  } else {
    showToast.fail(res?.d?.msg || '查询失败')
  }
}
//弹框确认控制按钮
const confirmHandler = async () => {
  if (dialogObj.value.verifyShow) {
    //确认核销
    const res: any = await mtCancelUseAPI({
      mallId: useUserStore().mid,
      shopId: useUserStore().sid,
      couponId: couponId.value,
    })
    dialogObj.value.verifyShow = false
    if (res?.m === 1 && res?.d?.bizCode === 1) {
      dialogObj.value.statusObj = {
        show: true,
        type: 'success',
        text: '',
      }
    } else {
      dialogObj.value.statusObj = {
        show: true,
        type: 'fail',
        text: res.d?.msg || '撤销核销失败',
      }
    }
  } else {
    getDetailByCode()
    //撤销核销
    // dialogObj.value.statusObj = {
    //   show: false,
    //   type: 'success',
    //   text: '',
    // }
  }
}
//弹框取消控制按钮
const cancelHandler = async () => {
  if (dialogObj.value.verifyShow.show) {
    dialogObj.value.verifyShow = false
  } else {
    //隐藏弹框刷新接口
    dialogObj.value.status = {
      show: false,
      status: 'success',
      text: '',
    }
    getDetailByCode()
  }
}
const handlebtmBtns = () => {
  if (detailData.value.canCancelUse) {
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
  height: 100vh;
  .wrapview {
    padding-bottom: 100px;
    .dgnameBox {
      display: flex;
      align-items: center;
      justify-content: center;
      .dgname {
        font-weight: 500;
        font-size: 24px;
        max-width: 220px;
        @include ellipsis(1);
        margin-right: 8px;
      }
    }
  }
}
.stepdis {
  display: flex;
  justify-content: space-between;
  font-size: 14px;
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
  .dia-wxinfo {
    background: rgba(56, 173, 255, 0.1);
    border-radius: 8px;
    font-size: 14px;
    color: #38adff;
    padding: 12px 16px;
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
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
.codethrogh {
  color: #999;
  text-decoration: line-through;
}
.icon-copy {
  font-size: 12px;
}
</style>
