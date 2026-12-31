<template>
  <div v-for="(menu, index) in menuList" :key="index">
    <!-- 父节点 -->
    <template v-if="isParent(menu)">
      <el-sub-menu :key="index" :index="menu.to || menu.group">
        <template #title>
          <el-icon v-if="menu.icon && !menu.icon.includes('iconfont')">
            <component :is="menu.icon" />
          </el-icon>
          <i v-else :class="menu.icon" class="ali-icon" />
          <span>{{ menu.name }}</span>
        </template>
        <!-- 递归调用 -->
        <lz-base-menu-item :menu-list="menu.children" />
      </el-sub-menu>
    </template>
    <template v-else>
      <el-menu-item :key="index" :index="menu.to || menu.group" v-if="menu.name !== '首页'">
        <el-icon v-if="menu.icon">
          <component :is="menu.icon" />
        </el-icon>
        <template #title>{{ menu.name }}</template>
      </el-menu-item>
    </template>
  </div>
</template>

<script>
export default {
  name: 'lz-base-menu-item',
  props: {
    menuList: {
      type: Array,
      default: () => [],
    },
  },
  methods: {
    isParent(menu) {
      const { children = [] } = menu;
      return children.length;
    },
  },
};
</script>=
<style lang="scss" scoped>
.ali-icon {
  font-size: 20px;
  margin-right: 7px;
  margin-left: 2px;
}
</style>
