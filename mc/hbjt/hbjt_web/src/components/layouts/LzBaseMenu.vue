<template>
  <div
    class="lz-menu"
  >
    <div
      class="lz-menu-title"
    >
      <img src="@/assets/images/jtLogo.png" alt="">
      <!--      <transition name="collapse">-->
      <!--        <span v-show="!isCollapse">中升管理系统</span>-->
      <!--      </transition>-->
      <span v-show="!isCollapse">交投后台管理系统</span>

    </div>
    <el-scrollbar>
      <div class="scroll-wrapper">
        <el-aside :width="isCollapse ? '64px' : '200px'">
          <el-menu
            class="menu-collapse"
            :collapse="isCollapse"
            :default-active="route.path"
            :collapse-transition="false"
            :unique-opened="true"
            text-color="var(--lz-menu-text-color)"
            @select="selectMenu"
            router
          >
            <lz-base-menu-item :menu-list="menuList" />
          </el-menu>
        </el-aside>
      </div>
    </el-scrollbar>
  </div>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia';
import { useSideStore } from '@/store/side';
import { routeData } from '@/utils/menuList';

const route = useRoute();
const router = useRouter();

const props = defineProps(['pem']);

const sideStore = useSideStore();

const { isCollapse } = storeToRefs(sideStore);

const hasPermission = (perms: string[], r: any) => {
  if (r.meta && r.meta.perms) {
    if (r.meta.perms.includes('developer')) {
      if (perms.includes('developer')) {
        return true;
      }
      return false;
    }
    if (perms.includes('*')) {
      return true;
    }
    return perms.some((perm) => r.meta.perms.includes(perm));
  }
  return true;
};

const filterAsyncRouter = (routes: any, perms: string[]) => {
  const res: any = [];
  routes.forEach((r: any) => {
    const tmp = { ...r };
    if (tmp.children) {
      tmp.children = filterAsyncRouter(tmp.children, perms);
      if (tmp.children && tmp.children.length > 0) {
        res.push(tmp);
      }
    } else if (hasPermission(perms, tmp)) {
      res.push(tmp);
    }
  });
  return res;
};

const menuList = computed(() => filterAsyncRouter(routeData, props.pem));
const selectMenu = (name: string) => {
  router.push(name);
};

</script>
<style lang="scss" scoped>

.lz-menu {
  display: flex;
  flex-direction: column;

  .lz-menu-title {
    display: flex;
    align-items: center;
    padding: 0 20px;
    color: var(--color);
    font-weight: bolder;
    height: 54px;

    img {
      width: 24px;
    }
    span {
      margin-left: 10px;
      font-size: 15px;
    }
  }
  .menu-collapse:not(.el-menu--collapse) {
    width: 200px;
  }
}

.scroll-wrapper {
  flex-grow: 1;
  flex-shrink: 1;
  overflow-y: auto;
}
.collapse-enter-active, .collapse-leave-active  {
  transition: all 0.3s ease-in-out;
}
.collapse-enter-from,
.collapse-leave-to {
  transform: translateX(-10px);
  opacity: 0;
}
.el-menu--collapse {
  :deep(.el-sub-menu__title) {
    span {
      display: none;
    }
    .el-sub-menu__icon-arrow {
      display: none;
    }
  }
}
.el-aside {
  transition:  width 0.1s;
}
.el-menu {
  border-right: none!important;
  :deep(.el-menu-item) {
    &:hover {
      background-color: transparent;
    }
  }
  :deep(.el-sub-menu.is-active) {
    &>.el-sub-menu__title {
      color: var(--lz-menu-text-active-color) !important;
    }
  }
  :deep(.is-active) {
    .el-menu-item {
      background: var(--lz-menu-item-bg-color);
    }
    .el-menu-item.is-active{
      background: var(--el-color-primary);
      color: white;
    }
    .el-menu-item:hover:not(.is-active) {
      color: var(--lz-menu-text-active-color) !important;
    }
  }
}

</style>
