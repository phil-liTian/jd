<!--
 * @Author: phil
 * @Date: 2025-06-10 17:48:17
-->
<template>
	<TcblMap fromType="weather" v-if="routeName === 'weatherQuery'" />
	<router-view v-slot="{ Component }">
		<component :is="Component" />
		<!-- <transition name="fade-slide">
		</transition> -->
	</router-view>
</template>

<script setup>
import { onMounted, computed } from 'vue';
import { TcblMap } from '@c/hbjt-business/tcbl-map';
import { useRoute } from '@h/web/usePage';
import { useAppStoreWithOut } from '@s/modules/app';

const { getRouteName } = useRoute();
const routeName = computed(() => getRouteName());

defineOptions({
	name: 'WeatherView'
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
