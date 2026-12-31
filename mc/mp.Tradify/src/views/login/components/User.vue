<template>
	<div class="tradify-user">
		<a-avatar :size="40" @click="isShow = !isShow" style="cursor: pointer" :src="defaultAvatar"> </a-avatar>
		<div class="mask" v-show="isShow" @click="isShow = false"></div>
		<Transition name="fade-modal">
			<div class="modal" v-show="isShow">
				<div class="head">
					<a-avatar :size="64" :src="defaultAvatar"> </a-avatar>
					<div class="title">{{ showInfo?.companyName }}</div>
				</div>
				<jd-tag style="margin-top: 16px" :title="enterpriseNameStatus[showInfo?.status] || ''">
					<img :src="showInfo?.status === '20' ? realNameImgs[1] : realNameImgs[0]" style="width: 14px; height: 14px" />
				</jd-tag>
				<jd-button
					type="primary"
					size="middle"
					style="margin-top: 8px; width: 248px"
					:disabled="showInfo.status === '10'"
					color="#FE451E"
					@click="handleToVerifyPage"
					v-if="showInfo.status !== '20'"
					>{{ showInfo.status === '10' ? '实名中' : '实名认证' }}</jd-button
				>
				<a-divider orientationMargin="16" />
				<div class="small-title" @click="toOrder">
					<img src="https://i1.mallcoo.cn/sp_mall/8e2c9e91-0e5d-422e-acf2-bb79b1e42c89.png" />
					<div class="text">订单中心</div>
				</div>
				<div class="small-title">
					<img src="https://i1.mallcoo.cn/sp_mall/8e2c9e91-0e5d-422e-acf2-bb79b1e42c89.png" />
					<a href="https://biz.jd.com" class="text">账号管理</a>
				</div>
				<a-divider orientationMargin="16" />
				<jd-button size="middle" style="width: 248px" type="default" @click="exitLogin">退出登录</jd-button>
			</div>
		</Transition>
	</div>
</template>

<script setup>
import { computed, ref } from 'vue';
import { router } from '@r/index';
import { useGo, useRoute } from '@h/web/usePage';
import { enterpriseNamePath, defaultAvatar, enterpriseNameStatus, logoutPath } from '@u/const';
import { useAppStore } from '@/store/modules/app';
import authReq from '@/api/auth';
import { message } from 'ant-design-vue';
import axios from 'axios';
defineOptions({
	name: 'TradifyUser'
});

defineProps({
	realname: {
		//是否实名
		type: Boolean,
		default: false
	}
});

const showInfo = computed(() => {
	const { getCompanyInfo, getUserInfo } = useAppStore();

	return {
		...(getUserInfo || {}),
		...(getCompanyInfo || {})
	};
});

const isShow = ref(false);
const realNameImgs = ref([
	'https://i1.mallcoo.cn/sp_mall/892f98a2-dcc1-45e5-a76d-a6028521506b.png', //未实名
	'https://i1.mallcoo.cn/sp_mall/8d20976b-bfc9-422b-bb0b-773f550f5717.png' // 已实名
]);
const { go } = useGo();
const { getRoute } = useRoute(router);

const name = computed(() => {
	return getRoute()?.name;
});

const toOrder = () => {
	if (name.value === 'order') {
		message.warn('您当前已在订单中心页～');
		return;
	}
	isShow.value = false;
	go({ path: '/order' });
};

const exitLogin = async () => {
	try {
		// await authReq.requestPostLogout();
		const lp = `${location.origin}/login`;
		// window.location.href = `${logoutPath}?type=logout&ReturnUrl=${encodeURIComponent(lp)}`;
		// axios.get('https://sso.jd.com/exit?callback=?', () => {
		// 	// location.href = "http://www.jd.com";
		// 	// || `${logoutPath}?type=logout&ReturnUrl=${encodeURIComponent(lp)}`;
		// 	location.href = lp;
		// });

		fetch('https://sso.jd.com/exit?callback=?', { method: 'get', credentials: 'include' }).then(() => {
			window.location.href = lp;
		});
	} catch (err) {
		console.log('err', err);
	}
};

const handleToVerifyPage = () => {
	window.open(enterpriseNamePath);
};
</script>

<style scoped lang="less">
.tradify-user {
	position: relative;

	.mask {
		position: fixed;
		z-index: 8;
		inset: 0;
	}

	.modal {
		position: absolute;
		top: calc(100% + 10px);
		right: 0;
		border: 1px solid #eaedf1;
		border-radius: 8px;
		background-color: #fff;
		padding: 16px;
		z-index: 9;

		.head {
			display: flex;
			align-items: center;

			.ant-avatar {
				min-width: 64px;
			}

			.title {
				margin-left: 16px;
				font-size: 16px;
				color: #0c0d0e;
				font-weight: 500;
			}
		}

		.small-title {
			display: flex;
			color: #0c0d0e;
			font-weight: 500;
			font-size: 14px;
			align-items: center;
			margin-bottom: 10px;
			cursor: pointer;

			img {
				width: 24px;
				height: 24px;
			}

			.text {
				margin-left: 8px;
				font-weight: bold;
				text-decoration: none;
				color: #0c0d0e;
			}
		}
	}

	:deep(.ant-divider-horizontal) {
		margin: 16px 0;
		border-block-start: 1px solid #eaedf1;
	}
}

.fade-modal-enter-active,
.fade-modal-leave-active {
	transition: opacity 0.5s;
}

.fade-modal-enter-from,
.fade-modal-leave-to {
	opacity: 0;
}

.fade-modal-enter-to,
.fade-modal-leave-from {
	opacity: 1;
}
</style>
