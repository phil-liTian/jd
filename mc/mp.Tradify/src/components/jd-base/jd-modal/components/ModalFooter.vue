<!--
 * @Author: phil
 * @Date: 2025-08-14 15:11:38
-->
<template>
	<div class="jd-modal-footer">
		<jd-button color="#FE451E" type="primary" @click="emits('confirm')">{{ confirmText }}</jd-button>
	</div>
</template>

<script setup>
import { defineEmits } from 'vue';
import { modalActionProps } from '../props';
const emits = defineEmits(['confirm']);

defineProps(modalActionProps);
</script>

<style scoped lang="less"></style>
