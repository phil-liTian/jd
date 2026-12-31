<template>
  <div class="lz-pane">
    <el-tabs v-model="activeName" @tab-click="handleClick">
      <el-tab-pane label="餐饮" name="1">
        <CateringManage v-if="isFirst"></CateringManage>
      </el-tab-pane>
<!--      <el-tab-pane label="住宿" name="2">-->
<!--        <h1 v-if="isSecond">等待开发中</h1>-->
<!--      </el-tab-pane>-->
    </el-tabs>
  </div>
</template>

<script>
import RoomingGoods from '@/pages/mallManage/CategoryManage/roomingGoods.vue';
import CateringManage from '@/pages/mallManage/goodsManage/cateringManage.vue';

export default {
  name: 'otherGoodsManage',
  components: { CateringManage, RoomingGoods },
  data() {
    return {
      activeName: '1',
      isFirst: true,
      isSecond: false,
    };
  },
  methods: {
    handleClick(tab, event) {
      if(tab.props.name === '1'){
        this.isFirst = true;
        this.isSecond = false;
      }else if(tab.props.name === '2'){
        this.isSecond = true;
        this.isFirst = false;
      }
    }
  }
}

</script>

<style scoped lang="scss">

</style>
