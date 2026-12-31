<template>
  <el-dialog
    v-model="show"
    title="查看详情"
    width="500"
  >
    <el-row>
      <el-col :span="5">
        订单编号:
      </el-col>
      <el-col :span="19">
        {{ infoData.orderNo }}
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        服务区:
      </el-col>
      <el-col :span="19">
        {{ infoData.serviceAreaName }}
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        物品分类:
      </el-col>
      <el-col :span="19">
        {{ infoData.categoryName }}
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        拾捡日期:
      </el-col>
      <el-col :span="19">
        {{ infoData.time }}
      </el-col>
    </el-row>

    <el-row>
      <el-col :span="5">
        拾捡地点:
      </el-col>
      <el-col :span="19">
        {{ infoData.address }}
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        物品描述:
      </el-col>
      <el-col :span="19">
        {{ infoData.desc }}
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        物品图片:
      </el-col>
      <el-col :span="18">
        <template
          v-for="(url, index) in infoData.photos"
          :key="index"
        >
          <el-image
            class="image-style"
            :src="url"
            :zoom-rate="1.2"
            :max-scale="7"
            :min-scale="0.2"
            :preview-src-list="infoData.photos"
            show-progress
            :initial-index="4"
            fit="cover"
          />
        </template>
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        C端显示图片:
      </el-col>
      <el-col :span="19">
        {{ infoData.displayPicture==1?'不显示':'显示' }}
      </el-col>
    </el-row>

    <el-row>
      <el-col :span="5">
        联系人手机:
      </el-col>
      <el-col :span="19">
        {{ infoData.mobile }}
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        联系人:
      </el-col>
      <el-col :span="19">
        {{ infoData.userName }}
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        领取状态:
      </el-col>
      <el-col :span="19">
        {{ infoData.recruitmentStatus== 1?'未领取':'已领取' }}
      </el-col>
    </el-row>
    <!-- 已领取才显示 -->
    <template v-if="infoData.recruitmentStatus === 2">
      <el-row>
        <el-col :span="5">
          领取人手机:
        </el-col>
        <el-col :span="19">
          {{ infoData.recipientMobile }}
        </el-col>
      </el-row>

      <el-row>
        <el-col :span="5">
          领取人:
        </el-col>
        <el-col :span="19">
          {{ infoData.recipient }}
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="5">
          身份证号:
        </el-col>
        <el-col :span="19">
          {{ infoData.address }}
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="5">
          匹配失物订单:
        </el-col>
        <el-col :span="19">
          {{ infoData.address }}
        </el-col>
      </el-row>
    </template>

    <template #footer>
      <div class="dialog-footer">
        <el-button
          round
          @click="show = false"
        >
          关闭
        </el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import type { LostArticleRegistrationResp } from '@/api/types/hbjt'
const show = defineModel<boolean>('show')
defineProps<{
    infoData: LostArticleRegistrationResp
}>()
</script>

<style lang="scss" scoped>
.el-row {
    margin-bottom: 15px;
}
.image-style{
  width: 80px; 
  height: 80px
}
</style>