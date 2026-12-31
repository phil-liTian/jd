<!--
 * @Author: phil
 * @Date: 2025-05-30 15:56:26
-->
<template>
	<div class="custom-info-window def" id="weather">
		<div class="left weather-left">
			<img class="weather-img" src="" />
		</div>

		<div class="right weather-right">
			<span class="district text-ellipsis"></span>
			<span class="weather"></span>
		</div>
	</div>
</template>

<script setup>
defineOptions({ name: 'JtWeather' });
</script>

<style scoped lang="less"></style>
