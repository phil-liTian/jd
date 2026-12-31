export const createPlaceholder = (item, componentProps: any = {}) => {
	if (componentProps.placeholder) return componentProps.placeholder;

	switch (item.type) {
		case 'select': {
			return `请选择${item.label}`;
		}
		case 'date-picker': {
			return '请选择日期';
		}
		default: {
			return `请输入${item.label}`;
		}
	}
};
