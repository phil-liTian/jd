<!--
 * @Author: phil
 * @Date: 2025-08-08 17:10:58
-->
<template>
	<div class="tradify-login flexCenter">
		<a-spin :spinning="spinningFlag">
			<div class="tradify-login__content">
				<span class="tradify-login__title">{{ isLogin ? '欢迎来到，' : '嗨' }}</span>
				<span class="tradify-login__subtitle" :style="{ 'margin-bottom': isLogin ? '0' : '40px' }">{{
					isLogin ? '充值缴费系统。' : '实名认证后即可在线下单。'
				}}</span>
				<div class="protocol" v-if="isLogin">
					<a-checkbox v-model:checked="agree">我已阅读并同意</a-checkbox><span @click="open = true">《线上服务协议》</span>和<span
						@click="openPrivacy = true"
						>《用户隐私政策》</span
					>
				</div>
				<jd-button
					:disabled="(isLogin && !hasAgreement) || getCompanyInfo?.status === '10'"
					@click="goLogin"
					color="#FE451E"
					type="primary"
					size="large"
					>{{ isLogin ? '登录' : getCompanyInfo?.status === '10' ? '实名中' : '实名认证' }}</jd-button
				>
			</div>
		</a-spin>
	</div>

	<div class="avatar" v-if="!isLogin">
		<TradifyUser />
	</div>
	<onlineProtocol v-model="open" @complete="complete('userAgreementRead')" :content="userAgreement"> </onlineProtocol>
	<onlineProtocol
		title="用户隐私政策"
		v-model="openPrivacy"
		@complete="complete('userPrivacyRead')"
		:content="userPrivacy"
	></onlineProtocol>
</template>

<script setup>
import { computed, onMounted, ref, reactive, watch } from 'vue';
import { useGo, useRoute } from '@h/web/usePage.ts';
import TradifyUser from './components/User.vue';
import { router } from '@r/index';
import { loginPath, enterpriseNamePath } from '@u/const';
import authReq from '@/api/auth';
import { useAppStoreWithOut } from '@/store/modules/app';
import onlineProtocol from '../order/components/online-protocol.vue';
import { userAgreement, userPrivacy } from './agreementTemp';
const { go } = useGo(router);
const { getRoute } = useRoute(router);
const { setUserInfo, setCompanyInfo, getCompanyInfo } = useAppStoreWithOut();
defineOptions({
	name: 'TradifyLogin'
});

const companyInfo = ref({});
const open = ref(false); //协议弹窗
const openPrivacy = ref(false); //隐私
const agree = ref(process.env.NODE_ENV === 'development' ? true : false);
const isDisabled = ref(true);
const spinningFlag = ref(false);
const isReads = reactive({
	userAgreementRead: false, //第一个协议
	userPrivacyRead: false // 第二个
});
const isLogin = computed(() => {
	const { name } = getRoute();
	return name === 'login';
});

const showCompanyInfo = computed(() => {
	return getCompanyInfo || companyInfo.value;
});
const hasAgreement = computed(() => {
	if (isLogin.value) {
		return agree.value;
	}
	return true;
});
const goLogin = () => {
	if (isLogin.value) {
		const _href = window.location.href?.split('?');
		window.open(`${loginPath}?ReturnUrl=${_href[0]}`, '_self');
		// go('auth');
	} else {
		window.open(enterpriseNamePath);
	}
};

const getRealPersonData = async () => {
	spinningFlag.value = true;
	try {
		const res = await authReq.requestGetRealPersonData({});
		if (res?.pin) {
			companyInfo.value = res?.companyInfo || {};
			// setCompanyInfo(res?.companyInfo);
			// setUserInfo(res?.personInfo);
			localStorage.setItem('companyInfo', JSON.stringify(res?.companyInfo));
			localStorage.setItem('personInfo', JSON.stringify(res?.personInfo));
		}
		// 已经完成个人实名企业实名状态非正常状态
		if (res?.personInfo) {
			if (res?.companyInfo?.status !== '20') {
				go('auth');
			} else {
				// 实名了 则直接进入订单页
				const { query } = getRoute();
				if (query?.returnUrl) {
					window.location.href = query.returnUrl;
				} else {
					go('order');
				}
			}
		}
	} finally {
		spinningFlag.value = false;
	}
};
const readProtocol = () => {
	open.value = true;
};
watch([() => isReads.userAgreementRead, () => isReads.userPrivacyRead], (v) => {
	const [v1, v2] = v;
	if (v1 && v2) {
		// isDisabled.value = false;
		agree.value = true;
	}
});
//阅读完成
const complete = (key) => {
	isReads[key] = true;
};

onMounted(() => {
	if (!isLogin.value) {
		getRealPersonData();
	}
});
</script>

<style lang="less" scoped>
.avatar {
	position: absolute;
	right: 13px;
	top: 16px;
}

.tradify-login {
	height: 100%;

	&__content {
		display: flex;
		flex-direction: column;
		width: 440px;
		height: 268px;
		box-shadow: 0px 8px 24px rgba(63, 67, 77, 0.1024);
		padding: 55px 35px;
		color: #0c0d0e;
		font-size: 24px;
		font-weight: 500;

		.jd-button {
			width: 100%;
			margin-top: 10px;
		}

		.protocol {
			font-size: 14px;
			margin-top: 40px;
			font-weight: 400;

			> span {
				color: #2c68ff;
				cursor: pointer;
			}
		}
	}

	&__title {
		margin-bottom: 4px;
	}
}
</style>
