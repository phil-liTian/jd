<template>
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
            <el-button type="text" :icon="Link" link v-if="item.fileList.length" @click="downloadFiles(item.fileList)">下载{{item.fileList.length}}份合同附件</el-button>
          </div>
          <div class="rsl_descriptions_item">
            <label>甲方合同主体：</label>
            <span>{{ item.partyFirstList?.length ? item.partyFirstList.map(m => m.name).join(';') : '暂无' }}</span>
          </div>
          <div class="rsl_descriptions_item">
            <label>乙方合同主体：</label>
            <span>{{ item.partySecondName }}</span>
          </div>
          <div class="rsl_descriptions_item">
            <label>合同金额：</label>
            <span>{{ item.contractDecimal }}（元）</span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { Link } from '@element-plus/icons-vue'
import { downloadFile } from '@/utils/download'
defineProps(['formData'])

const downloadFiles = (files) => {
  if(files && files.length) {
    files.forEach(f => {
      const { url, name } = f
      downloadFile(url, name)
    })
  }
}
</script>