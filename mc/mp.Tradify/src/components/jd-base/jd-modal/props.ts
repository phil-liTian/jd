import { propTypes } from '@/utils/propTypes.ts';

export const modalActionProps = {
	confirmText: propTypes.string.def('确认')
};

export const basicProps = {
	...modalActionProps
};
