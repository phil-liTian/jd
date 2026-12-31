<!--
 * @Author: phil
 * @Date: 2025-08-18 11:27:36
-->
<script lang="tsx">
import { FormItem, Col } from 'ant-design-vue';
import { defineComponent } from 'vue';
import { componentMap } from '../componentMap';
import { getSlot } from '@u/helpers/tsxHelper';

export default defineComponent({
	name: 'JdFormItem',
	inheritAttrs: false,
	props: {
		schema: {
			type: Object,
			default: () => {}
		}
	},

	setup(props, { slots }) {
		const { schema } = props;
		function renderComponent() {
			const { component } = schema;
			const Comp = componentMap.get(component) as any;

			// @ts-ignore
			return h(Comp);
		}

		// function renderLabelMessage() {
		// 	const { label } = schema;
		// 	// const getLabel = isFunction(label) ? label({ model: {} }) : label;

		// 	return <div>{label}</div>;
		// }

		function renderItem() {
			const getContent = () => {
				return renderComponent();
			};

			return <FormItem label={'123'}>{getContent()}</FormItem>;
		}

		return () => {
			const { colProps = {}, colSlot } = props.schema;
			const realColProps = { ...colProps };
			const getContent = () => {
				return colSlot ? getSlot(slots, colSlot, { model: {} }) : renderItem();
			};
			return <Col {...realColProps}>{getContent()}</Col>;
		};
	}
});
</script>

<style scoped lang="less"></style>
