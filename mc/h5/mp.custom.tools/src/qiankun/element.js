import ElementUI from 'element-ui';

ElementUI.TableColumn.props.sortOrders.validator = () => {
	return true;
};