<!--
 * @Author: phil
 * @Date: 2025-08-11 15:57:45
-->
<template>
	<a-form v-bind="getAttr" ref="formElRef" class="jd-form" :model="formModel">
		<a-row v-bind="getRow">
			<template v-for="schema in schemas" :key="schema.field">
				<FormItem
					:form-type="formType"
					:setFormModel="setFormModel"
					:formModel="formModel"
					v-bind="{ ...schema, formProps: getAttr, schema }"
				/>
			</template>

			<FormActions v-if="showFormAction && formType === 'default'" v-bind="getAttr" />
		</a-row>
	</a-form>
</template>

<script setup>
import { computed, onMounted, reactive, ref, useAttrs } from 'vue';
import FormItem from './components/FormItem.vue';
import FormActions from './components/FormActions.vue';
import { basicProps } from './props';
import { createFormContext } from './hooks/useFormContext';
import { useFormEvents } from './hooks/useFormEvents';
import { useFormValues } from './hooks/useFormValues';
defineOptions({ name: 'JdForm', inheritAttrs: false });
const props = defineProps(basicProps);
const attrs = useAttrs();
const formElRef = ref();
const emits = defineEmits(['reset', 'submit', 'field-value-change']);
const formModel = reactive({});
const getAttr = computed(() => {
	return {
		...attrs,
		...props
	};
});

const getSchemas = computed(() => {
	return props.schemas;
});

const { initDefault, handleFormValue } = useFormValues({ formModel, getSchemas, formData: props.formData });
const { handleSubmit, resetFields, clearValidate } = useFormEvents({ emits, formModel, getSchemas, formElRef });

const getRow = computed(() => {
	return {
		gutter: attrs.gutter || 10
	};
});

function setFormModel(key, value, schema) {
	const { component, componentProps } = schema;
	// 选择时间范围默认抛出startTime, endTime； 支持在componentProps中动态配置
	if (component === 'rangePicker') {
		const { startField = 'startTime', endField = 'endTime' } = componentProps;

		if (value) {
			formModel[startField] = value[0];
			formModel[endField] = value[1];
		} else {
			Reflect.deleteProperty(formModel, startField);
			Reflect.deleteProperty(formModel, endField);
		}
	}

	formModel[key] = value;

	const values = handleFormValue();

	emits('field-value-change', { key, value, values });
}

function setFieldValue(key, value) {
	formModel[key] = value;
}

createFormContext({
	submitAction: handleSubmit,
	resetAction: resetFields
});

const formActionType = {
	submit: handleSubmit,
	handleFormValue,
	formModel,
	resetFields,
	clearValidate,
	setFieldValue
};

defineExpose({ ...formActionType });

onMounted(() => {
	initDefault();
});
</script>

<style lang="less">
.jd-form {
	.ant-select {
		min-width: 160px;
	}

	.ant-input-group-wrapper {
		.ant-input-search-button {
			height: 31px;
		}
	}
}
</style>
