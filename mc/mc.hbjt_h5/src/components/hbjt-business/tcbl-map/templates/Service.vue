<!--
 * @Author: phil
 * @Date: 2025-06-06 16:59:24
-->
<template>
	<div class="custom-info-window def" id="service" data-type="service">
		<div class="left green">
			<svg id="service-icon" class="service-icon icon" aria-hidden="true">
				<use xlink:href="#icon-fuwuqu" color="#fff"></use>
			</svg>

			<svg id="gasstation-icon" class="service-icon icon" aria-hidden="true">
				<use xlink:href="#icon-jiayou" color="#ffffff"></use>
			</svg>

			<svg
				id="chargingstation-icon"
				class="service-icon icon"
				aria-hidden="true"
			>
				<use xlink:href="#icon-chongdian" color="#fff"></use>
			</svg>
		</div>
		<div class="right">
			<div class="title text-ellipsis" id="service-name"></div>
			<span class="tag tag-green" id="service-tag">
				<svg id="hasOilStation" class="icon" aria-hidden="true">
					<use xlink:href="#icon-jiayou"></use>
				</svg>

				<svg id="hasChargePile" class="icon" aria-hidden="true">
					<use xlink:href="#icon-chongdian"></use>
				</svg>

				<svg id="hasCatering" class="icon" aria-hidden="true">
					<use xlink:href="#icon-shiwu"></use>
				</svg>

				<svg id="hasWc" class="icon" aria-hidden="true">
					<use xlink:href="#icon-shiweishengjian"></use>
				</svg>
			</span>
		</div>
	</div>
</template>

<script setup>
defineOptions({ name: 'JtWeather' });
</script>

<style scoped lang="less"></style>
