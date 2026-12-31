<!--
 * @Author: phil
 * @Date: 2025-08-11 16:04:40
-->

<script lang="tsx">
import { upperFirst, cloneDeep } from 'lodash-es';
import { propTypes } from '@/utils/propTypes';
import { computed, defineComponent, ref } from 'vue';
import { ComponentMap } from '../componentMap.tsx';
import { FormItem } from 'ant-design-vue';
import { createPlaceholder } from '../utils';

export default defineComponent({
	props: {
		component: propTypes.any,
		componentProps: propTypes.any,
		colProps: {
			type: Object,
			default: () => ({})
		},
		formType: {
			type: String,
			default: 'default'
		},
		formProps: {
			type: Object,
			default: () => ({})
		},
		formModel: {
			type: Object,
			default: () => ({})
		},
		schema: {
			type: Object,
			default: () => ({})
		},
		setFormModel: {
			type: Function,
			default: () => () => { }
		}
	},

	setup(props) {
		const { formProps, component, componentProps = {}, colProps = {}, schema, formModel } = props;
		const { colProps: baseColProps = {} } = formProps;

		const realProps = ref(Object.assign(baseColProps, colProps));
		const getValues = computed(() => {
			const { formModel } = props;

			return formModel;
		});

		function renderComponent() {
			const Comp = ComponentMap.get(component || (props.formType === 'detail' ? 'text' : ''))!;
			if (!Comp) return;
			const { field, changeEvent = 'change' } = props.schema;
			const eventKey = `on${upperFirst(changeEvent)}`;
			const bindValue = {
				value: getValues.value[field]
			};

			const propsData = {
				placeholder: createPlaceholder(component),
				allowClear: true,
				...componentProps
			};

			const on = {
				[eventKey]: (...args) => {
					const [e] = args;
					const target = e ? e.target : null;
					const value = target ? target.value : e;
					props.setFormModel(field, value, schema);
				}
			};

			const compAttr = {
				...propsData,
				...bindValue,
				...on
			};

			// console.log('Comp', compAttr);
			// @ts-ignore
			return <Comp {...compAttr} />;
		}

		function renderLabel() {
			const { label } = props.schema;
			return label;
		}

		function handleRules() {
			const { rules: defRules = [] } = componentProps;
			const { required, label } = schema;
			let rules = cloneDeep(defRules);

			if (required) {
				rules.push({ required: true, message: `请输入` + label });
			}
			if (rules.length) {
				return rules;
			}
		}

		const showToip = () => {
			if (componentProps?.tip) {
				if (typeof componentProps.tip === 'function') {
					return componentProps.tip(formModel);
				}
				return componentProps.tip;
			}
		}
		function renderItem() {
			const getContent = () => renderComponent();
			return (
				<FormItem name={schema.field} rules={handleRules()} label={renderLabel()}>
					{getContent()}
					{showToip()}
				</FormItem>
			);
		}

		const getContent = () => {
			return renderItem();
		};

		return { getContent, realProps };
	},
	render() {
		return <a-col {...this.realProps}>{this.getContent()}</a-col>;
	}
});
</script>

<style scoped lang="less">
:deep(.ant-radio-wrapper) {
	margin-inline-end: 40px;
}
</style>
