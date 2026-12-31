<!--
 * @Author: phil
 * @Date: 2025-05-06 17:59:57
-->
<template>
	<tcbl-map fromType="router" v-if="routeName === 'routerPlanner'" />
	<router-view v-slot="{ Component }">
		<component :is="Component" />
		<!-- <transition name="fade-slide">
		</transition> -->
	</router-view>
</template>

<script setup>
import { computed, onMounted } from 'vue';
import { TcblMap } from '@c/hbjt-business/tcbl-map';
import { useRoute } from '@h/web/usePage';
import { useAppStoreWithOut } from '@s/modules/app';

const { getRouteName } = useRoute();

const routeName = computed(() => getRouteName());

// Define a multi-word name for the component
defineOptions({
	name: 'RouterPlannerView'
});

const { setLocation, setMallId } = useAppStoreWithOut();

onMounted(() => {
	const { getRouteQuery } = useRoute();

	const { lat, lng, mallId } = getRouteQuery();
	if (lat && lng) {
		setLocation({ lat: Number(lat), lng: Number(lng) });
	}

	if (mallId) {
		setMallId(String(mallId));
	}
});
</script>

<style scoped lang="less"></style>
