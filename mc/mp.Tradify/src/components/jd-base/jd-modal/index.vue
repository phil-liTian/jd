<!--
 * @Author: phil
 * @Date: 2025-08-14 14:52:18
-->
<template>
	<a-modal v-bind="getAttr" class="jd-modal">
		<ModalWrapper>
			<slot></slot>
		</ModalWrapper>

		<template #footer v-if="!$slots.footer">
			<ModalFooter v-bind="{ ...props, ...getAttr }" />
		</template>

		<template #[item]="data" v-for="item in Object.keys(omit($slots, 'default'))">
			<slot :name="item" v-bind="data || {}"></slot>
		</template>
	</a-modal>
</template>

<script setup>
import { computed, useAttrs } from 'vue';
import { omit } from 'lodash-es';
import ModalFooter from './components/ModalFooter.vue';
import ModalWrapper from './components/ModalWrapper.vue';
import { basicProps } from './props';

defineOptions({ name: 'JdModal' });

const attrs = useAttrs();
const props = defineProps(basicProps);
const getAttr = computed(() => {
	return {
		bodyStyle: { padding: 0 },
		...attrs,
		...props
	};
});
</script>

<style lang="less">
.jd-modal {
	.ant-modal-header {
		display: flex;
		align-items: center;
		height: 56px;
		padding-left: 24px;
		border-bottom: 1px solid #eaedf1;
	}
	.ant-modal-content {
		padding: 0;
	}

	.ant-modal-footer {
		display: flex;
		align-items: center;
		justify-content: flex-end;
		margin-right: 24px;
		height: 64px;
	}
}
</style>
