/*
 * @Author: phil
 * @Date: 2025-06-06 17:48:10
 */

import { createVNode, defineComponent, render } from 'vue';
import './index.less';

const Toast = defineComponent({
	props: {
		message: {
			type: String,
			required: true
		}
	},

	setup() {
		return {
			// message: props.message
		};
	},

	render() {
		return (
			<div class="jt-toast">
				<div class="jt-toast-message">{this.message}</div>
			</div>
		);
	}
});

export default (message: string, options = { duration: 1000 }) => {
	const { duration = 1000 } = options || {};
	const vm = createVNode(Toast, { message });
	render(vm, document.body);

	setTimeout(() => {
		render(null, document.body);
	}, duration);
};
