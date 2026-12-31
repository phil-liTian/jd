<!--
 * @Author: phil
 * @Date: 2025-08-07 11:20:37
-->
<script setup lang="ts">
import { theme } from '@u/theme';
import authReq from '@/api/auth';

const getRealName = async () => {
	const res = await authReq.requestGetRealPersonData({});
	if (res?.pin) {
		// companyInfo.value = res?.companyInfo || {};
		// setCompanyInfo(res?.companyInfo);
		// setUserInfo(res?.personInfo);
		localStorage.setItem('companyInfo', JSON.stringify(res?.companyInfo));
		localStorage.setItem('personInfo', JSON.stringify(res?.personInfo));
	}
};

getRealName();
</script>

<template>
	<a-config-provider :theme="theme">
		<router-view />
	</a-config-provider>
</template>

<style scoped></style>
