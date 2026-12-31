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
      <el-col :span="15">
        22
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        下单时间:
      </el-col>
      <el-col :span="15">
        22
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        服务区:
      </el-col>
      <el-col :span="15">
        22
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        物品分类:
      </el-col>
      <el-col :span="15">
        22
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        遗失日期:
      </el-col>
      <el-col :span="15">
        22
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        物品描述:
      </el-col>
      <el-col :span="15">
        22
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        物品图片:
      </el-col>
      <el-col :span="15">
        22
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        联系人:
      </el-col>
      <el-col :span="15">
        22
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        联系人手机号:
      </el-col>
      <el-col :span="15">
        22
      </el-col>
    </el-row>

    <el-row>
      <el-col :span="5">
        订单状态:
      </el-col>
      <el-col :span="15">
        22
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="5">
        失物状态:
      </el-col>
      <el-col :span="15">
        22
      </el-col>
    </el-row>


    <template #footer>
      <div class="dialog-footer">
        <el-button
          type="primary"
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
</script>

<style lang="scss" scoped>
.el-row {
    margin-bottom: 15px;
}
</style>