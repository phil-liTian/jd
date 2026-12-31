import { createPlaceholder } from '../helper';

export const useFormItem = () => {
	const getFormItemProps = (type, componentProps) => {
		const placeholder = createPlaceholder(type, componentProps);

		const props = {
			placeholder,
			...(componentProps || {})
		};

		return props;
	};

	return getFormItemProps;
};
