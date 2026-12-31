<!--
 * @Author: phil
 * @Date: 2025-12-05 13:53:16
-->
<template>
  <div :class="`${prefixCls}-double-menu`">
    <div class="left-menu">
      <img
        class="sys-icon"
        :src="formatimg(menuConfig.sysIcon)"
        v-if="menuConfig.sysIcon"
      />
      <span
        v-for="menuItem in menuConfig.menuList"
        :key="menuItem.id"
        :class="{ active: activeMenu1 === menuItem.id }"
        @click="handleSideMenuClick(menuItem)"
        class="menu-item flexCenter"
      >
        <span
          class="menu-icon"
          :style="{ background: `url(${formatimg(menuItem.icon)}) ${activeMenu1 === menuItem.id ? 'left' : 'right'} center / auto 90% no-repeat` }"
        ></span>
        {{ menuItem.name }}</span
      >
    </div>

    <div class="right-menu">
      <div class="name-icon-wrapper">
        <a :href="homeUrl">
          <img
            v-if="menuConfig.nameIcon"
            :src="formatimg(menuConfig.nameIcon)"
          />
        </a>
      </div>
      <el-menu>
        <el-sub-menu
          v-for="menuItem in showSubMenuList"
          :key="menuItem.id"
          :index="menuItem.id.toString()"
        >
          <template #title>{{ menuItem.name }}</template>
          <template v-if="menuItem.childMenuList.length">
            <el-menu-item
              v-for="subMenuItem in menuItem.childMenuList"
              :key="subMenuItem.id"
              :index="subMenuItem.id.toString()"
            >
              <MenuItem
                :menu-item="subMenuItem"
                :menu-identify="menuIdentify"
                :prefix-cls="prefixCls"
              />
            </el-menu-item>
          </template>
          <el-menu-item v-else>{{ menuItem.name }}</el-menu-item>
        </el-sub-menu>
      </el-menu>
    </div>
  </div>
</template>

<script setup>
  import { computed, nextTick, onMounted, ref, watch, defineEmits } from 'vue';
  import { propTypes } from '@/utils/propTypes';
  import { useMenu } from '../../hooks/useMenu';
  import MenuItem from './MenuItem.vue';
  const emits = defineEmits(['menuClick', 'toggle']);
  const { formatimg, homeUrl } = useMenu(emits);
  const props = defineProps({
    menuConfig: propTypes.object.def({}),
    prefixCls: propTypes.string,
    menuIdentify: propTypes.string,
  });

  const activeMenu1 = ref(571);
  const showSubMenuList = computed({
    get() {
      const { menuList } = props.menuConfig;

      return menuList?.find(v => v.id === activeMenu1.value)?.childMenuList || [];
    },
    set(value) {
      return true;
    },
  });

  const handleSideMenuClick = (menuItem, menuId) => {
    const { menuList } = props.menuConfig;

    activeMenu1.value = menuId ? menuId : menuItem.id;

    showSubMenuList.value = menuList.find(v => v.id === menuItem.id)?.childMenuList || [];
  };

  watch(
    () => showSubMenuList.value,
    list => {
      emits('toggle', !!list.length);
    }
  );
</script>

<style lang="less">
  @import '@/design/var/index.less';
  @prefix-cls: ~'@{namespace}-layout-menu';
  .@{prefix-cls} {
    &-double-menu {
      display: flex;
      height: 100%;
      .left-menu {
        display: flex;
        flex-direction: column;
        align-items: center;
        min-width: 90px;
        max-width: 90px;
        height: 100%;
        background-color: #4a90e2;
        overflow: hidden;

        .sys-icon {
          width: 42px;
          height: 42px;
          border-radius: 9px;
          margin: 10px 0;
        }
        .menu-item {
          // display: block;
          // width: 90px;
          // height: 42px;
          // line-height: 42px;
          // white-space: nowrap;
          // cursor: pointer;
          // text-align: center;
          // color: #fff;
          // overflow: hidden;
          // font-size: 14px;
          // text-overflow: ellipsis;
          display: flex;
          justify-content: space-between;
          align-items: center;
          width: 90px;
          height: 42px;
          line-height: 42px;
          padding: 11px 17px;
          color: #fff;
          overflow: hidden;
          white-space: nowrap;
          text-overflow: ellipsis;
          cursor: pointer;

          &.active {
            background-color: #fff;
            color: #409eff;
          }

          .menu-icon {
            display: inline-block;
            min-width: 20px;
            max-width: 20px;
            height: 20px;
            line-height: normal;
            opacity: 0.82;
            overflow: hidden;
            margin-right: 4px;
          }
        }
      }

      .right-menu {
        .name-icon-wrapper {
          display: flex;
          align-items: center;
          justify-content: center;
          height: 60px;
        }
        .el-menu {
          width: 150px;
          height: calc(100% - 60px);
          overflow-x: hidden;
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

          .el-sub-menu__title {
            height: 40px;
          }
          &-item {
            height: 40px;
            line-height: 40px;
          }
        }
      }
    }
  }
</style>
