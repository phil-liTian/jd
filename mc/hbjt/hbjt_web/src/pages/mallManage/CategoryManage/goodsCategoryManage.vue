<template>
  <div class="lz-pane">
    <el-tabs v-model="goodsType" @tab-click="handleClick">
      <el-tab-pane label="餐饮" name="5">
        <CateringGoods />
      </el-tab-pane>
      <!--      <el-tab-pane label="住宿" name="6">-->
      <!--        <RoomingGoods></RoomingGoods>-->
      <!--      </el-tab-pane>-->
    </el-tabs>
  </div>
</template>

<script>
import CateringGoods from '@/pages/mallManage/CategoryManage/cateringGoods.vue';

export default {
  name: 'goodsCategoryManage',
  components: {
    CateringGoods,
  },
  data() {
    return {
      goodsType: '5',
    };
  },
  methods: {
    handleClick(tab, event) {
      console.log(tab, event);
    },
  },
};

</script>

<style scoped lang="scss">

</style>
