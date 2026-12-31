<template>
  <div class="lz-header">
    <div :class="{ 'is-active': isCollapse }" class="hamburger" type="button" @click="handleToggle">
      <el-icon>
        <Expand v-show="isCollapse" />
        <Fold v-show="!isCollapse" />
      </el-icon>
    </div>
    <lz-breadcrumb />
    <div class="user-info">
      <el-dropdown type="primary" @command="handleToggleTheme">
        <div class="el-dropdown-link">
          <el-space wrap>
            <el-icon>
              <Sunrise v-show="isDark" />
              <Sunny v-show="!isDark" />
            </el-icon>
            {{ isDark ? "深色主题" : "浅色主题" }}
            <el-icon class="el-icon--right">
              <arrow-down />
            </el-icon>
          </el-space>
        </div>
        <template #dropdown>
          <el-dropdown-menu>
            <el-dropdown-item :disabled="isDark">
              <el-icon>
                <Sunrise />
              </el-icon>
              深色主题
            </el-dropdown-item>
            <el-dropdown-item :disabled="!isDark">
              <el-icon>
                <Sunny />
              </el-icon>
              浅色主题
            </el-dropdown-item>
          </el-dropdown-menu>
        </template>
      </el-dropdown>
      <el-divider v-if="buttonFlag" direction="vertical" />
      <div>
        <el-text class="hover-text" @click="changeShop" v-if="buttonFlag">切换门店</el-text>
      </div>
      <el-divider direction="vertical" />
      <el-dropdown>
        <div class="el-dropdown-link">
          <el-space wrap>
            <el-icon>
              <User />
            </el-icon>
            {{ user?.name }}
            <el-icon class="el-icon--right">
              <arrow-down />
            </el-icon>
          </el-space>
        </div>
        <template #dropdown>
          <el-dropdown-menu>
            <!--            <el-dropdown-item-->
            <!--              @click="router.push('/exportManager/exportLists')"-->
            <!--            >-->
            <!--              <el-icon>-->
            <!--                <Download />-->
            <!--              </el-icon>-->
            <!--              导出记录-->
            <!--            </el-dropdown-item>-->
            <el-dropdown-item @click="router.push('/sys/Changepassword')">
              <el-icon>
                <Key />
              </el-icon>
              修改密码
            </el-dropdown-item>
            <el-dropdown-item class="text-color-danger" divided @click="handleLogoutClick">
              <el-icon>
                <SwitchButton />
              </el-icon>
              退出登录
            </el-dropdown-item>
          </el-dropdown-menu>
        </template>
      </el-dropdown>
    </div>
  </div>
  <el-dialog v-model="dialogFormTable" width="500px" title="切换门店" center>
    <el-scrollbar v-loading="loadingDialog" class="flex-wrap">
      <div @click="changeShopFlag(item)" :class="shopInfo.id === item.id ? 'select-it' : ''" v-for="(item) in list" :key="item.id">{{ item.shopName }}</div>
    </el-scrollbar>
  </el-dialog>
</template>
<script lang="ts" setup>
import { useDark, useToggle } from '@vueuse/core';
import { storeToRefs } from 'pinia';
import { ElMessageBox } from 'element-plus';
import { useSideStore } from '@/store/side';
import { shopCut } from '@/api/admin';
import useUserStore from '@/store/user';
import AuthUtils from '@/utils/auth';
import { getInfoType } from '@/api/login';
import Cache from '@/utils/cache';

const router = useRouter();
const userStore = useUserStore();
const sideStore = useSideStore();

const { user } = storeToRefs(userStore);
const { isCollapse } = storeToRefs(sideStore);
const loadingDialog = ref(false);
const dialogFormTable = ref(false);
const buttonFlag = ref(false);
const list = ref<any>([]);
const type = ref<any>(0);
const shopInfo = ref({});

const handleToggle = () => {
  sideStore.toggleCollapse();
};
const isDark = useDark();
const toggleDark = useToggle(isDark);
const handleToggleTheme = () => {
  toggleDark();
};

const handleLogoutClick = () => {
  ElMessageBox.confirm('确定要退出系统吗?', '警告', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
    confirmButtonClass: 'el-button--primary',
  }).then(async () => {
    await userStore.logout();
    // await BaseService.logout();
    await AuthUtils.toLogin(1);
  });
};

/**
 * 取店铺信息
 */
const getShops = async () => {
  loadingDialog.value = true;
  await shopCut({}).then((response) => {
    list.value = response.data.data;
    loadingDialog.value = false;
  });
};

const changeShop = () => {
  dialogFormTable.value = true;
  getShops();
};

const changeShopFlag = (item:any) => {
  shopInfo.value = item;
  Cache.setItem('shopInfo', item);
};

onMounted(() => {
  const token = Cache.getItem('token') as string;
  getInfoType(token).then(async (response) => {
    type.value = response.data.data.type;
    Cache.setItem('type', response.data.data.type);
    // 当为店铺时
    if (response.data.data.type === 1) {
      buttonFlag.value = true;
      await getShops();
      Cache.setItem('shopInfo', list.value.length > 0 ? list.value[0] : '');
      shopInfo.value = list.value.length > 0 ? list.value[0] : '';
    }
  });
});
</script>
<style lang="scss" scoped>
.lz-header {
  height: 50px;
  background-color: var(--lz-header-bg-color);
  display: grid;
  align-items: center;
  grid-template-columns: auto 1fr auto;

  .hamburger {
    cursor: pointer;
    font-size: 22px;
    width: 50px;
    height: 50px;
    display: flex;
    align-items: center;
    justify-content: center;
    opacity: 0.6;
    transition: all 200ms linear;

    &:hover {
      opacity: 1;
    }

    &:active {
      transform: scale(1.1);
    }
  }

  .user-info {
    display: flex;
    align-items: center;
    padding-right: 10px;

    .el-dropdown {
      cursor: pointer;
      margin-left: 5px;
    }
    :focus-visible {
      outline: none;
    }
  }
}
.flex-wrap{
  display: flex;
  align-items: center;
  flex-direction: column;
  height: 300px;
  padding: 20px;
  .select-it{
    border: 2px solid #409EFF;
  }
}

.hover-text:hover{
  cursor: pointer;
}

.flex-wrap div{
  background-color: #f2f2f2;
  width: 400px;
  height: 50px;
  display: flex;
  flex-direction: column;
  justify-content: center;
  text-align: center;
  color: #000000;
  margin-bottom: 20px;
  border-radius: 15px

}

</style>
