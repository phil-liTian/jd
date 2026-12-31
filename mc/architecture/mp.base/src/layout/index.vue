<!--
 * @Author: phil
 * @Date: 2025-07-10 20:41:12
-->
<template>
	<div :class="classObj" class="app-wrapper">
		<SideBar class="sidebar-container" :userInfo="userInfo" />
		<div class="main-container">
			<div class="fixed-header">
				<div class="left-con">
					<div v-if="showCollapseFlag" class="sidebar-menu-svg" @click="setSiderBar({ open: !open })">
						<span :class="['iconfont', open ? 'icon-toggleleft' : 'icon-toggleright']"></span>
					</div>
					<span class="mallname mg-l-15">{{ mallName }}</span>
				</div>
				<NavBar :userInfo="userInfo" />
			</div>
			<slot></slot>
		</div>
	</div>
</template>

<script setup>
import { computed, ref } from 'vue';
import authReq from '@a/auth';
import { SideBar, NavBar } from './components';
import { useAppStoreWithOut } from '@s/modules/app';

defineOptions({ name: 'LayoutComponent' });
const { setSiderBar } = useAppStoreWithOut();

const showCollapseFlag = computed(() => {
	const { getSideBar } = useAppStoreWithOut();
	return getSideBar.hasSubMenus;
});

const classObj = computed(() => {
	const { getSideBar, getSysInfo } = useAppStoreWithOut();

	return {
		hideSidebar: !getSideBar.open,
		openSidebar: getSideBar.open,
		noOneMenu: getSysInfo.sysMenuType != '2'
	};
});

const userInfo = ref({});

const open = computed(() => {
	const { getSideBar } = useAppStoreWithOut();
	return getSideBar.open;
});

const mallName = computed(() => {
	const { getMallInfo } = useAppStoreWithOut();
	return getMallInfo.MallName || getMallInfo.mallName || getMallInfo.name || getMallInfo.Name;
});

const getUserInfo = async () => {
	const res = await authReq.requestGetUserInfo();
	userInfo.value = res;
};

getUserInfo();
</script>

<style lang="scss">
@use '../styles/index.scss';
.sidebar-menu-svg {
	font-size: 20px;
	color: $header-font-color;
	position: relative;
	z-index: 2;
	height: 60px;
	line-height: 60px;
	padding-left: 15px;
	cursor: pointer;
}
</style>
