<!--
 * @Author: phil
 * @Date: 2025-08-11 17:04:09
-->
<template>
	<div class="form-actions">
		<jd-button size="xs" v-if="showCancelBtn" @click="resetAction">{{ cancelText }}</jd-button>
		<jd-button size="xs" v-if="showConfirmBtn" @click="submitAction">{{ confirmText }}</jd-button>
	</div>
</template>

<script setup>
import { formActionProps } from '../props';
import { useFormContext } from '../hooks/useFormContext';

defineProps(formActionProps);
const { submitAction, resetAction } = useFormContext();
</script>

<style scoped lang="less">
.form-actions {
	display: flex;

	> .jd-button {
		&:not(:last-child) {
			margin-right: 12px;
		}
	}
}
</style>
