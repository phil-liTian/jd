<!--
 * @Author: phil
 * @Date: 2025-12-05 13:53:10
-->
<template>
  <div :class="`${prefixCls}-single-menu`">
    <div :class="`${prefixCls}-logo-container`">
      <a
        :class="`${prefixCls}-logo-link flexCenter`"
        :href="homeUrl"
      >
        <img
          :src="formatimg(menuConfig.nameIcon, 150, 50)"
          v-if="menuConfig.nameIcon"
        />
      </a>
    </div>
    <el-menu :default-active="defaultActive">
      <el-sub-menu
        v-for="menuItem in menuConfig.menuList"
        :key="menuItem.id"
        :index="menuItem.id.toString()"
      >
        <template #title>
          <span>{{ menuItem.name }}</span>
        </template>
        <el-menu-item
          v-for="subMenuItem in menuItem.childMenuList"
          :key="subMenuItem.id"
          :index="subMenuItem.id.toString()"
        >
          <MenuItem
            :menu-item="subMenuItem"
            :prefix-cls="prefixCls"
            :menu-identify="menuIdentify"
            @menu-click="emits('menuClick', $event)"
          />
        </el-menu-item>
      </el-sub-menu>
    </el-menu>
  </div>
</template>

<script setup>
  import { computed, defineProps, onMounted } from 'vue';
  import { propTypes } from '@/utils/propTypes';
  import { useMenu } from '../../hooks/useMenu';
  import MenuItem from './MenuItem.vue';
  import { flatMenuList } from '../../helper';
  const emits = defineEmits(['menuClick']);
  const { formatimg, homeUrl, handleMenuItemClick } = useMenu(emits);
  const props = defineProps({
    menuConfig: propTypes.object.def({}),
    prefixCls: propTypes.string,
    menuIdentify: propTypes.string,
  });

  const menuList = computed(() => {
    return flatMenuList(props.menuConfig.menuList);
  });

  const defaultActive = computed(() => {
    const id = menuList.value.find(v => v.url === location.href)?.id;
    return id ? id.toString() : '';
  });
</script>

<style lang="less">
  @import '@/design/var/index.less';
  @prefix-cls: ~'@{namespace}-layout-menu';
  .@{prefix-cls} {
    &-logo-container {
      padding-bottom: 20px;
    }

    &-logo-link {
      display: block;
      height: 60px;
      background-color: #3295fa;
      padding-top: 10px;
      text-align: center;
      cursor: pointer;
    }
    &-single-menu {
      width: 100%;

      > .el-menu {
        border-right: none;
        height: calc(100vh - 80px);
        overflow-y: auto;

        &::-webkit-scrollbar {
          width: 6px;
          height: 6px;
        }
        &::-webkit-scrollbar-track {
          background: white;
        }
        &::-webkit-scrollbar-thumb {
          background-color: #dadbdd;
          background-clip: padding-box;
          min-height: 28px;
          border-radius: 10px;
        }
        &::-webkit-scrollbar-thumb:hover {
          background-color: #a0a0a0;
        }
        .el-sub-menu {
          &__title {
            height: 40px;
            line-height: 40px;
            padding: 0 25px 0 35px !important;
            font-size: 16px;
            color: #303133;
          }
          .el-sub-menu__icon-arrow {
            right: auto;
            left: 10px;
            font-size: 14px;
          }

          .el-menu-item {
            height: 40px;
            line-height: 40px;
            font-size: 16px;
          }
        }
      }
    }
  }
</style>
