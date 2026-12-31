import { propTypes } from '@/utils/propTypes.ts';

/*
 * @Author: phil
 * @Date: 2025-08-11 16:05:20
 */

export const formActionProps = {
	confirmText: propTypes.string.def('提交'),
	cancelText: propTypes.string.def('重置'),
	showConfirmBtn: propTypes.bool.def(true),
	showCancelBtn: propTypes.bool.def(true)
};

export const basicProps = {
	...formActionProps,
	formType: {
		type: String,
		default: 'default'
	},
	schemas: {
		type: Array,
		default: () => []
	},
	formData: {
		type: Object,
		default: () => {}
	},
	showFormAction: propTypes.bool.def(true)
};
