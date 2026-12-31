<!--
 * @Author: phil
 * @Date: 2025-08-18 10:14:57
-->
<template>
	<Form class="jd-form">
		<Row>
			<template v-for="schema in getSchemas" :key="schema.field">
				<FormItem :schema="schema">
					<template #[item]="data" v-for="item in Object.keys($slots)">
						<slot :name="item" v-bind="data || {}"></slot>
					</template>
				</FormItem>
			</template>
		</Row>
	</Form>
</template>

<script setup>
import { Form, Row } from 'ant-design-vue';
import { computed } from 'vue';
import { cloneDeep } from 'lodash-es';
import FormItem from './src/components/FormItem.vue';
import { basicProps } from './src/props';
defineOptions({ name: 'JdForm' });
const props = defineProps(basicProps);
console.log('props', props);

const getSchemas = computed(() => {
	const schemas = cloneDeep(props.schemas);
	return schemas;
});
</script>

<style scoped lang="less"></style>
