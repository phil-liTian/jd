<template>
  <div class="cl-page" v-if="hasCardLevel">
    <div>
      <el-button type="primary" @click="selectHandle(1)">全 选</el-button>
      <el-button type="primary" plain @click="selectHandle(0)">清 除</el-button>
    </div>
    <div class="cl-table">
      <div class="cl-t-title">可查看卡级</div>
      <div class="cl-b">
        <div class="clb-l">当前卡级</div>
        <div class="clb-r">
          <div class="clb-r-t no-border">
            <div class="item">卡名称</div>
            <div class="item" v-for="(item, index) in cardList" :key="index">
              <span>{{ item.title }}</span>
            </div>
          </div>
          <div class="clb-r-t" v-for="(item, index) in cardList" :key="index">
            <div class="item">{{ item.title }}</div>
            <div class="item" v-for="(_item, _index) in cardList[index].values" :key="_index">
              <el-checkbox v-model="_item.values" :disabled="_item.checked" />
            </div>
          </div>
        </div>
      </div>
    </div>
    <div class="btn-box">
      <el-button type="primary" size="default" @click="save" :loading="saveLoading">保 存</el-button>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { reactive, ref, onMounted, watch } from 'vue'
import { getMemberCardConfigEquitySetting, getMemberCards, memberCardConfigEquitySettingSave } from '@/api/member'
import { useStore } from 'vuex'
import { ElMessage } from 'element-plus'

const mallId = useStore().getters.mallId

const cardList = ref([])
const configId = ref('')
const saveLoading = ref(false)
const save = async () => {
  const memberCardConfigEquitySettingList = cardList.value.map(m => {
    return {
      memberCardConfigId: m.cardConfigId,
      visibilityCardTypeIds: m.values.filter(f => f.values).map(_m => _m.cardConfigId)
    }
  })
  const params = {
    mallId,
    memberCardConfigEquitySettingList,
  }
  if(configId.value) {
    params.id = configId.value
  }
  saveLoading.value = true
  const res: any = await memberCardConfigEquitySettingSave(params)
  saveLoading.value = false
  if(res.m === 1) {
    ElMessage.success('保存成功')
  }else {
    ElMessage.error(res.d.msg)
  }
}

const hasCardLevel = ref(false)
const getMessage = async () => {
  const res: any = await getMemberCardConfigEquitySetting({ mallId })
  let selectedCards = []
  if(res.m === 1 && res.d) {
    selectedCards = res.d.data?.memberCardConfigEquitySettingDetailList || []
    configId.value = res.d.data?.id
  }
  const cards: any = await getMemberCards({ mallId })
  if(cards.m === 1 && cards.d) {
    cardList.value = cards.d.data?.map(m => {
      return {
        title: m.title,
        cardConfigId: m.cardConfigId,
        values: cards.d.data.map(_m => {
          const item = selectedCards.find(f => f.memberCardConfigId === m.cardConfigId)
          const cardsIds = item?.visibilityCardTypeIds || []
          return {
            title: _m.title,
            cardConfigId: _m.cardConfigId,
            values: cardsIds.includes(_m.cardConfigId) || _m.cardConfigId === m.cardConfigId,
            checked: _m.cardConfigId === m.cardConfigId
          }
        })
      }
    })
    if(cardList.value?.length) {
      hasCardLevel.value = true
    }
  }
}

const selectHandle = (t: number) => {
  cardList.value.forEach(f => {
    f.values.forEach(_f => {
      if(_f.checked) return
      _f.values = t === 1
    })
  })
}

onMounted(() => {
  getMessage()
})
</script>

<style lang="scss">
.cl-page {
  padding: 20px 40px;
}
.cl-table {
  border: 1px solid #e4e7ed;
  margin-top: 20px;
  color: #666;
  .cl-t-title {
    text-align: center;
    line-height: 36px;
    border-bottom: 1px solid #e4e7ed;
  }
  .cl-b {
    display: flex;
    align-items: center;
    width: 100%;
    .clb-l {
      flex: none;
      width: 80px;
      text-align: center;
    }
    .clb-r {
      flex: 1;
      border-left: 1px solid #e4e7ed;
    }
  }
  .clb-r-t {
    border-top: 1px solid #e4e7ed;
    display: flex;
    width: 100%;
    align-items: center;
    &.no-border {
      border: none;
      align-items: stretch;
      .item {
        display: flex;
        flex-direction: column;
        justify-content: center;
      }
    }
    .item {
      flex: 1;
      text-align: center;
      padding: 8px;
      border-left: 1px solid #e4e7ed;
      &:first-child {
        border: none;
        width: 120px;
        flex: none;
      }
    }
  }
}
.btn-box {
  text-align: center;
  margin-top: 40px;
}
</style>