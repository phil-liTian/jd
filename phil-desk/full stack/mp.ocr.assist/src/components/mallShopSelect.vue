<template>
  <div class="s-search" style="text-align: left;">
    选择商场：
    <el-select v-model="selectId" filterable style="width: 360px;">
      <el-option v-for="(item, index) in mallList"
        :key="index"
        :label="item.label"
        :value="item.value">
      </el-option>
    </el-select>
  </div>
  <template v-for="(item, index) in mallList">
    <shopSelect 
      v-show="item.value === selectId"
      :ref="el => (refs[index] = el)"
      :showCancelBtn="false"
      :showConfirmBtn="false"
      :data="item.shopIdList"
      :mid="item.value"/>
  </template>
    
  <div class="dialog-footer" style="text-align: right;">
    <span slot="footer" class="dialog-footer">
      <el-button v-if="showCancelBtn" @click="handleCancel">取 消</el-button>
      <el-button type="primary" @click="handleConfirm" v-if="showConfirmBtn">确 定</el-button>
    </span>
  </div>
</template>

<script lang="ts" setup>
import { defineProps, ref, computed, onMounted } from 'vue'
import shopSelect from '@/components/shopSelect.vue'
const emits = defineEmits(['select'])
const props = defineProps({
  mallOptions: {
    type: Array,
    default: () => {
      return [];
    }
  },
  showCancelBtn: {
    type: Boolean,
    default: true
  },
  showConfirmBtn: {
    type: Boolean,
    default: true
  }
})
const selectId = ref('')
const mallList = ref([])
const refs: any = ref([])

const getSelectShop = ({data}) => {
  
}

const handleCancel = () => {
  emits("select", { operationType: 'cancel', data: [] });
}

const handleConfirm = () => {
  let shopItemList = []
  mallList.value.forEach((f, i) => {
    const _data = refs.value[i].getData()
    shopItemList.push({
      mallId: f.value,
      shopIdList: [..._data]
    })
  })
  
  emits("select", { operationType: 'confirm', data: shopItemList });
}

onMounted(() => {
  if(props.mallOptions?.length) {
    mallList.value = JSON.parse(JSON.stringify(props.mallOptions))
    selectId.value = mallList.value[0].value
  }
})
</script>