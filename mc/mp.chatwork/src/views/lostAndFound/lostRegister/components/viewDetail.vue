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
        下单时间:
      </el-col>
      <el-col :span="19">
        {{ infoData.createTime }}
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
        遗失日期:
      </el-col>
      <el-col :span="19">
        {{ infoData.time }}
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        遗失地点:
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
      <el-col :span="19">
        <el-image
        class="image-style"
          v-for="(photo, index) in infoData.photos"
          :key="index"
          :src="photo"
          preview-teleported
          fit="cover"
          :z-index="999999"
          :preview-src-list="infoData.photos"
        />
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
        联系人手机号:
      </el-col>
      <el-col :span="19">
        {{ infoData.mobile }}
      </el-col>
    </el-row>

    <el-row>
      <el-col :span="5">
        订单状态:
      </el-col>
      <el-col :span="19">
        {{ orderStatusMap[infoData.orderStatus] }}
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        失物状态:
      </el-col>
      <el-col :span="19">
        {{ lostArticleStatusMap[infoData.lostArticleStatus] }}
      </el-col>
    </el-row>


    <template #footer>
      <div class="dialog-footer">
        <el-button
          type="primary"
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

const show = defineModel<boolean>('show')
// 订单状态
 const orderStatusMap = {
    '1': '正常',
    '2': '关闭',
    '-2':'管理员取消',
    '-1':'已取消'
}

const lostArticleStatusMap = {
    '-1': '未找到',
    '1': '已找到'
}
 defineProps({
  infoData:{
    type:Object,
    default:()=>{}
  }
 })
</script>

<style lang="scss" scoped>
.el-row {
    margin-bottom: 15px;
}
.image-style{
  width: 80px;
  height: 80px;
  margin-right: 20px;
}
</style>